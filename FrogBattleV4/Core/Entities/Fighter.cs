using System.Collections.Immutable;
using FrogBattleV4.Core.Abilities;
using FrogBattleV4.Core.Abilities.Reactions;
using FrogBattleV4.Core.Calculation;
using FrogBattleV4.Core.Modifiers.PassiveEffects;

namespace FrogBattleV4.Core.Entities;

public class Fighter
{
    public required ImmutableDictionary<StatName, double> Stats { get; init; }
    public required ImmutableArray<ShardId> Shards { get; init; }
    public required ImmutableArray<ConsumableId> Consumables { get; init; }
    public ImmutableArray<PassiveModifier> PassiveModifiers { get; init; } = [];
    public ImmutableArray<IReaction> Reactions { get; init; } = [];
    public ImmutableDictionary<PoolName, Pool> Pools { get; init; } = [];
    public ImmutableDictionary<CounterName, Counter> Counters { get; init; } = [];
}