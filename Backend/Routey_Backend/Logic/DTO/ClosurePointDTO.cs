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

    public class OverpassGeometry
    {
        [JsonPropertyName("lat")]
        public double Lat { get; set; }

        [JsonPropertyName("lon")]
        public double Lon { get; set; }
    }

    public class OverpassElement
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("tags")]
        public Dictionary<string, string> Tags { get; set; } = new();

        [JsonPropertyName("geometry")]
        public List<OverpassGeometry> Geometry { get; set; }
    }

    public class ClosedWayDTO
    {
        public long WayId { get; set; }
        public List<ClosurePointDTO> Coordinates { get; set; } = new();
    }
}
