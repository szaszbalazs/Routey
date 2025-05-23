using Routey_Backend.Logic.Interfaces;
using Routey_Backend.Models;
using Routey_Backend.Repository;

namespace Routey_Backend.Logic
{
    public class RouteyLogic : ILogic
    {
        RouteyDB _context;
        public IEnumerable<T> Get<T>() where T : class
        {
            return _context.Set<T>().ToList();
        }

        public RouteyLogic(RouteyDB context) {
            _context = context;
        }
    }
}
