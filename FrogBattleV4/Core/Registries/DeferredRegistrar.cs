using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using FrogBattleV4.Core.Abilities;
using FrogBattleV4.Core.Entities;
using FrogBattleV4.Core.Modifiers.StatusEffects;

namespace FrogBattleV4.Core.Registries;

// WIP CLASS - Deferred registration might be implemented at a later date.

/// <summary>
/// Facilitates deferred registration for entries of any type.
/// </summary>
/// <param name="namespace">Namespace for this deferred register.</param>
/// <typeparam name="TEntry">Type of the entries in the register.</typeparam>
[Experimental("FRORG001",
    Message = "Deferred registration is a work in progress and " +
              "not guaranteed to be present in the final product.")]
public class DeferredRegistrar<TEntry>(string @namespace, ResourceKey<Registry<TEntry>> registryKey)
    where TEntry : notnull
{
    private readonly Dictionary<string, Func<TEntry>> _supplierDictionary = new(StringComparer.InvariantCulture);

    /// <summary>
    /// Gets the namespace under which all items added
    /// through this DeferredRegistrar are registered.
    /// </summary>
    public string Namespace { get; } = @namespace;

    /// <summary>
    /// Gets the resource key referencing the registry which
    /// this DeferredRegistrar is registering items for.
    /// </summary>
    public ResourceKey<Registry<TEntry>> TargetRegistryKey { get; } = registryKey;

    /// <summary>
    /// Adds a new entry to the list of entries to register.
    /// </summary>
    /// <param name="name">
    ///     The new entry's name. It will automatically have the namespace prefixed.
    /// </param>
    /// <param name="supplier">
    ///     A factory for the created entry. The factory should not cache the created entry.
    /// </param>
    /// <returns>
    /// A deferred holder for the registered entry.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// The name specified for the added entry was already registered through this instance.
    /// </exception>
    public DeferredHolder<TEntry> Register(string name, Func<TEntry> supplier)
    {
        try
        {
            _supplierDictionary.Add(name, supplier);
        }
        catch (ArgumentException e) when (e.ParamName == nameof(name))
        {
            throw new ArgumentException("The supplied name was already registered.", nameof(name), e);
        }
        return DeferredHolder.Create(this, name);
    }

    internal void FinalizeRegistration(Registry<TEntry> registry)
    {
        foreach (var kvp in _supplierDictionary)
        {
            registry.AddEntry(new Identifier(Namespace, kvp.Key), kvp.Value);
        }
    }
}

/// <summary>
/// Provides functionality for deferred registry loading.
/// </summary>
[Experimental("FRORG001")]
public static class DeferredRegistrar
{
    public static Fighters CreateFighters(string ns) => new(ns);
    public static Shards CreateShards(string ns) => new(ns);
    public static Consumables CreateConsumables(string ns) => new(ns);
    public static StatusEffects CreateStatusEffects(string ns) => new(ns);

    /// <summary>
    /// Creates a new instance of a generic <see cref="DeferredRegistrar&lt;TEntry&gt;"/>.
    /// </summary>
    /// <param name="namespace">Namespace under which entries will be registered.</param>
    /// <param name="registryKey">Key for the registry to which entries will be added.</param>
    /// <typeparam name="TEntry">Type of items that will be registered.</typeparam>
    /// <returns>
    /// A <see cref="DeferredRegistrar&lt;TEntry&gt;"/> that will add entries
    /// to the registry with the given key under the specified namespace.
    /// </returns>
    [System.Diagnostics.Contracts.Pure]
    public static DeferredRegistrar<TEntry> Create<TEntry>(string @namespace, ResourceKey<Registry<TEntry>> registryKey)
        where TEntry : notnull
    {
        return new DeferredRegistrar<TEntry>(@namespace, registryKey);
    }

    public class Fighters : DeferredRegistrar<Fighter>
    {
        internal Fighters(string @namespace) : base(@namespace, BuiltInRegistries.Fighters) { }
    }

    public class Shards : DeferredRegistrar<Shard>
    {
        internal Shards(string @namespace) : base(@namespace, BuiltInRegistries.Shards) { }
    }

    public class Consumables : DeferredRegistrar<Consumable>
    {
        internal Consumables(string @namespace) : base(@namespace, BuiltInRegistries.Consumables) { }
    }

    public class StatusEffects : DeferredRegistrar<StatusEffect>
    {
        internal StatusEffects(string @namespace) : base(@namespace, BuiltInRegistries.StatusEffects) { }
    }
}