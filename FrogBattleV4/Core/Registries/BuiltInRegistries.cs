using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json.Serialization.Metadata;
using FrogBattleV4.Core.Abilities;
using FrogBattleV4.Core.Entities;
using FrogBattleV4.Core.Modifiers.StatusEffects;
using FrogBattleV4.JsonDeserialization;
using FrorgWork.Files;

namespace FrogBattleV4.Core.Registries;

/// <summary>
/// Exposes the default registries built into FrorgBattle.
/// </summary>
public static class BuiltInRegistries
{
    internal const string AssetFolder = "PROTOTYPES/examples";
    internal const string FightersAssetFolder = "fighters";
    internal const string ShardsAssetFolder = "shards";
    internal const string ConsumablesAssetFolder = "consumables";
    internal const string StatusEffectsAssetFolder = "status-effects";

    // Maybe turn these into lazy initialization?
    static BuiltInRegistries()
    {
        Fighters = new ResourceKey<Registry<Fighter>>(RootRegistry.Id,
            new Identifier(FrorgBattle.DefaultNamespace, nameof(Fighters).ToSnakeCase()));
        Shards = new ResourceKey<Registry<Shard>>(RootRegistry.Id,
            new Identifier(FrorgBattle.DefaultNamespace, nameof(Shards).ToSnakeCase()));
        Consumables = new ResourceKey<Registry<Consumable>>(RootRegistry.Id,
            new Identifier(FrorgBattle.DefaultNamespace, nameof(Consumables).ToSnakeCase()));
        StatusEffects = new ResourceKey<Registry<StatusEffect>>(RootRegistry.Id,
            new Identifier(FrorgBattle.DefaultNamespace, nameof(StatusEffects).ToSnakeCase()));

        FighterRegistry = new Registry<Fighter>(Fighters.Entry);
        ShardRegistry = new Registry<Shard>(Shards.Entry);
        ConsumableRegistry = new Registry<Consumable>(Consumables.Entry);
        StatusEffectRegistry = new Registry<StatusEffect>(StatusEffects.Entry);
    }

    public static ResourceKey<RootRegistry> Root => RootRegistry.Key;
    public static ResourceKey<Registry<Fighter>> Fighters { get; }
    public static ResourceKey<Registry<Shard>> Shards { get; }
    public static ResourceKey<Registry<Consumable>> Consumables { get; }
    public static ResourceKey<Registry<StatusEffect>> StatusEffects { get; }

    internal static Registry<Fighter> FighterRegistry { get; }
    internal static Registry<Shard> ShardRegistry { get; }
    internal static Registry<Consumable> ConsumableRegistry { get; }
    internal static Registry<StatusEffect> StatusEffectRegistry { get; }

    /// <summary>
    /// Initializes every built in registry by loading JSON files from
    /// the assets folder before adding the registry to the root registry.
    /// </summary>
    internal static void Initialize()
    {
        AddToRegistryFromFiles(FightersAssetFolder, FighterRegistry,
            AppSerializerContext.Default.Fighter);
        AddToRegistryFromFiles(ShardsAssetFolder, ShardRegistry,
            AppSerializerContext.Default.Shard);
        AddToRegistryFromFiles(ConsumablesAssetFolder, ConsumableRegistry,
            AppSerializerContext.Default.Consumable);
        AddToRegistryFromFiles(StatusEffectsAssetFolder, StatusEffectRegistry,
            AppSerializerContext.Default.StatusEffect);

        FighterRegistry.Freeze();
        ShardRegistry.Freeze();
        ConsumableRegistry.Freeze();
        StatusEffectRegistry.Freeze();

        RootRegistry.Instance.AddEntry(Fighters.Entry, FighterRegistry);
        RootRegistry.Instance.AddEntry(Shards.Entry, ShardRegistry);
        RootRegistry.Instance.AddEntry(Consumables.Entry, ConsumableRegistry);
        RootRegistry.Instance.AddEntry(StatusEffects.Entry, StatusEffectRegistry);
    }

    private static void AddToRegistryFromFiles<T>(string path, Registry<T> registry, JsonTypeInfo<T> typeInfo)
        where T : notnull
    {
        try
        {
            // Directory.CreateDirectory(path);
            foreach (var kvp in DeserializeFromAssetDir(path, typeInfo))
            {
                if (kvp.Value is null) continue;
                registry.AddEntry(new Identifier(FrorgBattle.DefaultNamespace, kvp.Key), kvp.Value);
            }
        }
        catch (DirectoryNotFoundException e)
        {
            throw new RegistryLoadException("Error while loading registry files.", e);
        }
    }

    private static IReadOnlyDictionary<string, TValue?> DeserializeFromAssetDir<TValue>(
        string subPath, JsonTypeInfo<TValue> typeInfo)
    {
        return FileLoader.DeserializeDir(Path.Join(AssetFolder, subPath), typeInfo, true);
    }
}