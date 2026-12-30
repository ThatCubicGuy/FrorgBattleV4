using System;
using FrogBattleV4.Core.Abilities;
using FrogBattleV4.Core.Entities;

namespace FrogBattleV4.UI;

// WIP
public class GameFormatProvider : IFormatProvider, ICustomFormatter
{
    public static GameFormatProvider Instance { get; } = new();

    public object? GetFormat(Type? formatType) => formatType == typeof(ICustomFormatter) ? this : null;

    public string Format(string? format, object? arg, IFormatProvider? formatProvider)
    {
        return arg switch
        {
            ShardId id => "shard." + id.Value.ToString("D", formatProvider),
            FighterId id => "fighter." + id.Value.ToString("D", formatProvider),
            ConsumableId id => "consumable." + id.Value.ToString("D", formatProvider),
            IFormattable formattable => formattable.ToString(format, formatProvider),
            _ => $"{arg}",
        };
    }
}