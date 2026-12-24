using System.IO;
using System.Text.Json.Serialization.Metadata;
using FrogBattleV4.Core.Abilities;
using FrogBattleV4.Core.Entities;
using FrogBattleV4.Core.Modifiers.StatusEffects;
using FrogBattleV4.JsonDeserialization;
using FrorgWork.Files;

namespace FrogBattleV4.Core.Registries;

/// <summary>
/// Holds the default registries built into FrorgBattle.
/// </summary>
public static class BuiltInRegistries
{
    private const string DevDir = "PROTOTYPES/";
    internal const string AssetFolderPath = DevDir + "assets";
    internal const string DropInFolderPath = DevDir + "custom";
    internal const string FightersPath = "fighters";
    internal const string ShardsPath = "shards";
    internal const string ConsumablesPath = "consumables";
    internal const string StatusEffectsPath = "status-effects";

    static BuiltInRegistries()
    {
        Fighters = new ResourceKey<Registry<Fighter>>(RootRegistry.Id,
            new Identifier(FrorgBattle.DefaultNamespace, FightersPath));
        Shards = new ResourceKey<Registry<Shard>>(RootRegistry.Id,
            new Identifier(FrorgBattle.DefaultNamespace, ShardsPath));
        Consumables = new ResourceKey<Registry<Consumable>>(RootRegistry.Id,
            new Identifier(FrorgBattle.DefaultNamespace, ConsumablesPath));
        StatusEffects = new ResourceKey<Registry<StatusEffect>>(RootRegistry.Id,
            new Identifier(FrorgBattle.DefaultNamespace, StatusEffectsPath));

        FighterRegistry = new Registry<Fighter>(Fighters);
        ShardRegistry = new Registry<Shard>(Shards);
        ConsumableRegistry = new Registry<Consumable>(Consumables);
        StatusEffectRegistry = new Registry<StatusEffect>(StatusEffects);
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
        System.Console.Out.WriteLine("Starting registry initialization...");
        AddToRegistryFromFiles(CombinePath(AssetFolderPath, FightersPath),
            FrorgBattle.DefaultNamespace, FighterRegistry,
            AppSerializerContext.Default.Fighter);
        AddToRegistryFromFiles(CombinePath(AssetFolderPath, ShardsPath),
            FrorgBattle.DefaultNamespace, ShardRegistry,
            AppSerializerContext.Default.Shard);
        AddToRegistryFromFiles(CombinePath(AssetFolderPath, ConsumablesPath),
            FrorgBattle.DefaultNamespace, ConsumableRegistry,
            AppSerializerContext.Default.Consumable);
        AddToRegistryFromFiles(CombinePath(AssetFolderPath, StatusEffectsPath),
            FrorgBattle.DefaultNamespace, StatusEffectRegistry,
            AppSerializerContext.Default.StatusEffect);

        System.Console.Out.WriteLine($"Scanning custom directory \"{DropInFolderPath}\"...");
        ScanCustomDir();

        FighterRegistry.Freeze();
        ShardRegistry.Freeze();
        ConsumableRegistry.Freeze();
        StatusEffectRegistry.Freeze();

        System.Console.Out.WriteLine($"BuiltInRegistries.Initialize(): Successfully loaded " +
                                     $"{FighterRegistry.Count} fighters, " +
                                     $"{ShardRegistry.Count} shards, " +
                                     $"{ConsumableRegistry.Count} consumables, and " +
                                     $"{StatusEffectRegistry.Count} status effects.");

        RootRegistry.Instance.AddEntry(Fighters.Entry, FighterRegistry);
        RootRegistry.Instance.AddEntry(Shards.Entry, ShardRegistry);
        RootRegistry.Instance.AddEntry(Consumables.Entry, ConsumableRegistry);
        RootRegistry.Instance.AddEntry(StatusEffects.Entry, StatusEffectRegistry);
    }

    private static void AddToRegistryFromFiles<T>(string path, string @namespace, Registry<T> registry,
        JsonTypeInfo<T> typeInfo)
        where T : notnull
    {
        try
        {
            foreach (var kvp in FileLoader.DeserializeDir(path, typeInfo))
            {
                registry.AddEntry(new Identifier(@namespace, kvp.Key), kvp.Value);
            }
        }
        catch (DirectoryNotFoundException e)
        {
            throw new RegistryLoadException("Error while trying to load registry files: " +
                                            $"The specified directory was not found. ({e.DirectoryPath})", e);
        }
    }

    private static void ScanCustomDir()
    {
        Directory.CreateDirectory(DropInFolderPath);
        foreach (var @namespace in Directory.GetDirectories(DropInFolderPath))
        {
            AddToRegistryFromFiles(CombinePath(DropInFolderPath, path: [@namespace, FightersPath]),
                @namespace, FighterRegistry, AppSerializerContext.Default.Fighter);
            AddToRegistryFromFiles(CombinePath(DropInFolderPath, path: [@namespace, ShardsPath]),
                @namespace, ShardRegistry, AppSerializerContext.Default.Shard);
            AddToRegistryFromFiles(CombinePath(DropInFolderPath, path: [@namespace, ConsumablesPath]),
                @namespace, ConsumableRegistry, AppSerializerContext.Default.Consumable);
            AddToRegistryFromFiles(CombinePath(DropInFolderPath, path: [@namespace, StatusEffectsPath]),
                @namespace, StatusEffectRegistry, AppSerializerContext.Default.StatusEffect);
        }
    }

    /// <summary>
    /// Returns the combined path described by the given collection of strings.
    /// </summary>
    /// <param name="folder">Starting point of the path.</param>
    /// <param name="path">Rest of the path elements.</param>
    /// <returns>An absolute path combined from every supplied string.</returns>
    private static string CombinePath(string folder, params System.ReadOnlySpan<string> path)
    {
        return Path.Combine(Path.GetFullPath(folder), Path.Join(path));
    }
}