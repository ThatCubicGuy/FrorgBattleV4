using FrogBattleV4.Core.Abilities;
using FrogBattleV4.Core.Entities;
using FrogBattleV4.Core.Modifiers.StatusEffects;

namespace FrogBattleV4.Core.Registries;

public class RegistryManager
{
    public FighterRegistry Fighters { get; init; } = FighterRegistry.Global;
    public ShardRegistry Shards { get; init; } = ShardRegistry.Global;
    public ConsumableRegistry Consumables { get; init; } = ConsumableRegistry.Global;
    public StatusEffectRegistry StatusEffects { get; init; } = StatusEffectRegistry.Global;
    public Fighter GetFighter(FighterId fighter) => Fighters.Get(fighter);
    public Shard GetShard(ShardId shard) => Shards.Get(shard);
    public Consumable GetConsumable(ConsumableId consumable) => Consumables.Get(consumable);
    public StatusEffect GetStatusEffect(StatusEffectId statusEffect) => StatusEffects.Get(statusEffect);
}