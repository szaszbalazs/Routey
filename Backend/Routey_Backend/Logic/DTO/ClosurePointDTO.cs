using System.Text.Json.Serialization;

namespace Routey_Backend.Logic.DTO
{
    public class ClosurePointDTO
    {
        public double Lat { get; set; }
        public double Lng { get; set; }

    }
    public class OverpassResponse
    {
        [JsonPropertyName("elements")]
        public List<OverpassElement> Elements { get; set; } = new();
    }

    public class OverpassElement
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("tags")]
        public Dictionary<string, string> Tags { get; set; } = new();
    }
}
