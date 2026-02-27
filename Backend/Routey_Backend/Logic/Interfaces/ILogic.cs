using Routey_Backend.Logic.DTO;
using Routey_Backend.Models;

namespace Routey_Backend.Logic.Interfaces
{


    public interface ILogic
    {
        List<StopDTO> FindNearestStops(string[] coords);
        List<StopDTO> FindStopsByVehicle(string vehicleName);
        IEnumerable<T> Get<T>() where T : class;
        double Haversine(double lat1, double lon1, double lat2, double lon2);
        public List<Trips> GetTripsByTimeAtStop(Stops stop, TimeSpan beginDate, TimeSpan endDate);
        public List<Shapes> GetShapesByTripID(string tripID);
        public Stops GetStop(string stopID);

    }
}
