using CsvHelper;
using CsvHelper.Configuration;
using Routey_Backend.Logic.Interfaces;
using Routey_Backend.Models;
using Routey_Backend.Repository;
using System.Globalization;

namespace Routey_Backend.Logic.Parsers
{
    public class StopsParser : IFileParser
    {
        private readonly RouteyDB _context;
        public async Task FileParseAsync(string filename)
        {

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                Delimiter = ",",
                HeaderValidated = null,
                MissingFieldFound = null,


            };

            using var reader = new StreamReader(filename);
            using var csv = new CsvReader(reader, config);

            try
            {
                var records = csv.GetRecords<Stops>().ToList();
                _context.Stops.AddRange(records);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hiba történt a fájl feldolgozása során: {ex.Message}");
                throw;
            }
        }
        public StopsParser(RouteyDB context)
        {
            _context = context;
        }
    }
}
