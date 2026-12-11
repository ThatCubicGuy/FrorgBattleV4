using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace FrogBattleV4.Core.Registries;

/// <summary>
/// Encapsulates a set of entries, each registered under an identifier, optimized for efficient value retrieval.
/// </summary>
/// <param name="name">Name of this registry.</param>
/// <typeparam name="TEntry">Type of entries stored within this registry.</typeparam>
public class Registry<TEntry>(string name)
{
    private Dictionary<Identifier, TEntry>? _pending = new();
    private FrozenDictionary<Identifier, TEntry>? _entries;

    public ResourceKey<Registry<TEntry>> Key { get; } = new( RootRegistry.Key.Id,
        new Identifier(Identifier.DefaultNamespace, name));

    [MemberNotNullWhen(true, "_entries")]
    [MemberNotNullWhen(false, "_pending")]
    public bool Frozen { get; private set; }

    /// <summary>
    /// Gets the entry with the given identifier in this registry.
    /// </summary>
    /// <param name="id">Identifier to look up.</param>
    /// <exception cref="InvalidOperationException">The registry was not frozen yet.</exception>
    public TEntry this[Identifier id] => Frozen
        ? _entries[id]
        : throw new InvalidOperationException($"Registry {Key} has not yet been frozen.");

    public bool TryGetEntry(Identifier id, [MaybeNullWhen(false)] out TEntry entry)
    {
        if (Frozen && _entries.TryGetValue(id, out entry)) return true;
        entry = default;
        return false;
    }

    /// <summary>
    /// Freezes the registry with its current entries. No more changes may occur after freezing.
    /// </summary>
    /// <exception cref="InvalidOperationException">The registry is already frozen.</exception>
    public void Freeze()
    {
        lock (this)
        {
            if (Frozen)
            {
                throw new InvalidOperationException($"Registry {Key} has already been frozen.");
            }

            _entries = _pending.ToFrozenDictionary();
            _pending = null;
            Frozen = true;
        }
    }

    /// <summary>
    /// Adds a new entry to the pending list.
    /// </summary>
    /// <param name="id">Identifier of the entry to add.</param>
    /// <param name="entry">Entry to add.</param>
    /// <exception cref="InvalidOperationException">The registry has already been frozen.</exception>
    internal void AddEntry(Identifier id, TEntry entry)
    {
        lock (this)
        {
            if (Frozen)
            {
                throw new InvalidOperationException($"Registry {Key} has already been frozen.");
            }

            _pending[id] = entry;
        }
    }

    /// <summary>
    /// Tries adding a new entry to the pending list.
    /// </summary>
    /// <param name="id">Identifier of the entry to add.</param>
    /// <param name="entry">Entry to add.</param>
    /// <exception cref="InvalidOperationException">The registry has already been frozen.</exception>
    /// <returns>True if the key was successfully added, false otherwise.</returns>
    internal bool TryAddEntry(Identifier id, TEntry entry)
    {
        lock (this)
        {
            return Frozen
                ? throw new InvalidOperationException($"Registry {Key} has already been frozen.")
                : _pending.TryAdd(id, entry);
        }
    }
}