using Google.Protobuf.WellKnownTypes;
using Microsoft.EntityFrameworkCore;
using Routey_Backend.Logic.Interfaces;
using Routey_Backend.Repository;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;

namespace Routey_Backend.Logic
{
    public class DownloadParser : IDownloadParser
    {
        string url = "https://go.bkk.hu/api/static/v1/public-gtfs/budapest_gtfs.zip";
        string downloadsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
        string extractPath = Path.Combine(Directory.GetCurrentDirectory(), "Downloads");
        RouteyDB _context;

        public DownloadParser(RouteyDB context)
        {
            this._context = context;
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
            
            var routeParser = new RoutesParser(_context);
            await routeParser.FileParseAsync(extractPath + "/routes.txt");
            
            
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

                    // Kitömörítés opcionálisan automatikusan is hívható
                    Decompress(filePath,"gtfs_kicsomagolva");
                    //Console.WriteLine("szeretlek bogyó <3")
                }
                else
                {
                    throw new Exception("Nem sikerült a fájl letöltése!");
                }
            }

        }
 
    }
}
