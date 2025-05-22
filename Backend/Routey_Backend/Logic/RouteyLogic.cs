using Routey_Backend.Logic.Interfaces;
using Routey_Backend.Models;
using Routey_Backend.Repository;

namespace Routey_Backend.Logic
{
    public class RouteyLogic : ILogic
    {
        RouteyDB _context;
        public List<T> Get<T>() where T : class
        {
            return _context.Set<T>().ToList();
            
        }

        public List<Routes> Get(string query)
        {
            return _context.Routes.Where(x => x.AgencyId == query).ToList();
        }

        public RouteyLogic(RouteyDB context) {
            _context = context;
        }
    }
}
