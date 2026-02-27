using CsvHelper.Configuration.Attributes;
using Google.Protobuf.WellKnownTypes;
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
        

        private Dictionary<string, List<List<StopTimes>>> _tripStopTimes;
        private Dictionary<string, List<string>> _stopToRoutes;
        private Dictionary<string, List<string>> _routeStops;
        private Dictionary<string, List<(string, TimeSpan)>> _footpathDict;
        private Dictionary<string, Stops> _stopsLookup;
        private bool _isPreprocessed = false;

        private readonly RouteyDB _context;
        public RouteyLogic(RouteyDB context)
        {
            _context = context;
        }

        public IEnumerable<T> Get<T>() where T : class
        {
            return _context.Set<T>().ToList();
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
        // Parse GTFS time format (like 25:30:00)
        private static TimeSpan ParseGTFSTime(TimeSpan hhmmss)
        {
            string temphhmmss = hhmmss.ToString(@"hh\:mm\:ss");
            if (string.IsNullOrWhiteSpace(temphhmmss))
                return TimeSpan.MaxValue;

            var parts = temphhmmss.Split(':');
            if (parts.Length < 2) return TimeSpan.MaxValue;

            if (!int.TryParse(parts[0], out int hours)) return TimeSpan.MaxValue;
            if (!int.TryParse(parts[1], out int minutes)) return TimeSpan.MaxValue;
            int seconds = 0;
            if (parts.Length >= 3) int.TryParse(parts[2], out seconds);

            return TimeSpan.FromHours(hours) + TimeSpan.FromMinutes(minutes) + TimeSpan.FromSeconds(seconds);
        }

    }
}