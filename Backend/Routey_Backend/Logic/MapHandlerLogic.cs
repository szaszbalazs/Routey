using Routey_Backend.Logic.DTO;
using Routey_Backend.Logic.Interfaces;
using System.Text;
using System.Text.Json;

namespace Routey_Backend.Logic
{
    public class MapHandlerLogic : IMapHandlerLogic
    {
        private readonly HttpClient _httpClient;

        public MapHandlerLogic(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "RouteyApp/1.0");
        }

        public async Task<List<long>> ValidateClosureAsync(List<ClosurePointDTO> points)
        {
            var validWayIds = new List<long>();

            if (points == null || points.Count < 2)
                throw new ArgumentException("Legalább 2 pont szükséges a validáláshoz.");

            for (int i = 0; i < points.Count - 1; i++)
            {
                var pointA = points[i];
                var pointB = points[i + 1];

                string query = $@"
                    [out:json][timeout:10];
                    way[""highway""](around:15, {pointA.Lat.ToString(System.Globalization.CultureInfo.InvariantCulture)}, {pointA.Lng.ToString(System.Globalization.CultureInfo.InvariantCulture)})
                                   (around:15, {pointB.Lat.ToString(System.Globalization.CultureInfo.InvariantCulture)}, {pointB.Lng.ToString(System.Globalization.CultureInfo.InvariantCulture)});
                    out tags;";

                var requestContent = new StringContent("data=" + Uri.EscapeDataString(query), Encoding.UTF8, "application/x-www-form-urlencoded");
                var response = await _httpClient.PostAsync("https://overpass-api.de/api/interpreter", requestContent);

                response.EnsureSuccessStatusCode();

                var jsonString = await response.Content.ReadAsStringAsync();
                var overpassData = JsonSerializer.Deserialize<OverpassResponse>(jsonString);

                if (overpassData == null || overpassData.Elements.Count == 0)
                {
                    throw new InvalidOperationException($"Nincs érvényes útszakasz a {i + 1}. és {i + 2}. pont között.");
                }

                var way = overpassData.Elements.First();

                Console.WriteLine($"Valid szakasz megtalálva! Way ID: {way.Id}, Típus: {way.Tags.GetValueOrDefault("highway")}");

                if (!validWayIds.Contains(way.Id))
                {
                    validWayIds.Add(way.Id);
                }
            }
            if (validWayIds.Any())
            {
                var filePath = "closures.txt";

                lock (filePath)
                {
                    File.AppendAllLines(filePath, validWayIds.Select(id => id.ToString()));
                }
            }

            return validWayIds;
        }
    }
}
