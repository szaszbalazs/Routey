using Routey_Backend.Logic.DTO;
using Routey_Backend.Logic.Interfaces;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;

namespace Routey_Backend.Logic
{
    public class MapHandlerLogic : IMapHandlerLogic, IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly Channel<long> _closureIdChannel;
        private readonly Task _fileWriterTask;
        private readonly CancellationTokenSource _cts;

        private readonly SemaphoreSlim _fileLock = new SemaphoreSlim(1, 1);
        private readonly string _fileName = "closures.txt";

        public MapHandlerLogic(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "RouteyApp/1.0");
            _closureIdChannel = Channel.CreateUnbounded<long>();
            _cts = new CancellationTokenSource();
            _fileWriterTask = Task.Run(() => ProcessFileWritingAsync(_cts.Token));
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

            foreach (var wayId in validWayIds)
            {
                _closureIdChannel.Writer.TryWrite(wayId);
            }

            return validWayIds;
        }

        private async Task ProcessFileWritingAsync(CancellationToken cancellationToken)
        {
            var buffer = new List<string>();

            try
            {
                await foreach (var wayId in _closureIdChannel.Reader.ReadAllAsync(cancellationToken))
                {
                    buffer.Add(wayId.ToString());

                    if (buffer.Count >= 10 || !_closureIdChannel.Reader.TryPeek(out _))
                    {
                        await _fileLock.WaitAsync(cancellationToken);
                        try
                        {
                            await File.AppendAllLinesAsync(_fileName, buffer, cancellationToken);
                        }
                        finally
                        {
                            _fileLock.Release();
                        }
                        buffer.Clear();
                    }
                }
            }
            catch (OperationCanceledException)
            {
                if (buffer.Any())
                {
                    _fileLock.Wait();
                    try { File.AppendAllLines(_fileName, buffer); }
                    finally { _fileLock.Release(); }
                }
            }
        }

        public async Task<List<ClosedWayDTO>> GetClosuresAsync()
        {
            var result = new List<ClosedWayDTO>();

            if (!File.Exists(_fileName)) return result;

            List<string> lines;

            await _fileLock.WaitAsync();
            try
            {
                lines = (await File.ReadAllLinesAsync(_fileName)).Where(l => !string.IsNullOrWhiteSpace(l)).Distinct().ToList();
            }
            finally
            {
                _fileLock.Release();
            }

            if (!lines.Any()) return result;

            var queryBuilder = new StringBuilder();
            queryBuilder.AppendLine("[out:json][timeout:25];");
            queryBuilder.AppendLine("(");

            foreach (var id in lines)
            {
                queryBuilder.AppendLine($"  way({id});");
            }

            queryBuilder.AppendLine(");");
            queryBuilder.AppendLine("out geom;");

            var requestContent = new StringContent("data=" + Uri.EscapeDataString(queryBuilder.ToString()), Encoding.UTF8, "application/x-www-form-urlencoded");
            var response = await _httpClient.PostAsync("https://overpass-api.de/api/interpreter", requestContent);
            response.EnsureSuccessStatusCode();

            var jsonString = await response.Content.ReadAsStringAsync();

            var overpassData = JsonSerializer.Deserialize<OverpassResponse>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (overpassData?.Elements != null)
            {
                foreach (var element in overpassData.Elements)
                {
                    if (element.Geometry != null)
                    {
                        result.Add(new ClosedWayDTO
                        {
                            WayId = element.Id,
                            Coordinates = element.Geometry.Select(g => new ClosurePointDTO { Lat = g.Lat, Lng = g.Lon }).ToList()
                        });
                    }
                }
            }

            return result;
        }

        public async Task<bool> DeleteClosureAsync(long wayId)
        {
            if (!File.Exists(_fileName)) return false;

            bool wasRemoved = false;

            await _fileLock.WaitAsync();
            try
            {
                var lines = (await File.ReadAllLinesAsync(_fileName)).ToList();

                wasRemoved = lines.RemoveAll(l => l.Trim() == wayId.ToString()) > 0;

                if (wasRemoved)
                {
                    await File.WriteAllLinesAsync(_fileName, lines);
                }
            }
            finally
            {
                _fileLock.Release();
            }

            return wasRemoved;
        }

        public void Dispose()
        {
            _closureIdChannel.Writer.Complete();
            _cts.Cancel();
            _fileWriterTask.Wait(TimeSpan.FromSeconds(2));
            _cts.Dispose();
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