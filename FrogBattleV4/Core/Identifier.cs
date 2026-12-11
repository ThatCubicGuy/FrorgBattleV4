namespace FrogBattleV4.Core;

/// <summary>
/// Contextual resource location indicating some manner of registry item.
/// </summary>
/// <param name="Namespace">Namespace of the resource ID; e.g. "frorgbattle".</param>
/// <param name="Path">Path of the resource ID; e.g. "root".</param>
public readonly record struct Identifier(string Path, string Namespace = Identifier.DefaultNamespace)
{
    public const string DefaultNamespace = "frorgbattle";
    public override string ToString() => $"{Namespace}:{Path}";
}