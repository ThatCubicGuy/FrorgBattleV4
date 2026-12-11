using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using FrogBattleV4.Core.Abilities;
using FrogBattleV4.Core.Calculation;
using FrogBattleV4.Core.Combat;
using FrogBattleV4.Core.Modifiers;
using FrogBattleV4.Core.Modifiers.PassiveEffects;
using FrogBattleV4.Core.Modifiers.StatusEffects;

namespace FrogBattleV4.Core.Entities;

/// <summary>
/// Mutable in game data for any individual entity.
/// </summary>
public class EntityInstance(Fighter definition, TeamInstance team) : UniquelyIdentifiable<EntityUid>
{
    /// <summary>
    /// Determines the order in which fighter pools absorb damage.
    /// </summary>
    private static readonly ImmutableArray<PoolName> DamagePriority =
    [
        PoolName.Shield,
        PoolName.Overheal,
        PoolName.Hp,
    ];

    private readonly Dictionary<StatusEffectId, StatusEffectInstance> _activeEffects = [];

    /// <summary>
    /// Identifier of the behavior definition for this entity.
    /// </summary>
    public required FighterId Owner { get; init; }

    public required TeamUid Team { get; init; }

    public bool Downed { get; private set; }

    public ImmutableDictionary<PoolName, Pool> Pools { get; } = BasePools(definition, team);
    public ImmutableDictionary<CounterName, Counter> Counters { get; } = BaseCounters(definition, team);
    public ImmutableArray<ShardId> Shards { get; } = GetShards(definition);
    public ImmutableDictionary<ConsumableId, ConsumableInstance> Consumables { get; } = GetConsumables(definition);

    public ImmutableList<PassiveModifier> PassiveModifiers { get; } = GetPassiveModifiers(definition);
    public IReadOnlyCollection<StatusEffectInstance> ActiveEffects => _activeEffects.Values;

    public void TakeDamage(double damage, DamageFlags flags)
    {
        // Barriers block all damage taken in one instance
        if (flags.HasFlag(DamageFlags.IgnoresBarrier) && Counters[CounterName.Barrier].TryDecrement()) return;

        // Go down the line of damage-taking pools
        foreach (var poolId in DamagePriority)
        {
            // "Consume" damage on the current pool
            damage -= Pools[poolId].Value;

            // If damage was less than the pool value, we must stop
            if (damage <= 0)
            {
                // Pool value becomes -(damage - oldValue) = oldValue - damage
                Pools[poolId].Value = -1 * damage;

                break;
            }

            // If damage was greater than the pool value, we keep going
            Pools[poolId].Value = 0;
        }

        // If we didn't survive the attack, mark this entity as downed
        if (Pools[PoolName.Hp].Value <= 0)
        {
            Downed = true;
        }
    }

    public void TakeHealing(double healing, HealFlags healFlags)
    {
        // Check if we can be revived
        if (Downed && !healFlags.HasFlag(HealFlags.Revives)) return;

        var hpPool = Pools[PoolName.Hp];

        // Calculate how much we can saturate the HP pool
        var maxHealing = hpPool.Capacity - hpPool.Value;

        // If we overflow max HP and this healing supports Overheal, add to the Overheal pool
        if (healing > maxHealing && healFlags.HasFlag(HealFlags.Overheals))
        {
            Pools[PoolName.Overheal].Value += healing - maxHealing;
        }

        // Add to HP pool irrespective of the above conditions.
        hpPool.Value += healing;

        // Set downed to false if we're above 0 hp
        if (Downed && hpPool.Value > 0)
        {
            Downed = false;
        }
    }

    public void Tick(TurnMoment moment, BattleEnvironment env, CommandBuilder builder)
    {
        var markedForDeath = new List<StatusEffectId>();

        foreach (var effect in ActiveEffects)
        {
            effect.OnTick(moment, env, builder);
            if (effect.ShouldRemove()) markedForDeath.Add(effect.Id);
        }

        foreach (var effect in markedForDeath)
        {
            _activeEffects.Remove(effect);
        }
        
        // Consumable cooldowns
        if (moment is TurnMoment.End)
        {
            foreach (var consumable in Consumables.Values)
            {
                consumable.Cooldown -= 1;
            }
        }
    }

    public bool TryGetStatusEffect(StatusEffectId id, [MaybeNullWhen(false)] out StatusEffectInstance instance) =>
        _activeEffects.TryGetValue(id, out instance);

    public void AddStatusEffect(StatusEffectInstance effect)
    {
        var id = effect.Id;
        if (_activeEffects.TryGetValue(id, out var instance))
        {
            instance.Stacks += effect.Stacks;
            instance.Turns = effect.Turns;
            return;
        }

        _activeEffects[id] = effect;
    }

    public bool RemoveStatusEffect(StatusEffectId effect) => _activeEffects.Remove(effect);

    /// <summary>
    /// Returns a new set of default pools (Hp, Energy, Shield, Overheal)
    /// with the pools of the given definition and team appended.
    /// </summary>
    /// <param name="definition">Definition to get the pools from.</param>
    /// <param name="team">Team that this entity is a part of. Needed for common pools.</param>
    /// <returns>An ImmutableDictionary containing a new set of pools.</returns>
    private static ImmutableDictionary<PoolName, Pool> BasePools(Fighter definition, TeamInstance team)
    {
        var maxHp = definition.Stats[StatName.MaxHp];
        var maxEnergy = definition.Stats[StatName.MaxEnergy];
        var result = new Dictionary<PoolName, Pool>
        {
            [PoolName.Hp] = new(maxHp)
            {
                Value = maxHp,
            },
            [PoolName.Energy] = new(maxEnergy),
            [PoolName.Shield] = new(double.MaxValue),
            [PoolName.Overheal] = new(double.MaxValue),
        };

        foreach (var kvp in team.GetCommonPools())
        {
            result.Add(kvp.Key, kvp.Value);
        }

        foreach (var kvp in definition.Pools)
        {
            result.Add(kvp.Key, new Pool(kvp.Value.Capacity));
        }

        return result.ToImmutableDictionary();
    }

    /// <summary>
    /// Returns a new set of default counters (Barrier)
    /// with the counters of the given definition and team appended.
    /// </summary>
    /// <param name="definition">Definition to get the counters from.</param>
    /// <param name="team">Team that this entity is a part of. Needed for common counters.</param>
    /// <returns>An ImmutableDictionary containing a new set of counters.</returns>
    private static ImmutableDictionary<CounterName, Counter> BaseCounters(Fighter definition, TeamInstance team)
    {
        var result = new Dictionary<CounterName, Counter>
        {
            [CounterName.Barrier] = new(),
        };

        foreach (var kvp in team.GetCommonCounters())
        {
            result.Add(kvp.Key, kvp.Value);
        }

        foreach (var kvp in definition.Counters)
        {
            result.Add(kvp.Key, new Counter(kvp.Value));
        }

        return result.ToImmutableDictionary();
    }

    /// <summary>
    /// Gets the shards of this fighter definition.
    /// </summary>
    /// <param name="definition">Definition to get the shards from.</param>
    /// <returns>An ImmutableArray containing every shard that this fighter may use.</returns>
    private static ImmutableArray<ShardId> GetShards(Fighter definition)
    {
        // Not much right now, but added here for extra :potential:
        return definition.Shards;
    }

    /// <summary>
    /// Creates a dictionary for consumable instances given a definition, for initialization purposes.
    /// </summary>
    /// <param name="definition">Definition to get the consumables from.</param>
    /// <returns>An ImmutableDictionary containing fresh consumable instances.</returns>
    private static ImmutableDictionary<ConsumableId, ConsumableInstance> GetConsumables(Fighter definition)
    {
        var result = new Dictionary<ConsumableId, ConsumableInstance>(definition.Consumables.Length);

        foreach (var consumable in definition.Consumables)
        {
            result.Add(consumable, new ConsumableInstance(consumable));
        }

        return result.ToImmutableDictionary();
    }

    /// <summary>
    /// Retrieves the list of passive modifiers from a given definition, for initialization purposes.
    /// </summary>
    /// <param name="definition">Definition to get the modifiers from.</param>
    /// <returns>An ImmutableList of every passive modifier of this fighter, along with their base stats.</returns>
    private static ImmutableList<PassiveModifier> GetPassiveModifiers(Fighter definition)
    {
        // ReSharper disable once UseCollectionExpression because it would look quite a bit less readable
        var result = new List<PassiveModifier>(definition.Stats.Count + definition.PassiveModifiers.Length);

        result.AddRange(definition.Stats.Select(kvp => new PassiveModifier
        {
            Modifiers =
            [
                new StatModifier
                {
                    Stat = kvp.Key,
                    // Create a new BaseAddValue modifier stack for each stat
                    ModifierValues = new ModifierStack(kvp.Value),
                },
            ],
            Conditions = [],
        }));
        result.AddRange(definition.PassiveModifiers);

        return result.ToImmutableList();
    }
}