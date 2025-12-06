using Routey_Backend.Logic.DTO;
using Routey_Backend.Models;

namespace Routey_Backend.Logic.Interfaces
{


    public interface ILogic
    {
        //List<GraphStop> AStar(GraphStop start, GraphStop goal, List<GraphEdge> edges);
        // List<GraphEdge> BuildGraph(List<StopTimes> stopTimes, Stops stopLookup);
        List<StopDTO> FindNearestStops(string[] coords);
        List<StopDTO> FindStopsByVehicle(string vehicleName);
        IEnumerable<T> Get<T>() where T : class;
        double Haversine(double lat1, double lon1, double lat2, double lon2);
        public Journey FindOptimalRoute(string startStopId, string endStopId, TimeSpan departureTime, int maxTransfers = 4, int changeTimeSeconds = 0);
        public List<Trips> GetTripsByTimeAtStop(Stops stop, TimeSpan beginDate, TimeSpan endDate);
        public List<Shapes> GetShapesByTripID(string tripID);
        public Stops GetStop(string stopID);
    }
}
