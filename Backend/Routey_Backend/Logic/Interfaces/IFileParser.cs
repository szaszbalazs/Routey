namespace Routey_Backend.Logic.Interfaces
{
    public interface IFileParser
    {
        Task FileParseAsync(string filename);
    }
}
