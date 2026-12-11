using System.Threading;

namespace FrogBattleV4.Core.Registries;

/// <summary>
/// Holds a reference to an entry inside a registry that 
/// </summary>
/// <typeparam name="TEntry">Type of the item to hold.</typeparam>
public class DeferredHolder<TEntry>
{
    internal DeferredHolder(ResourceKey<TEntry> key)
    {
        RegistryKey = key;
    }

    /// <summary>
    /// Gets the resource key of the registry that will contain this holder's referenced entry.
    /// </summary>
    public ResourceKey<TEntry> RegistryKey { get; }

    /// <summary>
    /// Gets the entry referenced by this holder.
    /// </summary>
    /// <returns>A reference to the held entry, if the registry that contains it was populated.</returns>
    /// <exception cref="ThreadStateException">
    /// The registry has not yet been populated with the held item.
    /// </exception>
    public TEntry Get()
    {
        if (true) // TODO (lmao)
        {
            throw new ThreadStateException("Registration was not yet finalized.");
        }
    }
}

/// <summary>
/// Provides static methods for less verbose creation of deferred holders.
/// </summary>
public static class DeferredHolder
{
    /// <summary>
    /// Creates a new deferred holder from the given deferred register for the provided entry.
    /// </summary>
    /// <param name="register">Deferred register that this entry was registered from.</param>
    /// <param name="entry">Name of the entry.</param>
    /// <typeparam name="TEntry">Type of the entry.</typeparam>
    /// <returns>
    /// A <see cref="DeferredHolder&lt;TEntry&gt;"/> that will automatically be populated with the registered item.
    /// </returns>
    public static DeferredHolder<TEntry> Create<TEntry>(
        DeferredRegister<TEntry> register,
        string entry)
    {
        return new DeferredHolder<TEntry>(new ResourceKey<TEntry>(
            new Identifier(entry, register.Namespace), register.TargetRegistry.Id));
    }
}