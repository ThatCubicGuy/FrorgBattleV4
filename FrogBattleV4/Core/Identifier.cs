namespace FrogBattleV4.Core;

/// <summary>
/// Contextual resource location indicating some manner of item in a registry or a registry itself.
/// </summary>
/// <param name="Namespace">Namespace of the resource ID; e.g. "frorgbattle".</param>
/// <param name="Path">Path of the resource ID; e.g. "root".</param>
public readonly record struct Identifier(string Namespace, string Path)
{
    public override string ToString() => $"{Namespace}:{Path}";
}