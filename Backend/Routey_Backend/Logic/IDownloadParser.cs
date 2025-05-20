namespace Routey_Backend.Logic
{
    public interface IDownloadParser
    {
        void DownloadParse(string link);
        Task Download();

        void Decompress(string filenamem, string directory);
    }
}
