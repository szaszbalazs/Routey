using Routey_Backend.Logic.DTO;
using Routey_Backend.Logic.Interfaces;
using System.Text;
using System.Text.Json;

namespace Routey_Backend.Logic
{
    public class MapHandlerLogic : IMapHandlerLogic
    {
        private readonly HttpClient _httpClient;
        private static readonly object _fileLock = new object();

        public MapHandlerLogic(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "RouteyApp/1.0");
        }

        public async Task<List<long>> ValidateClosureAsync(List<ClosurePointDTO> points)
        {
            if (points == null || points.Count < 2)
                throw new ArgumentException("Legalább 2 pont szükséges a validáláshoz.");

            var allInterpolatedPoints = new List<ClosurePointDTO>();

            for (int i = 0; i < points.Count - 1; i++)
            {
                allInterpolatedPoints.AddRange(InterpolatePoints(points[i], points[i + 1], 20));
            }
            allInterpolatedPoints.Add(points.Last());

            var queryBuilder = new StringBuilder();
            queryBuilder.AppendLine("[out:json][timeout:25];");
            queryBuilder.AppendLine("(");

            foreach (var p in allInterpolatedPoints)
            {
                string lat = p.Lat.ToString(System.Globalization.CultureInfo.InvariantCulture);
                string lon = p.Lng.ToString(System.Globalization.CultureInfo.InvariantCulture);
                queryBuilder.AppendLine($"  way[\"highway\"](around:15, {lat}, {lon});");
            }

            queryBuilder.AppendLine(");");
            queryBuilder.AppendLine("out ids;");

            var query = queryBuilder.ToString();

            var requestContent = new StringContent("data=" + Uri.EscapeDataString(query), Encoding.UTF8, "application/x-www-form-urlencoded");
            var response = await _httpClient.PostAsync("https://overpass-api.de/api/interpreter", requestContent);

            response.EnsureSuccessStatusCode();

            var jsonString = await response.Content.ReadAsStringAsync();
            var overpassData = JsonSerializer.Deserialize<OverpassResponse>(jsonString);

            if (overpassData == null || overpassData.Elements.Count == 0)
            {
                throw new InvalidOperationException("Nincs érvényes útszakasz a kijelölt vonalon.");
            }

            var validWayIds = overpassData.Elements.Select(e => e.Id).Distinct().ToList();

            if (validWayIds.Any())
            {
                lock (_fileLock)
                {
                    File.AppendAllLines("closures.txt", validWayIds.Select(id => id.ToString()));
                }
            }

            return validWayIds;
        }

        private List<ClosurePointDTO> InterpolatePoints(ClosurePointDTO start, ClosurePointDTO end, double intervalMeters)
        {
            var points = new List<ClosurePointDTO>();
            double distance = GetDistanceMeters(start.Lat, start.Lng, end.Lat, end.Lng);

            int steps = (int)Math.Max(1, Math.Ceiling(distance / intervalMeters));

            for (int i = 0; i < steps; i++)
            {
                double fraction = (double)i / steps;
                points.Add(new ClosurePointDTO
                {
                    Lat = start.Lat + (end.Lat - start.Lat) * fraction,
                    Lng = start.Lng + (end.Lng - start.Lng) * fraction
                });
            }
            return points;
        }

        private double GetDistanceMeters(double lat1, double lon1, double lat2, double lon2)
        {
            var R = 6371e3;
            var dLat = (lat2 - lat1) * Math.PI / 180;
            var dLon = (lon2 - lon1) * Math.PI / 180;
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }
    }
}