using System.Diagnostics.CodeAnalysis;
using System.Threading;

namespace FrogBattleV4.Core.Registries;

// WIP CLASS - Unsure if this is even useful at this point in time.

/// <summary>
/// Holds a reference to an entry inside a registry that will
/// provide access to the created entry after registry initialization.
/// </summary>
/// <typeparam name="TEntry">Type of the item to hold.</typeparam>
[Experimental("FRORG001",
    Message = "Deferred registration is a work in progress and " +
              "not guaranteed to be present in the final product.")]
public class DeferredHolder<TEntry> where TEntry : notnull
{
    internal DeferredHolder(ResourceKey<TEntry> key)
    {
        Key = key;
    }

    /// <summary>
    /// Gets the resource key for the entry that this holder is referencing.
    /// </summary>
    public ResourceKey<TEntry> Key { get; }

    /// <summary>
    /// Gets the entry referenced by this holder.
    /// </summary>
    /// <returns>A reference to the held entry, if the registry that contains it was populated.</returns>
    /// <exception cref="ThreadStateException">
    /// The registry has not yet been populated with the held item.
    /// </exception>
    public TEntry Get()
    {
        return RootRegistry.Frozen
            ? RootRegistry.Retrieve(Key)
            : throw new ThreadStateException("Registration was not yet finalized.");
    }

    public ResourceKey<Registry<TEntry>> GetRegistryKey()
    {
        return Key.GetRegistryKey();
    }
}

/// <summary>
/// Provides static methods for simplified creation of deferred holders.
/// </summary>
[Experimental("FRORG001")]
public static class DeferredHolder
{
    /// <summary>
    /// Creates a new deferred holder from the given deferred registrar for the provided entry.
    /// </summary>
    /// <param name="registrar">Deferred registrar that this entry was registered from.</param>
    /// <param name="entry">Name of the entry.</param>
    /// <typeparam name="TEntry">Type of the entry.</typeparam>
    /// <returns>
    /// A <see cref="DeferredHolder&lt;TEntry&gt;"/> that will automatically be populated with the registered item.
    /// </returns>
    public static DeferredHolder<TEntry> Create<TEntry>(
        DeferredRegistrar<TEntry> registrar,
        string entry) where TEntry : notnull
    {
        return new DeferredHolder<TEntry>(new ResourceKey<TEntry>(
            Registry: registrar.TargetRegistryKey.Entry,
            Entry: new Identifier(registrar.Namespace, entry)));
    }
}