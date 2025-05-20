namespace Routey_Backend.Logic.Interfaces
{
    public interface IDownloadParser
    {
        Task DbSet();
        Task Download();

        void Decompress(string filenamem, string directory);
    }
}
