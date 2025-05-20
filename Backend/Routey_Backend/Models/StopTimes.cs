namespace Routey_Backend.Models
{
    public class StopTimes
    {
        string trip_id;
        string stop_id;
        string arrival_time;
        string departure_time;
        bool stop_sequence;
        bool stop_headsign;
        bool pickup_type;
        bool drop_off_type;
        float shape_dist_traveled;

    }
}
