using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Wonkka;

/// <summary>How the SDK reads and writes the API's JSON.</summary>
public static class WonkkaJson
{
    /// <summary>
    /// The options to read one of the SDK's types with, as when turning an
    /// event's <see cref="Event.Data"/> into what it is about:
    /// <c>data.Deserialize&lt;Order&gt;(WonkkaJson.Options)</c>.
    /// </summary>
    public static JsonSerializerOptions Options { get; } = Create();

    private static JsonSerializerOptions Create()
    {
        var options = new JsonSerializerOptions
        {
            TypeInfoResolver = new DefaultJsonTypeInfoResolver
            {
                Modifiers =
                {
                    // `required` is for whoever builds a request. An answer that
                    // lacks a field must still be read, not thrown away.
                    static type =>
                    {
                        foreach (var property in type.Properties) property.IsRequired = false;
                    },
                },
            },
        };
        // Shared by every caller: nobody may change it.
        options.MakeReadOnly();
        return options;
    }
}
