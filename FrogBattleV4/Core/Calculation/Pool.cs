using System;
using System.Text.Json.Serialization;

namespace FrogBattleV4.Core.Calculation;

public sealed class Pool(double capacity)
{
    public double Capacity { get; set; } = capacity;

    [JsonIgnore]
    public double Value
    {
        get;
        set => field = Math.Clamp(value, 0, Capacity);
    }
}