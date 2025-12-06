using Google.Protobuf.WellKnownTypes;
using Microsoft.EntityFrameworkCore;
using Routey_Backend.Logic.Interfaces;
using Routey_Backend.Models;
using Routey_Backend.Repository;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;

namespace Routey_Backend.Logic.Parsers
{
    public class DownloadParser : IDownloadParser
    {
        string url = "https://go.bkk.hu/api/static/v1/public-gtfs/budapest_gtfs.zip";
        string downloadsPath = Path.Combine( System.Environment.GetFolderPath(System.Environment.SpecialFolder.UserProfile),"Downloads");
        string extractPath = Path.Combine(Directory.GetCurrentDirectory(), "Downloads");
        RouteyDB _context;

        public DownloadParser(RouteyDB context)
        {
            _context = context;
        }

        public void Decompress(string filename, string dirname)
        {
            extractPath = extractPath += "/" + dirname;
            // Kitömörítés
            ZipFile.ExtractToDirectory(filename, extractPath, overwriteFiles: true);
            Console.WriteLine("Kitömörítve ide: " + extractPath);
        }

        public async Task DbSet()
        {
            //itt minden txt file-t beparse-olok a db-be.
            /*
            var routeParser = new RoutesParser(_context);
            var pathwaysParser = new PathwaysParser(_context);
            var shapesParser = new ShapesParser(_context);
            var stopsParser = new StopsParser(_context);
            var stopTimeParser = new StopTimeParser(_context); 
            var tripsParser = new TripsParser(_context);

            
            await routeParser.FileParseAsync(extractPath + "/routes.txt");
            await pathwaysParser.FileParseAsync(extractPath + "/pathways.txt");
            await shapesParser.FileParseAsync(extractPath + "/shapes.txt");
            await stopsParser.FileParseAsync(extractPath + "/stops.txt");
            await stopTimeParser.FileParseAsync(extractPath + "/stop_times.txt");
            await tripsParser.FileParseAsync(extractPath + "/trips.txt");
            */



            var routesParser = new GenericCsvParser<Routes>(_context);
            await routesParser.ParseAsync(extractPath + "/routes.txt", "Routes");

            var stopsParser = new GenericCsvParser<Stops>(_context);
            await stopsParser.ParseAsync(extractPath + "/stops.txt", "Stops");

            var shapesParser = new GenericCsvParser<Shapes>(_context);
            await shapesParser.ParseAsync(extractPath + "/shapes.txt", "Shapes");

            var tripsParser = new GenericCsvParser<Trips>(_context);
            await tripsParser.ParseAsync(extractPath + "/trips.txt", "Trips");

            var stopTimesParser = new GenericCsvParser<StopTimes>(_context);
            await stopTimesParser.ParseAsync(extractPath + "/stop_times.txt", "StopTimes");

            var pathwaysParser = new GenericCsvParser<Pathways>(_context);
            await pathwaysParser.ParseAsync(extractPath + "/pathways.txt", "Pathways");


        }


        public async Task Download() {

            

            string filePath = Path.Combine(downloadsPath, "letoltes.zip");

            using (HttpClient client = new HttpClient())
            {
                byte[] zipBytes = await client.GetByteArrayAsync(url);
                if (zipBytes != null && zipBytes.Length > 0)
                {
                    await File.WriteAllBytesAsync(filePath, zipBytes);
                    Console.WriteLine("ZIP fájl letöltve ide: " + filePath);

                    Decompress(filePath,"gtfs_kicsomagolva");
                }
                else
                {
                    throw new Exception("File download error");
                }
            }

        }

        public async Task ClearDatabase()
        {

            try
            {
                await _context.Database.ExecuteSqlRawAsync("DELETE FROM Pathways");
                await _context.Database.ExecuteSqlRawAsync("DELETE FROM StopTimes");
                await _context.Database.ExecuteSqlRawAsync("DELETE FROM Trips");
                await _context.Database.ExecuteSqlRawAsync("DELETE FROM Shapes");
                await _context.Database.ExecuteSqlRawAsync("DELETE FROM Stops");
                await _context.Database.ExecuteSqlRawAsync("DELETE FROM Routes");

            }
            catch (Exception ex)
            {
                await _context.Database.EnsureDeletedAsync();
                await _context.Database.EnsureCreatedAsync();
            }
        }
    }
}
