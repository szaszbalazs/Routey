using Microsoft.IdentityModel.Tokens;
using Routey_Backend.Logic.Interfaces;
using Routey_Backend.Models;
using Routey_Backend.Repository;

namespace Routey_Backend.Logic
{
    public class RoutesParser : IFileParser
    {
        private readonly RouteyDB _context;
        public async Task FileParseAsync(string filename)
        {
            var lines = await File.ReadAllLinesAsync(filename);
            var routes = new List<Routes>();

            foreach (var line in lines)
            {
                var parts = line.Split(';'); // vagy egyedi logika
                if (parts.Length >= 2)
                {
                    //agency_id,
                    //route_id,
                    //route_short_name,
                    //route_long_name,
                    //route_type,
                    //route_desc,
                    //route_color,
                    //route_text_color,
                    //route_sort_order

                    routes.Add(new Routes
                    {
                        AgencyId = parts[0],
                        RouteId = int.Parse(parts[1]),
                        RouteShortName = parts[2],
                        RouteLongName = parts[3],
                        RouteType = parts[4],
                        RouteDesc = parts[5],
                        RouteColor = parts[6],
                        RouteTextColor = parts[7],
                        RouteSortOrder = parts[8]

                    });
                }
            }

            _context.Routes.AddRange(routes);
            await _context.SaveChangesAsync();
        }
        public RoutesParser(RouteyDB context)
        {
            this._context = context;
        }

    }
}
