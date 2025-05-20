using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;

namespace Routey_Backend.Logic
{
    public class DownloadParser : IDownloadParser
    {
        string url = "https://go.bkk.hu/api/static/v1/public-gtfs/budapest_gtfs.zip";
        string downloadsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");

        public void Decompress(string filename, string dirname)
        {
            string extractPath = Path.Combine(Directory.GetCurrentDirectory(), "Downloads", dirname);

            // Kitömörítés
            ZipFile.ExtractToDirectory(filename, extractPath, overwriteFiles: true);
            Console.WriteLine("Kitömörítve ide: " + extractPath);
        }

        public void DownloadParse(string a)
        {
            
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
                }
                else
                {
                    throw new Exception("Nem sikerült a fájl letöltése!");
                }
            }

        }
    }
}
