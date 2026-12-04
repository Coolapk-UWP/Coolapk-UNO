using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CoolapkUNO.Models
{
    public abstract class Entity
    {
        [JsonPropertyName("entityId")]
        [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
        public int EntityID { get; init; }
        [JsonPropertyName("entityFixed")]
        [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
        public int EntityFixed { get; init; }
        [JsonPropertyName("entityType")]
        public string EntityType { get; init; }
        [JsonPropertyName("entityForward")]
        public string EntityForward { get; init; }

        public IEnumerable<Entity> AsEnumerable()
        {
            yield return this;
        }

        public override string ToString() => $"{GetType().Name}: {string.Join(" - ", EntityType, EntityID)}";
    }

    public sealed class NullEntity : Entity;

    [method: JsonConstructor]
    public sealed class DataContainer(JsonElement data, string message)
    {
        [JsonPropertyName("data")]
        public JsonElement Data => data;
        [JsonPropertyName("message")]
        public string Message => message;
    }
}
