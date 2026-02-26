using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace KeyBankSqlConsole;

public static class SqlRunner
{
    public static async Task ExecuteScriptAsync(SqlConnection conn, string script, int timeoutSeconds = 600)
    {
        // Split script into batches using "GO" as a batch separator (case-insensitive, line-based)
        var batches = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

        foreach (string batch in batches)
        {
            if (string.IsNullOrWhiteSpace(batch)) continue;

            await using var cmd = new SqlCommand(batch, conn)
            {
                CommandType = CommandType.Text,
                CommandTimeout = timeoutSeconds
            };

            await cmd.ExecuteNonQueryAsync();
        }
    }

    public static async Task PrintQueryAsync(SqlConnection conn, string sql, int timeoutSeconds = 600)
    {
        await using var cmd = new SqlCommand(sql, conn)
        {
            CommandType = CommandType.Text,
            CommandTimeout = timeoutSeconds
        };

        await using var reader = await cmd.ExecuteReaderAsync();

        // Header
        for (int i = 0; i < reader.FieldCount; i++)
        {
            Console.Write(reader.GetName(i));
            if (i < reader.FieldCount - 1) Console.Write(" | ");
        }
        Console.WriteLine();
        Console.WriteLine(new string('-', 80));

        while (await reader.ReadAsync())
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                Console.Write(reader.IsDBNull(i) ? "NULL" : reader.GetValue(i));
                if (i < reader.FieldCount - 1) Console.Write(" | ");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }
}
