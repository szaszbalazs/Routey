using Routey_Backend.Models;

namespace Routey_Backend.Logic.Interfaces
{
    public interface ILogic
    {
        List<Routes> Get();

        List<Routes> Get(string query);
    }
}
