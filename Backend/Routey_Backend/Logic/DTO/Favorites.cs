namespace Routey_Backend.Logic.DTO
{
    public class AddFavLocationDto
    {
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }

    public class AddFavStopDto
    {
        public string Name { get; set; }
        public string StopId { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }

    public class AddFavRouteDto
    {
        public string Name { get; set; }
        public string RouteIds { get; set; }
        public string DisplayPath { get; set; }

        public double FromLat { get; set; }
        public double FromLon { get; set; }
        public string FromName { get; set; }

        public double ToLat { get; set; }
        public double ToLon { get; set; }
        public string ToName { get; set; }

    }
    public class UserPreferencesDTO
    {
        public int? MaxWalkDistance { get; set; }
        public double? WalkSpeed { get; set; }
        public int? MaxTransfers { get; set; }
        public bool? WheelChair { get; set; }
    }
}
