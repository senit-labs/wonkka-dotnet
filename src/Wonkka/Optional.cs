using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Wonkka;

/// <summary>
/// A field of a partial update that the API reads in three ways: left out
/// (kept as it is), null (cleared) or a value. A property of this type that
/// was never assigned is left out of the request; assigning it, even
/// <c>null</c>, writes it:
/// <code>
/// new CustomerWrite { Name = "Paula", Email = null } // {"name":"Paula","email":null}
/// </code>
/// </summary>
[JsonConverter(typeof(OptionalConverterFactory))]
public readonly record struct Optional<T>
{
    private readonly T _value;

    public Optional(T value)
    {
        _value = value;
        IsSet = true;
    }

    /// <summary>False when nothing was assigned: the field is left out.</summary>
    public bool IsSet { get; }

    /// <summary>What was assigned, which may be null.</summary>
    public T Value =>
        IsSet ? _value : throw new InvalidOperationException("The field was left out.");

    public static implicit operator Optional<T>(T value) => new(value);

    public override string ToString() => IsSet ? _value?.ToString() ?? "null" : "(left out)";
}

internal sealed class OptionalConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert) =>
        typeToConvert.IsGenericType
        && typeToConvert.GetGenericTypeDefinition() == typeof(Optional<>);

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) =>
        (JsonConverter)Activator.CreateInstance(
            typeof(OptionalConverter<>).MakeGenericType(typeToConvert.GetGenericArguments()[0]))!;
}

internal sealed class OptionalConverter<T> : JsonConverter<Optional<T>>
{
    // A null in the JSON is a value that was set, not an absent one.
    public override bool HandleNull => true;

    public override Optional<T> Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options) =>
        new(JsonSerializer.Deserialize<T>(ref reader, options)!);

    public override void Write(
        Utf8JsonWriter writer,
        Optional<T> value,
        JsonSerializerOptions options)
    {
        // An unset one only gets here inside a list, where nothing can be left out.
        if (value.IsSet) JsonSerializer.Serialize(writer, value.Value, options);
        else writer.WriteNullValue();
    }
}
