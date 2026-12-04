using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Uno.Extensions;

namespace CoolapkUNO.Helpers
{
    public static class JsonElementHelper
    {
        /// <inheritdoc cref="JsonSerializer.Deserialize(JsonDocument, JsonTypeInfo)"/>
        public static TValue TryDeserialize<TValue>(this JsonElement element, JsonTypeInfo<TValue> jsonTypeInfo)
        {
            try
            {
                return element.Deserialize(jsonTypeInfo);
            }
            catch (JsonException ex)
            {
                typeof(JsonElementHelper).Log().LogError(ex, "TryDeserialize occurred some error. {message} (0x{hResult:X})", ex.GetMessage(), ex.HResult);
                return default;
            }
        }

        /// <inheritdoc cref="JsonElement.GetString"/>
        public static string TryGetString(this JsonElement element) => element.ValueKind == JsonValueKind.String ? element.GetString() : element.ToString();
    }
}
