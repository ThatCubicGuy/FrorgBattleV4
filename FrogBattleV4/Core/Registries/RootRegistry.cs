using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace FrogBattleV4.Core.Registries;

/// <summary>
/// Represents the singular root registry, which contains all other registries. This class cannot be inherited.
/// </summary>
public sealed class RootRegistry : Registry<object>
{
    public const string Name = "root";
    public static readonly Identifier Id = new(FrorgBattle.DefaultNamespace, Name);

    private RootRegistry() : base(Id)
    {
        // The root registry contains itself, as shown by its identifier.
        AddEntry(Id, this);
    }

    /// <summary>
    /// Gets a value indicating whether the root registry has been
    /// fully initialized and is ready to be utilized.
    /// </summary>
    public new static bool Frozen => ((Registry<object>)Instance).Frozen;

    /// <summary>
    /// Gets the resource key representing the root registry.
    /// </summary>
    public new static ResourceKey<RootRegistry> Key { get; } = new(Id, Id);

    /// <summary>
    /// Gets the singleton instance of the root registry.
    /// </summary>
    internal static RootRegistry Instance => field ??= new RootRegistry(); // Lazy initialization

    /// <summary>
    /// Searches two levels deep and returns the specified item
    /// contained in the registry contained in the root registry.
    /// </summary>
    /// <param name="key">Resource key of the item to retrieve.</param>
    /// <typeparam name="TEntry">Type of the item to retrieve.</typeparam>
    /// <returns>The specified item, found after querying its registry key in the root registry.</returns>
    [System.Diagnostics.Contracts.Pure]
    public static TEntry Retrieve<TEntry>(ResourceKey<TEntry> key) where TEntry : notnull
    {
        try
        {
            return ((Registry<TEntry>)Instance[key.Registry])[key.Entry];
        }
        catch (KeyNotFoundException e)
        {
            e.Data[string.Join('.', nameof(RootRegistry), nameof(Retrieve), "Key")] = key;
            throw;
        }
        catch (InvalidCastException e)
        {
            // Unlikely: registry exists but is not of type TEntry defined by the resource key
            throw new ArgumentException("Invalid resource key: type of item does not match type of registry", e)
            {
                Data =
                {
                    [string.Join('.', nameof(RootRegistry), nameof(Retrieve), "Key")] = key,
                },
            };
        }
    }

    [System.Diagnostics.Contracts.Pure]
    internal static Registry<T> GetRegistry<T>(ResourceKey<Registry<T>> key) where T : notnull
    {
        return Instance[key.Entry] as Registry<T> ??
               throw new InvalidOperationException("The requested registry was not found.");
    }

    internal static bool TryGetRegistry<T>(ResourceKey<Registry<T>> key,
        [MaybeNullWhen(false)] out Registry<T> registry) where T : notnull
    {
        if (key.Registry == Key.Entry && Instance[key.Entry] is Registry<T> r)
        {
            registry = r;
            return true;
        }

        registry = null;
        return false;
    }
}