using System.Text.Json;
using System.Text.Json.Serialization;

namespace FrogBattleV4.JsonDeserialization;

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(Core.TextTranslatable))]
[JsonSerializable(typeof(Core.Entities.Fighter))]
[JsonSerializable(typeof(Core.Abilities.Shard))]
[JsonSerializable(typeof(Core.Abilities.Consumable))]
[JsonSerializable(typeof(Core.Modifiers.StatusEffects.StatusEffect))]
internal partial class AppSerializerContext : JsonSerializerContext
{
    public static readonly JsonSerializerOptions AsOptions;

    // Separately declare static constructor to avoid issues with initialization order.
    static AppSerializerContext()
    {
        AsOptions = new JsonSerializerOptions
        {
            TypeInfoResolver = Default,
        };
    }
}