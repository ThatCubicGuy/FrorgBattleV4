using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using System.Globalization;
using System.IO;
using System.Text.Json;

namespace FrorgWork;

/// <summary>
/// Provides localization through a JSON dictionary loaded from a file and supports formatting.
/// </summary>
public static class Localization
{
    [DisallowNull] private static Dictionary<string, string> _translationFile;

    /// <summary>
    /// Loads a JSON list of key-value pairs representing the translation map for use in game.
    /// </summary>
    /// <param name="filePath">The path to a file containing a JSON dictionary.</param>
    /// <remarks>All exceptions pertaining to <see cref="File.ReadAllText(string)"/> and
    /// <see cref="JsonSerializer.Deserialize&lt;TValue&gt;(string, JsonSerializerOptions?)"/>
    /// apply to this method as well.</remarks>
    public static void LoadTranslationFile(string filePath)
    {
        var jsonText = File.ReadAllText(filePath);
        _translationFile = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonText);
    }

    /// <summary>
    /// Gets the localization corresponding to the given key in the currently loaded translation file.
    /// </summary>
    /// <param name="key">Key to search in the dictionary.</param>
    /// <returns>The translated key, or the key if it does not appear in the dictionary.</returns>
    /// <exception cref="InvalidOperationException">No translation file loaded.</exception>
    [Pure]
    public static string GetTranslation(string key)
    {
        return _translationFile is not null
            ? _translationFile.GetValueOrDefault(key, key)
            : throw new InvalidOperationException("Translation file not loaded.");
    }

    /// <summary>
    /// Gets the localization and formats it with the given arguments, in order.
    /// </summary>
    /// <param name="formatKey">Dictionary key for the localization.</param>
    /// <param name="args">Format arguments.</param>
    /// <returns>Formatted translation.</returns>
    /// <exception cref="InvalidOperationException">No translation file loaded.</exception>
    [Pure]
    public static string GetTranslationFormatted(string formatKey, params ReadOnlySpan<object> args)
    {
        return string.Format(CultureInfo.CurrentCulture, GetTranslation(formatKey), args);
    }
}