namespace Routey_Backend.Repository
{
    public class DailyUpdater
    {
        const string lastUpdateFile = "last_gtfs_update.txt";

        public static async Task<bool> NeedsUpdateAsync()
        {
            

            if (!File.Exists(lastUpdateFile))
                return true;

            var lastUpdate = DateTime.Parse(await File.ReadAllTextAsync(lastUpdateFile));

            return (DateTime.Now - lastUpdate).TotalDays > 1;
        }

        public static void SaveLastUpdateDateAsync()
        {
            File.WriteAllTextAsync(lastUpdateFile, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        }
    }
}
