using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Routey_Backend.Logic.DTO;
using Routey_Backend.Logic.Interfaces;
using Routey_Backend.Models;
using Routey_Backend.Repository;
using System.Globalization;

namespace Routey_Backend.Logic
{
    public class RouteyLogic : ILogic
    {
        RouteyDB _context;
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

        public List<StopDTO> FindNearestStops(string[] coords, List<Stops> allStops)
        {
            double userLat = double.Parse(coords[0], CultureInfo.InvariantCulture);
            double userLon = double.Parse(coords[1], CultureInfo.InvariantCulture);

            var nearestStops = allStops
                .Select(stop => new {
                    Stop = stop,
                    Distance = Haversine(userLat, userLon, stop.StopLat, stop.StopLon)
                })
                .OrderBy(x => x.Distance)
                .Take(5)
                .Select(x => new StopDTO
                {
                    name = x.Stop.StopName,
                    latitude = x.Stop.StopLat,
                    longitude = x.Stop.StopLon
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
                        longitude = stop.StopLon
                    });
                }
            }

            return resultStops;
        }

        public RouteyLogic(RouteyDB context) {
            _context = context;
        }
    }
}
