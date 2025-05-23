using Routey_Backend.Logic.DTO;
using Routey_Backend.Models;

namespace Routey_Backend.Logic.Interfaces
{
   
    public interface ILogic
    {
        IEnumerable<T> Get<T>() where T : class;
        public double Haversine(double lat1, double lon1, double lat2, double lon2);
        public List<StopDTO> FindNearestStops(string[] coords, List<Stops> allStops);
        public List<StopDTO> FindStopsByVehicle(string VehicleName);
    }

}
