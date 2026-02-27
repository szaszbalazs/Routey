using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;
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
            Console.WriteLine($"[{entityName}] Parsing started from: {filename}");

            if (!File.Exists(filename))
            {
                Console.WriteLine($"[{entityName}] ERROR: File not found!");
                throw new FileNotFoundException($"CSV file not found: {filename}");
            }

            
            await _context.Database.ExecuteSqlRawAsync("PRAGMA synchronous = OFF;");
            await _context.Database.ExecuteSqlRawAsync("PRAGMA journal_mode = MEMORY;");
            await _context.Database.ExecuteSqlRawAsync("PRAGMA temp_store = MEMORY;");
            await _context.Database.ExecuteSqlRawAsync("PRAGMA cache_size = 1000000;");
            

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                Delimiter = ",",
                HeaderValidated = null,
                MissingFieldFound = null,
                BadDataFound = null,
            };

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                using var reader = new StreamReader(filename);
                using var csv = new CsvReader(reader, config);

                var batch = new List<T>(BATCH_SIZE);
                int totalCount = 0;
                int batchNumber = 0;

                await foreach (var record in csv.GetRecordsAsync<T>())
                {
                    batch.Add(record);

                    if (batch.Count >= BATCH_SIZE)
                    {
                        batchNumber++;
                        Console.WriteLine($"[{entityName}] Saving batch #{batchNumber} ({batch.Count} records)...");

                        try
                        {
                            _context.Set<T>().AddRange(batch);
                            await _context.SaveChangesAsync();
                            totalCount += batch.Count;
                            Console.WriteLine($"[{entityName}] Batch #{batchNumber} saved successfully. Total: {totalCount}");
                        }
                        catch (DbUpdateException dbEx)
                        {
                            Console.WriteLine($"[{entityName}] DATABASE ERROR in batch #{batchNumber}:");
                            Console.WriteLine($"  Message: {dbEx.Message}");
                            Console.WriteLine($"  InnerException: {dbEx.InnerException?.Message}");

                            if (dbEx.InnerException != null)
                            {
                                Console.WriteLine($"  SQL Error: {dbEx.InnerException.Message}");
                            }
                            throw;
                        }

                        batch.Clear();
                    }
                }

                if (batch.Count > 0)
                {
                    batchNumber++;
                    Console.WriteLine($"[{entityName}] Saving final batch #{batchNumber} ({batch.Count} records)...");

                    try
                    {
                        _context.Set<T>().AddRange(batch);
                        await _context.SaveChangesAsync();
                        totalCount += batch.Count;
                        Console.WriteLine($"[{entityName}] Final batch saved successfully.");
                    }
                    catch (DbUpdateException dbEx)
                    {
                        Console.WriteLine($"[{entityName}] DATABASE ERROR in final batch:");
                        Console.WriteLine($"  Message: {dbEx.Message}");
                        Console.WriteLine($"  InnerException: {dbEx.InnerException?.Message}");
                        throw;
                    }
                }

                await transaction.CommitAsync();

                Console.WriteLine($"[{entityName}] ✓ Parsing COMPLETED successfully. Total records: {totalCount}");
                Console.WriteLine($"[{entityName}] Verifying in DB...");

                var dbCount = await _context.Set<T>().CountAsync();
                Console.WriteLine($"[{entityName}] Records in database: {dbCount}");

                return totalCount;
            }
            catch (CsvHelperException csvEx)
            {
                Console.WriteLine($"[{entityName}] CSV PARSING ERROR:");
                Console.WriteLine($"  Message: {csvEx.Message}");
                Console.WriteLine($"  Context: {csvEx.Context}");
                await transaction.RollbackAsync();
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{entityName}] UNEXPECTED ERROR:");
                Console.WriteLine($"  Type: {ex.GetType().Name}");
                Console.WriteLine($"  Message: {ex.Message}");
                Console.WriteLine($"  StackTrace: {ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine($"  InnerException: {ex.InnerException.Message}");
                }

                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}