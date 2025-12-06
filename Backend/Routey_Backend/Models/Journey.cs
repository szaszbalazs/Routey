using static Routey_Backend.Logic.RouteyLogic;

namespace Routey_Backend.Models
{
    public class Journey
    {
        public string StopId { get; set; }
        public TimeSpan ArrivalTime { get; set; }
        public List<JourneySegment> Segments { get; set; } = new List<JourneySegment>();
        public int NumberOfTransfers { get; set; }
        public string ErrorMessage { get; set; }

        public TimeSpan TotalTravelTime => Segments.Count > 0
            ? Segments.Last().AlightingTime - Segments.First().BoardingTime
            : TimeSpan.Zero;

    }
}
