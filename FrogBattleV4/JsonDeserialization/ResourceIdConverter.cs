using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using FrogBattleV4.Core;

namespace FrogBattleV4.JsonDeserialization;

internal class ResourceIdConverter<TResourceId> : JsonConverter<TResourceId> where TResourceId : struct, IResourceId
{
    public override TResourceId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException("Expected a string.");
        }

        var value = reader.GetString()!.Normalize().ToLowerInvariant();

        var strings = value.Split(':');

        return new TResourceId
        {
            Value = strings.Length switch
            {
                2 => new Identifier
                {
                    Namespace = strings[0],
                    Path = strings[1],
                },
                // If the identifier has no namespace, assume default.
                1 => new Identifier(strings[0]),
                _ => throw new FormatException(
                    "Resource id must contain at most one colon."),
            },
        };
    }

    public override void Write(Utf8JsonWriter writer, TResourceId value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.Value.ToString());
    }
}

public interface IResourceId
{
    Identifier Value { get; init; }
}