#nullable enable
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace FrorgWork.Files;

/// <summary>
/// Provides static methods for deserializing JSON files directly into objects.
/// </summary>
public static class FileLoader
{
    /// <summary>
    /// Opens a text file, parses all of its text as a JSON value into an object
    /// using the provided JsonTypeInfo, and then closes the file.
    /// </summary>
    /// <param name="filePath">Path to the file to deserialize JSON from.</param>
    /// <param name="typeInfo">JSON type info of the type to deserialize to.</param>
    /// <typeparam name="TValue">Object type to deserialize to.</typeparam>
    /// <returns>A new object deserialized from the JSON contained in the given file.</returns>
    /// <exception cref="JsonException">
    /// The JSON is invalid.
    /// -or- <typeparamref name="TValue"/> is not compatible with the JSON.
    /// -or- There is remaining data in the string beyond a single JSON value.
    /// -or- The JSON value is null.
    /// </exception>
    [System.Diagnostics.Contracts.Pure]
    public static TValue Deserialize<TValue>(string filePath, JsonTypeInfo<TValue> typeInfo)
    {
        var text = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize(text, typeInfo) ?? throw new JsonException("JSON value cannot be null.");
    }

    /// <summary>
    /// Deserializes every file in the given directory to a dictionary
    /// using the file name without extension of the files read.
    /// </summary>
    /// <param name="dirPath">Path to the directory whose contents should be opened.</param>
    /// <param name="typeInfo">JSON type info of the type to deserialize to.</param>
    /// <param name="recurse">
    /// Whether to recurse into subdirectories. Files within subdirectories will have their keys
    /// separated by periods, i.e. a file such as dir1/dir2/file.json within the parent directory
    /// will be identified by dir1.dir2.file in the returned dictionary. Default is false.
    /// </param>
    /// <typeparam name="T">Object type to deserialize to.</typeparam>
    /// <returns>
    /// An <see cref="IReadOnlyDictionary&lt;string, TJson&gt;"/> containing objects deserialized
    /// from the specified directory, identified by their file names (excluding extensions).
    /// </returns>
    /// <exception cref="DirectoryNotFoundException">
    /// The requested directory was not found on the filesystem.
    /// </exception>
    [System.Diagnostics.Contracts.Pure]
    public static IReadOnlyDictionary<string, T> DeserializeDir<T>(string dirPath,
        JsonTypeInfo<T> typeInfo,
        bool recurse = false)
    {
        if (!Path.Exists(dirPath))
        {
            throw new DirectoryNotFoundException($"Directory {dirPath} was not found.");
        }

        return recurse ? DeserializeDirAllSubdirs(dirPath, typeInfo) : DeserializeDirTopOnly(dirPath, typeInfo);
    }

    /// <summary>
    /// Deserializes every file in the given directory to a dictionary
    /// using the file name without extension of the files read.
    /// This method creates any directories that do not already exist
    /// instead of throwing a <see cref="DirectoryNotFoundException"/>.
    /// </summary>
    /// <param name="dirPath">Path to the directory whose contents should be opened.</param>
    /// <param name="typeInfo">JSON type info of the type to deserialize to.</param>
    /// <param name="recurse">
    /// Whether to recurse into subdirectories. Files within subdirectories will have their keys
    /// separated by periods, i.e. a file such as dir1/dir2/file.json within the parent directory
    /// will be identified by dir1.dir2.file in the returned dictionary. Default is false.
    /// </param>
    /// <typeparam name="T">Object type to deserialize to.</typeparam>
    /// <returns>
    /// An <see cref="IReadOnlyDictionary&lt;string, TJson&gt;"/> containing objects deserialized
    /// from the specified directory, identified by their file names (excluding extensions).
    /// </returns>
    [System.Diagnostics.Contracts.Pure]
    public static IReadOnlyDictionary<string, T> SafeDeserializeDir<T>(string dirPath,
        JsonTypeInfo<T> typeInfo,
        bool recurse = false)
    {
        Directory.CreateDirectory(dirPath);
        return DeserializeDir(dirPath, typeInfo, recurse);
    }

    [System.Diagnostics.Contracts.Pure]
    private static Dictionary<string, T> DeserializeDirTopOnly<T>(string dirPath, JsonTypeInfo<T> typeInfo)
    {
        var files = Directory.GetFiles(dirPath, "*.json", SearchOption.TopDirectoryOnly);
        var dict = new Dictionary<string, T>(files.Length);

        foreach (var path in files)
        {
            try
            {
                var key = Path.GetFileNameWithoutExtension(path).Replace('.', '+');
                dict.Add(key, Deserialize(path, typeInfo));
            }
            catch (JsonException)
            {
                // We ignore invalid files for now
            }
        }

        return dict;
    }

    [System.Diagnostics.Contracts.Pure]
    private static Dictionary<string, T> DeserializeDirAllSubdirs<T>(string dirPath, JsonTypeInfo<T> typeInfo)
    {
        var files = Directory.GetFiles(dirPath, "*.json", SearchOption.AllDirectories);
        var dict = new Dictionary<string, T>(files.Length);

        foreach (var path in files)
        {
            try
            {
                var key = string.Join('.',
                    Path.ChangeExtension(Path.GetRelativePath(dirPath, path), null)
                        .Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
                dict.Add(key, Deserialize(path, typeInfo));
            }
            catch (JsonException)
            {
                // We ignore invalid files for now
            }
        }

        return dict;
    }
}