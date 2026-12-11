using System.Diagnostics.CodeAnalysis;
using FrogBattleV4.Core.Abilities;
using FrogBattleV4.Core.Entities;
using FrogBattleV4.Core.Modifiers.StatusEffects;

namespace FrogBattleV4.Core.Registries;

public static class BuiltInRegistries
{
    static BuiltInRegistries()
    {
        Fighters = new ResourceKey<Registry<Fighter>>(
            new Identifier(nameof(Fighters).ToSnakeCase()), RootRegistry.Id);
        Shards = new ResourceKey<Registry<Shard>>(
            new Identifier(nameof(Shards).ToSnakeCase()), RootRegistry.Id);
        Consumables = new ResourceKey<Registry<Consumable>>(
            new Identifier(nameof(Consumables).ToSnakeCase()), RootRegistry.Id);
        StatusEffects = new ResourceKey<Registry<StatusEffect>>(
            new Identifier(nameof(StatusEffects).ToSnakeCase()), RootRegistry.Id);
        
    }

    public static ResourceKey<RootRegistry> Root => RootRegistry.Key;
    public static ResourceKey<Registry<Fighter>> Fighters { get; }
    public static ResourceKey<Registry<Shard>> Shards { get; }
    public static ResourceKey<Registry<Consumable>> Consumables { get; }
    public static ResourceKey<Registry<StatusEffect>> StatusEffects { get; }

    internal static Registry<Fighter> FighterRegistry => RootRegistry.Retrieve(Fighters);
    internal static Registry<Shard> ShardRegistry => RootRegistry.Retrieve(Shards);
    internal static Registry<Consumable> ConsumableRegistry => RootRegistry.Retrieve(Consumables);
    internal static Registry<StatusEffect> StatusEffectRegistry => RootRegistry.Retrieve(StatusEffects);

    public static Registry<T>? GetRegistry<T>(ResourceKey<Registry<T>> key)
    {
        return RootRegistry.Instance[key.Id] as Registry<T>;
    }

    public static bool TryGetRegistry<T>(ResourceKey<Registry<T>> key,
        [MaybeNullWhen(false)] out Registry<T> registry)
    {
        if (key.Registry != RootRegistry.Key.Id || RootRegistry.Instance[key.Id] is not Registry<T> r)
        {
            registry = null;
            return false;
        }

        registry = r;
        return true;
    }
}

/// <summary>
/// Represents the singular root registry, which contains all other registries. This class cannot be inherited.
/// </summary>
public sealed class RootRegistry : Registry<object>
{
    private RootRegistry() : base(Name)
    {
        // The root registry contains itself, as shown by its identifier.
        AddEntry(Id, this);
    }

    public const string Name = "root";
    public static readonly Identifier Id = new(Name);

    public static RootRegistry Instance { get; } = new();
    public new static ResourceKey<RootRegistry> Key { get; } = new(Id, Id);

    public static TEntry Retrieve<TEntry>(ResourceKey<TEntry> key)
    {
        return ((Registry<TEntry>)Instance[key.Registry])[key.Id];
    }
}