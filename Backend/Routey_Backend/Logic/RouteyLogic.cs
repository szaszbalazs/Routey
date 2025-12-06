using CsvHelper.Configuration.Attributes;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.IdentityModel.Tokens;
using Routey_Backend.Logic.DTO;
using Routey_Backend.Logic.Interfaces;
using Routey_Backend.Models;
using Routey_Backend.Repository;
using System.Globalization;

namespace Routey_Backend.Logic
{
    public class RouteyLogic : ILogic
    {
        private readonly RouteyDB _context;

        // Cached preprocessing structures
        private Dictionary<string, List<List<StopTimes>>> _tripStopTimes;
        private Dictionary<string, List<string>> _stopToRoutes;
        private Dictionary<string, List<string>> _routeStops;
        private Dictionary<string, List<(string, TimeSpan)>> _footpathDict;
        private Dictionary<string, Stops> _stopsLookup;
        private bool _isPreprocessed = false;

        public RouteyLogic(RouteyDB context)
        {
            _context = context;
            PreprocessData();
        }

        public IEnumerable<T> Get<T>() where T : class
        {
            return _context.Set<T>().ToList();
        }

        // Preprocess data once at startup
        private void PreprocessData()
        {
            if (_isPreprocessed) return;

            _stopsLookup = _context.Stops.ToDictionary(s => s.StopId, s => s, StringComparer.OrdinalIgnoreCase);
            _tripStopTimes = BuildTripStopTimes();
            _stopToRoutes = BuildStopToRoutes(_tripStopTimes);
            _routeStops = BuildRouteStops(_tripStopTimes);
            _footpathDict = BuildFootpathDict();

            _isPreprocessed = true;
        }

        public double Haversine(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371e3;
            double ro1 = lat1 * Math.PI / 180;
            double ro2 = lat2 * Math.PI / 180;
            double d1 = (lat2 - lat1) * Math.PI / 180;
            double l1 = (lon2 - lon1) * Math.PI / 180;

            double a = Math.Sin(d1 / 2) * Math.Sin(d1 / 2) +
                       Math.Cos(ro1) * Math.Cos(ro2) *
                       Math.Sin(l1 / 2) * Math.Sin(l1 / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return R * c;
        }

        public List<StopDTO> FindNearestStops(string[] coords)
        {
            double userLat = double.Parse(coords[0], CultureInfo.InvariantCulture);
            double userLon = double.Parse(coords[1], CultureInfo.InvariantCulture);

            var nearestStops = _context.Stops
                .AsEnumerable()
                .Select(stop => new
                {
                    Stop = stop,
                    Distance = Haversine(userLat, userLon, stop.StopLat, stop.StopLon)
                })
                .OrderBy(x => x.Distance)
                .Take(5)
                .Select(x => new StopDTO
                {
                    name = x.Stop.StopName,
                    latitude = x.Stop.StopLat,
                    longitude = x.Stop.StopLon,
                    stopId = x.Stop.StopId
                })
                .ToList();

            return nearestStops;
        }


        public List<StopDTO> FindStopsByVehicle(string vehicleName)
        {
            var resultStops = new List<StopDTO>();

            var routeId = _context.Routes
                .FirstOrDefault(r => r.RouteShortName == vehicleName)?.RouteId;

            if (routeId == null)
                return resultStops;

            var tripsForRoute = _context.Trips
                .Where(t => t.RouteId == routeId)
                .ToList();

            if (!tripsForRoute.Any())
                return resultStops;

            var selectedTripId = tripsForRoute.First().TripId;

            var stopTimes = _context.StopTimes
                .Where(st => st.TripId == selectedTripId)
                .OrderBy(st => st.StopSequence)
                .ToList();

            var stopIds = stopTimes.Select(st => st.StopId).ToList();

            var stops = _context.Stops
                .Where(s => stopIds.Contains(s.StopId))
                .ToList();

            foreach (var stopTime in stopTimes)
            {
                var stop = stops.FirstOrDefault(s => s.StopId == stopTime.StopId);
                if (stop != null)
                {
                    resultStops.Add(new StopDTO
                    {
                        name = stop.StopName,
                        latitude = stop.StopLat,
                        longitude = stop.StopLon,
                        stopId = stop.StopId
                    });
                }
            }

            return resultStops;
        }

        //kellene egy, ami timespanen belül megadja egy megálló tripjeit
        //Másik a tripId-hez serve-el shape-et

        public List<Shapes> GetShapesByTripID(string tripID)
        {
            var trip = _context.Trips.FirstOrDefault(t => t.TripId == tripID);

            if (trip == null)
            {
                throw new Exception($"Trip not found with ID: {tripID}");
            }

            if (string.IsNullOrEmpty(trip.ShapeId))
            {
                throw new Exception($"Trip {tripID} has no associated shape");
            }

            var shapeList = _context.Shapes
                .Where(s => s.ShapeId == trip.ShapeId)
                .OrderBy(s => s.ShapePtSequence)
                .ToList();

            if (!shapeList.Any())
            {
                throw new Exception($"Shapes not found for ShapeId: {trip.ShapeId}");
            }

            return shapeList;
        }

        public List<Trips> GetTripsByTimeAtStop(Stops stop, TimeSpan beginDate, TimeSpan endDate)
        {
            var tripsList = _context.StopTimes
                .Where(st => st.StopId == stop.StopId)
                .AsEnumerable()
                .Where(st => {
                    var tripDate = ParseGTFSTime(st.ArrivalTime);
                    return beginDate <= tripDate && tripDate <= endDate;
                })
                .Select(st => st.TripId)
                .Distinct()
                .Join(_context.Trips,
                      tripId => tripId,
                      trip => trip.TripId,
                      (tripId, trip) => trip)
                .ToList();

            if (!tripsList.Any())
            {
                throw new Exception("Trips not found at this stop in the given time range!");
            }

            return tripsList;
        }

        public Stops GetStop(string stopID) 
        {
            if (stopID != null) 
            {
                return _context.Stops.FirstOrDefault(x => x.StopId == stopID);
            }
            else 
            {
                throw new Exception("StopID not found!");
            }
        }

        public Journey FindOptimalRoute(string startStopId, string endStopId, TimeSpan departureTime, int maxTransfers = 4, int changeTimeSeconds = 0)
        {
            // Validate inputs
            if (!_stopsLookup.ContainsKey(startStopId) || !_stopsLookup.ContainsKey(endStopId))
            {
                return new Journey
                {
                    StopId = endStopId,
                    ArrivalTime = TimeSpan.MaxValue,
                    Segments = new List<JourneySegment>(),
                    ErrorMessage = "Start or end stop not found"
                };
            }

            var changeTime = TimeSpan.FromSeconds(changeTimeSeconds);

            // 1) Initialize labels (arrival times per round)
            var label = new Dictionary<string, TimeSpan>[maxTransfers + 1];
            var starLabel = new Dictionary<string, TimeSpan>(StringComparer.OrdinalIgnoreCase);
            var piLabel = new Dictionary<string, JourneySegment>[maxTransfers + 1];

            for (int k = 0; k <= maxTransfers; k++)
            {
                label[k] = new Dictionary<string, TimeSpan>(StringComparer.OrdinalIgnoreCase);
                piLabel[k] = new Dictionary<string, JourneySegment>(StringComparer.OrdinalIgnoreCase);

                foreach (var stop in _stopsLookup.Keys)
                {
                    label[k][stop] = TimeSpan.MaxValue;
                }
            }

            foreach (var stop in _stopsLookup.Keys)
            {
                starLabel[stop] = TimeSpan.MaxValue;
            }

            // Set source stop
            label[0][startStopId] = departureTime;
            starLabel[startStopId] = departureTime;

            // 2) Marked stops tracking
            var markedStops = new Queue<string>();
            var markedStopSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            markedStops.Enqueue(startStopId);
            markedStopSet.Add(startStopId);

            // Handle walking from source
            if (_footpathDict.TryGetValue(startStopId, out var sourceFootpaths))
            {
                foreach (var (toStop, walkTime) in sourceFootpaths)
                {
                    var arrivalTime = departureTime + walkTime;
                    if (arrivalTime < label[0][toStop])
                    {
                        label[0][toStop] = arrivalTime;
                        starLabel[toStop] = arrivalTime;
                        piLabel[0][toStop] = new JourneySegment
                        {
                            Type = "walking",
                            BoardingStop = startStopId,
                            AlightingStop = toStop,
                            BoardingTime = departureTime,
                            AlightingTime = arrivalTime
                        };

                        if (!markedStopSet.Contains(toStop))
                        {
                            markedStops.Enqueue(toStop);
                            markedStopSet.Add(toStop);
                        }
                    }
                }
            }

            // 3) Main RAPTOR rounds
            for (int k = 1; k <= maxTransfers; k++)
            {
                // Copy forward previous round's results
                foreach (var stop in _stopsLookup.Keys)
                {
                    label[k][stop] = label[k - 1][stop];
                }

                // Q stores the earliest stop index per route that can be boarded
                var Q = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                // Part 1: Accumulate routes
                while (markedStops.Count > 0)
                {
                    var p = markedStops.Dequeue();
                    markedStopSet.Remove(p);

                    if (_stopToRoutes.TryGetValue(p, out var routes))
                    {
                        foreach (var route in routes)
                        {
                            if (_routeStops.TryGetValue(route, out var stops))
                            {
                                int stopIdx = stops.IndexOf(p);
                                if (stopIdx >= 0)
                                {
                                    if (Q.TryGetValue(route, out var existingIdx))
                                    {
                                        Q[route] = Math.Min(stopIdx, existingIdx);
                                    }
                                    else
                                    {
                                        Q[route] = stopIdx;
                                    }
                                }
                            }
                        }
                    }
                }

                // Part 2: Traverse each route
                foreach (var (route, startIdx) in Q)
                {
                    if (!_routeStops.TryGetValue(route, out var stopsInRoute)) continue;
                    if (!_tripStopTimes.TryGetValue(route, out var trips)) continue;

                    string currentTrip = null;
                    List<StopTimes> currentTripStops = null;
                    string boardingPoint = null;
                    TimeSpan boardingTime = TimeSpan.MaxValue;

                    for (int stopIdx = startIdx; stopIdx < stopsInRoute.Count; stopIdx++)
                    {
                        var currentStop = stopsInRoute[stopIdx];

                        // Can we improve arrival with current trip?
                        if (currentTripStops != null && stopIdx < currentTripStops.Count)
                        {
                            var arrivalAtStop = ParseGTFSTime(currentTripStops[stopIdx].ArrivalTime);

                            var minStarLabel = starLabel[currentStop] < starLabel[endStopId]
                                ? starLabel[currentStop]
                                : starLabel[endStopId];

                            if (arrivalAtStop < label[k][currentStop] && arrivalAtStop < minStarLabel)
                            {
                                label[k][currentStop] = arrivalAtStop;
                                starLabel[currentStop] = arrivalAtStop;

                                piLabel[k][currentStop] = new JourneySegment
                                {
                                    Type = "transit",
                                    TripId = currentTrip,
                                    BoardingStop = boardingPoint,
                                    AlightingStop = currentStop,
                                    BoardingTime = boardingTime,
                                    AlightingTime = arrivalAtStop,
                                    RouteId = route,
                                    VehicleName = _context.Routes.FirstOrDefault(x => x.RouteId == route).RouteShortName,
                                    TripShape = _context.Shapes.FirstOrDefault(x => x.ShapeId == currentTrip)

                                };

                                if (!markedStopSet.Contains(currentStop))
                                {
                                    markedStops.Enqueue(currentStop);
                                    markedStopSet.Add(currentStop);
                                }
                            }
                        }

                        // Check if we need to board a new/earlier trip at this stop
                        var canBoardFrom = label[k - 1][currentStop] + changeTime;

                        if (currentTripStops == null ||
                            (stopIdx < currentTripStops.Count &&
                             canBoardFrom < ParseGTFSTime(currentTripStops[stopIdx].DepartureTime)))
                        {
                            // Find earliest trip we can catch
                            var earliestTrip = GetEarliestTrip(trips, stopIdx, canBoardFrom);

                            if (earliestTrip != null)
                            {
                                currentTrip = earliestTrip.Item1;
                                currentTripStops = earliestTrip.Item2;
                                boardingPoint = currentStop;
                                boardingTime = ParseGTFSTime(currentTripStops[stopIdx].DepartureTime);
                            }
                            else
                            {
                                currentTrip = null;
                                currentTripStops = null;
                            }
                        }
                    }
                }

                // Part 3: Footpath relaxation (transfers)
                var markedCopy = markedStops.ToList();
                foreach (var p in markedCopy)
                {
                    if (_footpathDict.TryGetValue(p, out var footpaths))
                    {
                        foreach (var (toDest, walkTime) in footpaths)
                        {
                            var newArrival = label[k][p] + walkTime;

                            var minStarLabel = starLabel[toDest] < starLabel[endStopId]
                                ? starLabel[toDest]
                                : starLabel[endStopId];

                            if (newArrival < label[k][toDest] && newArrival < minStarLabel)
                            {
                                label[k][toDest] = newArrival;
                                starLabel[toDest] = newArrival;

                                piLabel[k][toDest] = new JourneySegment
                                {
                                    Type = "walking",
                                    BoardingStop = p,
                                    AlightingStop = toDest,
                                    BoardingTime = label[k][p],
                                    AlightingTime = newArrival,
                                    
                                };

                                if (!markedStopSet.Contains(toDest))
                                {
                                    markedStops.Enqueue(toDest);
                                    markedStopSet.Add(toDest);
                                }
                            }
                        }
                    }
                }

                // Termination condition
                if (markedStops.Count == 0)
                    break;
            }

            // 4) Post-processing: find best round and reconstruct journey
            return ReconstructJourney(endStopId, label, piLabel, maxTransfers);
        }

        // Helper method to find earliest catchable trip
        private Tuple<string, List<StopTimes>> GetEarliestTrip(List<List<StopTimes>> trips, int stopIdx, TimeSpan earliestBoard)
        {
            // Sort trips by departure time at this stop index
            var sortedTrips = trips
                .Where(trip => stopIdx < trip.Count)
                .OrderBy(trip => ParseGTFSTime(trip[stopIdx].DepartureTime))
                .ToList();

            foreach (var trip in sortedTrips)
            {
                var depTime = ParseGTFSTime(trip[stopIdx].DepartureTime);
                if (depTime >= earliestBoard)
                {
                    return Tuple.Create(trip[0].TripId, trip);
                }
            }
            return null;
        }

        // Reconstruct the journey from labels
        private Journey ReconstructJourney(string destination, Dictionary<string, TimeSpan>[] label,
                                           Dictionary<string, JourneySegment>[] piLabel, int maxRounds)
        {
            int bestRound = -1;
            TimeSpan bestTime = TimeSpan.MaxValue;

            for (int k = 0; k <= maxRounds; k++)
            {
                if (label[k].TryGetValue(destination, out var time) && time < bestTime)
                {
                    bestTime = time;
                    bestRound = k;
                }
            }

            if (bestRound == -1 || bestTime == TimeSpan.MaxValue)
            {
                return new Journey
                {
                    StopId = destination,
                    ArrivalTime = TimeSpan.MaxValue,
                    Segments = new List<JourneySegment>(),
                    ErrorMessage = "No route found"
                };
            }

            var segments = new List<JourneySegment>();
            var currentStop = destination;

            for (int k = bestRound; k >= 0; k--)
            {
                if (piLabel[k].TryGetValue(currentStop, out var segment))
                {
                    segments.Add(segment);
                    currentStop = segment.BoardingStop;
                }
            }

            segments.Reverse();

            return new Journey
            {
                StopId = destination,
                ArrivalTime = bestTime,
                Segments = segments,
                NumberOfTransfers = bestRound
            };
        }

        // Build preprocessing structures
        private Dictionary<string, List<List<StopTimes>>> BuildTripStopTimes()
        {
            var result = new Dictionary<string, List<List<StopTimes>>>(StringComparer.OrdinalIgnoreCase);

            // First get the route for each trip
            var tripToRoute = _context.Trips.ToDictionary(
                t => t.TripId,
                t => t.RouteId,
                StringComparer.OrdinalIgnoreCase
            );

            var tripGroups = _context.StopTimes
                .GroupBy(st => st.TripId)
                .Select(g => g.OrderBy(st => st.StopSequence).ToList())
                .ToList();

            foreach (var trip in tripGroups)
            {
                var tripId = trip[0].TripId;
                if (tripToRoute.TryGetValue(tripId, out var routeId))
                {
                    if (!result.ContainsKey(routeId))
                        result[routeId] = new List<List<StopTimes>>();

                    result[routeId].Add(trip);
                }
            }

            return result;
        }

        private Dictionary<string, List<string>> BuildStopToRoutes(Dictionary<string, List<List<StopTimes>>> tripStopTimes)
        {
            var result = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

            foreach (var (routeId, trips) in tripStopTimes)
            {
                foreach (var trip in trips)
                {
                    foreach (var st in trip)
                    {
                        if (!result.ContainsKey(st.StopId))
                            result[st.StopId] = new List<string>();

                        if (!result[st.StopId].Contains(routeId))
                            result[st.StopId].Add(routeId);
                    }
                }
            }

            return result;
        }

        private Dictionary<string, List<string>> BuildRouteStops(Dictionary<string, List<List<StopTimes>>> tripStopTimes)
        {
            var result = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

            foreach (var (routeId, trips) in tripStopTimes)
            {
                if (trips.Count > 0)
                {
                    result[routeId] = trips[0].Select(st => st.StopId).ToList();
                }
            }

            return result;
        }
        
        private Dictionary<string, List<(string, TimeSpan)>> BuildFootpathDict()
        {
            var result = new Dictionary<string, List<(string, TimeSpan)>>(StringComparer.OrdinalIgnoreCase);
            const double MAX_WALK_DISTANCE = 20; // meters
            const double WALKING_SPEED = 1.4; // m/s (approximately 5 km/h)

            //var allStops = _context.Stops.ToList();

            foreach (var stop in _context.Stops)
            {
                var nearbyStops = new List<(string, TimeSpan)>();

                foreach (var otherStop in _context.Stops)
                {
                    if (stop.StopId == otherStop.StopId) continue;

                    var distance = Haversine(stop.StopLat, stop.StopLon, otherStop.StopLat, otherStop.StopLon);
                    if (distance <= MAX_WALK_DISTANCE)
                    {
                        var walkTime = TimeSpan.FromSeconds(distance / WALKING_SPEED);
                        nearbyStops.Add((otherStop.StopId, walkTime));
                    }
                }

                if (nearbyStops.Count > 0)
                    result[stop.StopId] = nearbyStops;
            }

            return result;
        }

        // Parse GTFS time format (like 25:30:00)
        private static TimeSpan ParseGTFSTime(string hhmmss)
        {
            if (string.IsNullOrWhiteSpace(hhmmss))
                return TimeSpan.MaxValue;

            var parts = hhmmss.Split(':');
            if (parts.Length < 2) return TimeSpan.MaxValue;

            if (!int.TryParse(parts[0], out int hours)) return TimeSpan.MaxValue;
            if (!int.TryParse(parts[1], out int minutes)) return TimeSpan.MaxValue;
            int seconds = 0;
            if (parts.Length >= 3) int.TryParse(parts[2], out seconds);

            return TimeSpan.FromHours(hours) + TimeSpan.FromMinutes(minutes) + TimeSpan.FromSeconds(seconds);
        }

    }
}