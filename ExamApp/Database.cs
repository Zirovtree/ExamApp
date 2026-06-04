using Npgsql;
using System.Collections.Generic;

namespace ExamApp;

public static class Database
{
    private const string ConnectionString =
        "Host=localhost;Port=5432;Database=primedb;Username=postgres;Password=6452";

    public static void CreateTable()
    {
        using var connection = new NpgsqlConnection(ConnectionString);
        connection.Open();

        string sql = @"
            CREATE TABLE IF NOT EXISTS RequestHistory
            (
                Id SERIAL PRIMARY KEY,
                Count INTEGER NOT NULL,
                SequenceText TEXT NOT NULL,
                CreatedAt TIMESTAMP NOT NULL DEFAULT NOW()
            );";

        using var command = new NpgsqlCommand(sql, connection);
        command.ExecuteNonQuery();
    }

    public static void SaveRequest(int count, string sequenceText)
    {
        using var connection = new NpgsqlConnection(ConnectionString);
        connection.Open();

        string sql = @"
            INSERT INTO RequestHistory (Count, SequenceText)
            VALUES (@count, @sequenceText);";

        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@count", count);
        command.Parameters.AddWithValue("@sequenceText", sequenceText);
        command.ExecuteNonQuery();
    }

    public static List<RequestHistoryItem> LoadHistory()
    {
        var result = new List<RequestHistoryItem>();

        using var connection = new NpgsqlConnection(ConnectionString);
        connection.Open();

        string sql = @"
            SELECT Id, Count, SequenceText, CreatedAt
            FROM RequestHistory
            ORDER BY Id DESC;";

        using var command = new NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            result.Add(new RequestHistoryItem
            {
                Id = reader.GetInt32(0),
                Count = reader.GetInt32(1),
                SequenceText = reader.GetString(2),
                CreatedAt = reader.GetDateTime(3)
            });
        }

        return result;
    }

    public static string LoadLastSequence()
    {
        using var connection = new NpgsqlConnection(ConnectionString);
        connection.Open();

        string sql = @"
            SELECT SequenceText
            FROM RequestHistory
            ORDER BY Id DESC
            LIMIT 1;";

        using var command = new NpgsqlCommand(sql, connection);
        object? result = command.ExecuteScalar();

        return result?.ToString() ?? "";
    }
}
