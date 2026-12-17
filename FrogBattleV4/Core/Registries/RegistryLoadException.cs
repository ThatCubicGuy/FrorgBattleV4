using System;
using Microsoft.Xna.Framework.Content;

namespace FrogBattleV4.Core.Registries;

public class RegistryLoadException : ContentLoadException
{
    public RegistryLoadException() { }
    public RegistryLoadException(string message) : base(message) { }
    public RegistryLoadException(string message, Exception innerException) : base(message, innerException) { }
}