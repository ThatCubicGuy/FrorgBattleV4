using System;

namespace FrogBattleV4.Core.Registries;

/// <summary>
/// Describes a resource by its identifier and the registry it belongs to.
/// </summary>
/// <param name="Registry">Identifier of the registry that this key belongs to.</param>
/// <param name="Entry">Namespaced identifier for this key.</param>
/// <typeparam name="T">Type of the item that this key references.</typeparam>
public sealed record ResourceKey<T>(Identifier Registry, Identifier Entry) : IFormattable where T : notnull
{
    /// <summary>
    /// Gets the root ResourceKey associated with the registry containing this entry.
    /// </summary>
    /// <returns>A new ResourceKey representing the containing registry.</returns>
    [System.Diagnostics.Contracts.Pure]
    public ResourceKey<Registry<T>> GetRegistryKey() => new(Registry: RootRegistry.Key.Entry, Entry: Registry);

    /// <summary>
    /// Determines this resource key references an item in the registry with the provided resource key.
    /// </summary>
    /// <param name="registryKey">Key for the registry to check belonging to.</param>
    /// <returns>True if this key belongs to the specified registry, false otherwise.</returns>
    [System.Diagnostics.Contracts.Pure]
    public bool IsFor(ResourceKey<Registry<T>> registryKey) => Registry == registryKey.Entry;

    /// <summary>
    /// Converts this instance of <see cref="ResourceKey&lt;T&gt;"/> to string
    /// using a "namespace:registry/namespace:entry" format.
    /// </summary>
    /// <returns>A string representation of this ResourceKey.</returns>
    [System.Diagnostics.Contracts.Pure]
    public override string ToString() => $"{Registry}/{Entry}";

    /// <summary>
    /// Allows simple formatting of this resource key into a localizable format.
    /// </summary>
    /// <param name="format">One of <c>L</c>, <c>G</c>. Default is <c>G</c>.</param>
    /// <param name="formatProvider">An object that can provide formatting for this instance.</param>
    /// <returns>A <see cref="string"/> representation of this <see cref="ResourceKey&lt;T&gt;"/>.</returns>
    /// <exception cref="FormatException"><paramref name="format"/> is invalid.</exception>
    [System.Diagnostics.Contracts.Pure]
    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        return format?.ToUpperInvariant() switch
        {
            "L" => $"{Registry.ToString("P", formatProvider)}.{Entry.ToString("D", formatProvider)}",
            "G" or null => ToString(),
            _ => throw new FormatException("Unknown format string: " + format),
        };
    }
}

/// <summary>
/// Provides static methods for simplified creation of resource keys.
/// </summary>
public static class ResourceKey
{
    /// <summary>
    /// Creates a new <see cref="ResourceKey&lt;T&gt;"/> instance from a registry key and a provided identifier.
    /// </summary>
    /// <param name="registryKey">Resource key of the registry that this entry belongs to.</param>
    /// <param name="id">Identifier for this entry.</param>
    [System.Diagnostics.Contracts.Pure]
    public static ResourceKey<T> Create<T>(ResourceKey<Registry<T>> registryKey, Identifier id) where T : notnull
    {
        return new ResourceKey<T>(registryKey.Entry, id);
    }
}