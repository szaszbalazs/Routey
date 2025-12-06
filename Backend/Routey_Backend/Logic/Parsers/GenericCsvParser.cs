using CsvHelper;
using CsvHelper.Configuration;
using Routey_Backend.Models;
using Routey_Backend.Repository;
using System.Globalization;

namespace Routey_Backend.Logic.Parsers
{
    public class GenericCsvParser<T> where T : class
    {
        private readonly RouteyDB _context;
        private const int BATCH_SIZE = 1000;

        public GenericCsvParser(RouteyDB context)
        {
            _context = context;
        }

        public async Task<int> ParseAsync(string filename, string entityName)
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

            var batch = new List<T>(BATCH_SIZE);
            int totalCount = 0;

            await foreach (var record in csv.GetRecordsAsync<T>())
            {
                batch.Add(record);

                if (batch.Count >= BATCH_SIZE)
                {
                    _context.Set<T>().AddRange(batch);
                    await _context.SaveChangesAsync();
                    totalCount += batch.Count;
                    batch.Clear();
                }
            }

            if (batch.Count > 0)
            {
                _context.Set<T>().AddRange(batch);
                await _context.SaveChangesAsync();
                totalCount += batch.Count;
            }

            return totalCount;
        }
    }
}


