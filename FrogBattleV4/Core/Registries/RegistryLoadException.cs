using System;
using Microsoft.Xna.Framework.Content;

namespace FrogBattleV4.Core.Registries;

/// <summary>
/// The exception that is thrown when an issue is encountered while loading a registry.
/// </summary>
public class RegistryLoadException : ContentLoadException
{
    public RegistryLoadException() { }
    public RegistryLoadException(string message) : base(message) { }
    public RegistryLoadException(string message, Exception innerException) : base(message, innerException) { }
}