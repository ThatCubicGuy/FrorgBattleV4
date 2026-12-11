using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FrogBattleV4.Core.Abilities;
using FrogBattleV4.Core.Entities;
using FrogBattleV4.Core.Modifiers.StatusEffects;

namespace FrogBattleV4.Core.Registries;

/// <summary>
/// Facilitates deferred registration for entries of any type.
/// </summary>
/// <param name="namespace">Namespace for this deferred register.</param>
/// <typeparam name="TEntry">Type of the entries in the register.</typeparam>
public class DeferredRegister<TEntry>(string @namespace, ResourceKey<Registry<TEntry>> registryKey)
{
    private readonly Dictionary<string, Func<TEntry>> _supplierDictionary = new(StringComparer.Ordinal);
    private readonly TaskCompletionSource<Registry<TEntry>> _registryCompletionSource = new();
    public string Namespace { get; } = @namespace;
    public ResourceKey<Registry<TEntry>> TargetRegistry { get; } = registryKey;

    /// <summary>
    /// Gets a task that will finalize when the registry finishes loading.
    /// </summary>
    public Task<Registry<TEntry>> CompletionTask => _registryCompletionSource.Task;

    /// <summary>
    /// Adds a new entry to the list of entries to register and
    /// returns a <see cref="DeferredHolder&lt;TEntry&gt;"/> for this entry.
    /// </summary>
    /// <param name="name">
    /// The new entry's name. It will automatically have the namespace prefixed.
    /// </param>
    /// <param name="supplier">
    /// A factory for the created entry. The factory should not cache the created entry.
    /// </param>
    /// <returns>
    /// A deferred holder for  the registered entry.
    /// </returns>
    /// <seealso cref="DeferredHolder&lt;TEntry&gt;"/>
    public DeferredHolder<TEntry> Register(string name, Func<TEntry> supplier)
    {
        _supplierDictionary.Add(name, supplier);
        return DeferredHolder.Create(this, name);
    }

    internal void OnRegistrationFinalized(IAsyncResult result)
    {
        if (result is not Task<Registry<TEntry>> task)
        {
            throw new ArgumentException("The result must be a Task<Registry<TEntry>>.", nameof(result));
        }

        if (!task.IsCompleted)
        {
            throw new ThreadStateException("Registration was not completed.");
        }

        _registryCompletionSource.SetFromTask(task);
    }
}

/// <summary>
/// Provides functionality for deferred registry loading.
/// </summary>
public static class DeferredRegister
{
    public static Fighters CreateFighters(string ns) => new(ns);
    public static Shards CreateShards(string ns) => new(ns);
    public static Consumables CreateConsumables(string ns) => new(ns);
    public static StatusEffects CreateStatusEffects(string ns) => new(ns);

    /// <summary>
    /// Creates a new instance of a generic <see cref="DeferredRegister&lt;TEntry&gt;"/>.
    /// </summary>
    /// <param name="namespace">Namespace under which entries will be registered.</param>
    /// <param name="registryKey">Key for the registry to which entries will be added.</param>
    /// <typeparam name="TEntry">Type of items that will be registered.</typeparam>
    /// <returns>
    /// A <see cref="DeferredRegister&lt;TEntry&gt;"/> that will add entries
    /// to the registry with the given key under the specified namespace.
    /// </returns>
    public static DeferredRegister<TEntry> Create<TEntry>(string @namespace, ResourceKey<Registry<TEntry>> registryKey)
    {
        return new DeferredRegister<TEntry>(@namespace, registryKey);
    }

    public class Fighters : DeferredRegister<Fighter>
    {
        internal Fighters(string @namespace) : base(@namespace, BuiltInRegistries.Fighters)
        {
        }
    }

    public class Shards : DeferredRegister<Shard>
    {
        internal Shards(string @namespace) : base(@namespace, BuiltInRegistries.Shards)
        {
        }
    }

    public class Consumables : DeferredRegister<Consumable>
    {
        internal Consumables(string @namespace) : base(@namespace, BuiltInRegistries.Consumables)
        {
        }
    }

    public class StatusEffects : DeferredRegister<StatusEffect>
    {
        internal StatusEffects(string @namespace) : base(@namespace, BuiltInRegistries.StatusEffects)
        {
        }
    }
}