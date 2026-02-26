using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using KeyBankSqlConsole;

class Program
{
    static async Task Main()
    {
        // Update this to your SQL Server / LocalDB connection string.
        // Example (LocalDB): Server=(localdb)\MSSQLLocalDB;Database=KeyBankTestDb;Trusted_Connection=True;TrustServerCertificate=True;
        var connectionString = ""; //connection string

        var baseDir = AppContext.BaseDirectory;
        var scriptsDir = Path.Combine(baseDir, "Scripts");

        //var createTables = await File.ReadAllTextAsync(Path.Combine(scriptsDir, "01_CreateTables.sql"));
        ////var seedData     = await File.ReadAllTextAsync(Path.Combine(scriptsDir, "02_SeedData.sql"));
        //var queries      = await File.ReadAllTextAsync(Path.Combine(scriptsDir, "03_Queries.sql"));

        await using var conn = new SqlConnection(connectionString);
        //await conn.OpenAsync();

        //Console.WriteLine("1) Creating tables...");
        //await SqlRunner.ExecuteScriptAsync(conn, createTables);

        //Console.WriteLine("2) Seeding test data...");
        //await SqlRunner.ExecuteScriptAsync(conn, seedData);

        Console.WriteLine("3) Running queries...");
      
        //var q1Start = queries.IndexOf("DECLARE @StartDate", StringComparison.OrdinalIgnoreCase);
        //var q2Start = queries.IndexOf("SELECT DISTINCT AccountId", StringComparison.OrdinalIgnoreCase);

        //var q1 = q1Start >= 0 && q2Start > q1Start ? queries.Substring(q1Start, q2Start - q1Start) : queries;
        //var q2 = q2Start >= 0 ? queries.Substring(q2Start) : "";

        Console.WriteLine("---- Query 1: Top 3 recent transactions (last 30 days) ----");
        await SqlRunner.PrintQueryAsync(conn, q1);

        if (!string.IsNullOrWhiteSpace(q2))
        {
            Console.WriteLine("---- Query 2: Distinct accounts with 2025 transactions ----");
            await SqlRunner.PrintQueryAsync(conn, q2);
        }

        Console.WriteLine("Done.");
    }
}
