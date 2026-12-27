using System;
using System.Text.Json.Serialization;

namespace FrogBattleV4.Core.Calculation;

public sealed class Pool(double capacity) : IFormattable
{
    public double Capacity { get; set; } = capacity;

    [JsonIgnore]
    public double Value
    {
        get;
        set => field = Math.Clamp(value, 0, Capacity);
    }

    public override string ToString()
    {
        return $"{nameof(Capacity)}: {Capacity}, {nameof(Value)}: {Value}";
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        if (format is null) return ToString();
        FormattableString formattable = char.ToUpperInvariant(format[0]) switch
        {
            'P' => $"{((float)Value / Capacity).ToString(format, formatProvider)}",
            'R' => $"{Value:F0}/{Capacity:F0}",
            _ => $"{nameof(Capacity)}: {Capacity}, {nameof(Value)}: {Value}",
        };
        return formattable.ToString(formatProvider);
    }
}