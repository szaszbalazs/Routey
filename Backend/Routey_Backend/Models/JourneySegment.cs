namespace Routey_Backend.Models
{
    public class JourneySegment
    {
        public string Type { get; set; } // "transit" or "walking"
        public string TripId { get; set; }
        public string RouteId { get; set; }
        public string BoardingStop { get; set; }
        public TimeSpan BoardingTime { get; set; }
        public string AlightingStop { get; set; }
        public TimeSpan AlightingTime { get; set; }
        public string? VehicleName { get; set; }

        public Shapes? TripShape { get; set; }

        public string BoardingStopName => GetStopName(BoardingStop);
        public string AlightingStopName => GetStopName(AlightingStop);

        private static string GetStopName(string stopId)
        {
            // This would need access to the stops lookup
            return stopId;
        }
    }
}
