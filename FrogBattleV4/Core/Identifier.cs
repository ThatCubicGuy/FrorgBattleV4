using System;

namespace FrogBattleV4.Core;

/// <summary>
/// Contextual resource location indicating some manner of item in a registry or a registry itself.
/// </summary>
/// <param name="Namespace">Namespace of the resource ID; e.g. "frorgbattle".</param>
/// <param name="Path">Path of the resource ID; e.g. "root".</param>
public readonly record struct Identifier(string Namespace, string Path) : IFormattable
{
    /// <summary>
    /// Converts this instance of <see cref="Identifier"/>
    /// to string using a "namespace:path" format.
    /// </summary>
    /// <returns><c>$"{Namespace}:{Path}"</c>.</returns>
    public override string ToString() => $"{Namespace}:{Path}";

    public string ToString(string? format, IFormatProvider? formatProvider = null)
    {
        FormattableString formattable = format switch
        {
            "P" => $"{Path}",
            "N" => $"{Namespace}",
            "D" => $"{Namespace}.{Path}",
            "G" or null => $"{Namespace}:{Path}",
            _ => throw new FormatException("Unknown format string: " + format),
        };
        return formattable.ToString(formatProvider);
    }
}