namespace FrogBattleV4.Core.Registries;

/// <summary>
/// Describes a resource by its identifier and the registry it belongs to.
/// </summary>
/// <param name="Registry">Resource key for the registry that this key belongs to.</param>
/// <param name="Id">Namespaced identifier for this key.</param>
/// <typeparam name="T">Type of the item that this key references.</typeparam>
public record ResourceKey<T>(Identifier Registry, Identifier Id)
{
    public ResourceKey<Registry<T>> GetRegistryKey() => new(RootRegistry.Key.Id, Registry);
    public bool IsFor(ResourceKey<Registry<T>> registryKey) => Registry == registryKey.Id;
    public override string ToString() => $"{Registry.Path}.{Id.Namespace}.{Id.Path}";
}