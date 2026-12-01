using System.Collections.Frozen;
using FrogBattleV4.Core.Abilities;

namespace FrogBattleV4.Core.Registries;

public class ConsumableRegistry(FrozenDictionary<ConsumableId, Consumable> items)
    : Registry<ConsumableId, Consumable>(items)
{
    public static readonly ConsumableRegistry Global = new(DeferredRegistry.CreateConsumables("frorgbattle").LoadAll());
}