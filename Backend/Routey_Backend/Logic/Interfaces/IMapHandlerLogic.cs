using Routey_Backend.Logic.DTO;

namespace Routey_Backend.Logic.Interfaces
{
    public interface IMapHandlerLogic
    {
        Task<List<long>> ValidateClosureAsync(List<ClosurePointDTO> points);
    }
}