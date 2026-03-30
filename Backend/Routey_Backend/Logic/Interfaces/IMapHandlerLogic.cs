using Routey_Backend.Logic.DTO;

namespace Routey_Backend.Logic.Interfaces
{
    public interface IMapHandlerLogic
    {
        Task<bool> DeleteClosureAsync(long wayId);
        void Dispose();
        Task<List<ClosedWayDTO>> GetClosuresAsync();
        Task<List<long>> ValidateClosureAsync(List<ClosurePointDTO> points);
    }
}