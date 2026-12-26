using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;

namespace FrogBattleV4.Core.Registries;

/// <summary>
/// Encapsulates a set of entries, each registered under a namespaced identifier,
/// optimized for efficient value retrieval.
/// </summary>
/// <typeparam name="TEntry">Type of entries stored within this registry.</typeparam>
public class Registry<TEntry> where TEntry : notnull
{
    private Dictionary<Identifier, EntryOrFactory>? _pending = new();
    private FrozenDictionary<Identifier, TEntry>? _entries;

    // Used to synchronize access to this registry.
    private Lock SyncRoot { get; } = new();
    private InvalidOperationException NotFrozenException => new($"Registry {Key} has not yet been frozen.");
    private InvalidOperationException AlreadyFrozenException => new($"Registry {Key} has already been frozen.");

    /// <summary>
    /// Creates a new <see cref="Registry&lt;TEntry&gt;"/> with the specified resource key.
    /// </summary>
    /// <param name="registryKey">Resource key representing this registry.</param>
    public Registry(ResourceKey<Registry<TEntry>> registryKey)
    {
        Key = registryKey;
    }

    /// <summary>
    /// Creates a new <see cref="Registry&lt;TEntry&gt;"/> with the
    /// given identifier which is placed in the root registry.
    /// </summary>
    /// <param name="identifier">Namespaced identifier for this registry.</param>
    protected Registry(Identifier identifier)
    {
        Key = new ResourceKey<Registry<TEntry>>(RootRegistry.Id, identifier);
    }

    /// <summary>
    /// Gets a collection containing the resource keys of every entry in this registry.
    /// </summary>
    /// <exception cref="InvalidOperationException">The registry was not frozen.</exception>
    public ImmutableArray<ResourceKey<TEntry>> Entries => Frozen
        ? field.IsDefault
            ? field = [.. _entries!.Keys.Select(id => ResourceKey.Create(Key, id))]
            : field
        : throw NotFrozenException;

    /// <summary>
    /// Gets the resource key representing this registry.
    /// </summary>
    public ResourceKey<Registry<TEntry>> Key { get; }

    /// <summary>
    /// Indicates whether this registry has been
    /// frozen and supports retrieval of entries.
    /// </summary>
    public bool Frozen { get; private set; }

    /// <summary>
    /// Returns the amount of entries loaded in this registry.
    /// </summary>
    /// <exception cref="InvalidOperationException">The registry was not frozen.</exception>
    public int Count => Frozen ? _entries!.Count : throw NotFrozenException;

    /// <summary>
    /// Gets the entry with the given identifier in this registry.
    /// </summary>
    /// <param name="id">Identifier to look up.</param>
    /// <exception cref="InvalidOperationException">The registry was not frozen.</exception>
    /// <exception cref="KeyNotFoundException">The requested ID does not exist in the registry.</exception>
    public TEntry this[Identifier id] => Frozen ? _entries![id] : throw NotFrozenException;

    /// <summary>
    /// Tries getting the entry associated with the specified ID.
    /// </summary>
    /// <param name="id">Identifier of the entry to get.</param>
    /// <param name="entry">
    /// When this method returns true, contains the value associated with the specified ID;
    /// otherwise, the default value for type <typeparamref name="TEntry"/>.
    /// </param>
    /// <returns>True if the registry is frozen and the key was found; otherwise, false.</returns>
    [System.Diagnostics.Contracts.Pure]
    public bool TryGetEntry(Identifier id, [MaybeNullWhen(false)] out TEntry entry)
    {
        if (Frozen && _entries!.TryGetValue(id, out entry)) return true;
        entry = default;
        return false;
    }

    /// <summary>
    /// Freezes the registry with its current entries. No more changes may occur after freezing.
    /// </summary>
    /// <exception cref="InvalidOperationException">The registry has already been frozen.</exception>
    internal void Freeze()
    {
        lock (SyncRoot)
        {
            if (Frozen) throw AlreadyFrozenException;

            _entries = _pending!.ToFrozenDictionary(key => key.Key, value => value.Value switch
            {
                TEntry entry => entry,
                Func<TEntry> factory => factory.Invoke(),
            });
            _pending = null;
            Frozen = true;
        }
    }

    /// <summary>
    /// Adds a new entry to the pending list.
    /// </summary>
    /// <param name="id">Identifier of the entry to add.</param>
    /// <param name="factory">Factory for the entry to add.</param>
    /// <exception cref="InvalidOperationException">The registry has already been frozen.</exception>
    internal void AddEntry(Identifier id, Func<TEntry> factory) => AddPending(id, factory);

    /// <summary>
    /// Adds a new entry to the pending list.
    /// </summary>
    /// <param name="id">Identifier of the entry to add.</param>
    /// <param name="entry">Entry to add.</param>
    /// <exception cref="InvalidOperationException">The registry has already been frozen.</exception>
    internal void AddEntry(Identifier id, TEntry entry) => AddPending(id, entry);

    /// <summary>
    /// Tries adding a new entry to the pending list.
    /// </summary>
    /// <param name="id">Identifier of the entry to add.</param>
    /// <param name="entry">Entry to add.</param>
    /// <exception cref="InvalidOperationException">The registry has already been frozen.</exception>
    /// <returns>True if the entry was successfully added, false otherwise.</returns>
    internal bool TryAddEntry(Identifier id, TEntry entry) => TryAddPending(id, entry);

    /// <summary>
    /// Tries adding a new entry to the pending list.
    /// </summary>
    /// <param name="id">Identifier of the entry to add.</param>
    /// <param name="factory">Factory for the entry to add.</param>
    /// <exception cref="InvalidOperationException">The registry has already been frozen.</exception>
    /// <returns>True if the factory was successfully added, false otherwise.</returns>
    internal bool TryAddEntry(Identifier id, Func<TEntry> factory) => TryAddPending(id, factory);

    /// <exception cref="InvalidOperationException">The registry is frozen.</exception>
    /// <exception cref="ArgumentException">Added entry ID is already present.</exception>
    private void AddPending(Identifier id, EntryOrFactory entryOrFactory)
    {
        lock (SyncRoot)
        {
            if (Frozen) throw AlreadyFrozenException;

            _pending!.Add(id, entryOrFactory);
        }
    }

    private bool TryAddPending(Identifier id, EntryOrFactory entryOrFactory)
    {
        lock (SyncRoot)
        {
            return !Frozen && _pending!.TryAdd(id, entryOrFactory);
        }
    }

    private union EntryOrFactory(TEntry, Func<TEntry>);
}