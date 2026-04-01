namespace Routey_Backend.Logic.DTO
{
    public class PlanRequestDTO
    {
        public double FromLat { get; set; }
        public double FromLon { get; set; }
        public double ToLat { get; set; }
        public double ToLon { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public bool ArriveBy { get; set; }

        public double WalkSpeed { get; set; } = 1.33;
        public double MaxWalkDistance { get; set; } = 1500;
        public int MaxTransfers { get; set; } = 3;
        public bool Wheelchair { get; set; } = false;
    }
}
