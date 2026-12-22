using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Data.Sqlite;

namespace LMMarketPulse.MarketData;

public sealed class MarketDataRepository
{
    private readonly string _databasePath;

    public MarketDataRepository()
    {
        var directory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "LMMarketPulse");
        Directory.CreateDirectory(directory);
        _databasePath = Path.Combine(directory, "market-data.sqlite3");
        EnsureDatabase();
    }

    public IReadOnlyList<MarketBar> GetBars(string provider, string symbol)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT timestamp, open, high, low, close, volume
            FROM market_bars
            WHERE provider = $provider AND symbol = $symbol
            ORDER BY timestamp;
            """;
        command.Parameters.AddWithValue("$provider", provider);
        command.Parameters.AddWithValue("$symbol", symbol);
        return ReadBars(command);
    }

    public IReadOnlyList<MarketBar> GetBars(
        string provider,
        string symbol,
        DateTimeOffset start,
        DateTimeOffset end)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT timestamp, open, high, low, close, volume
            FROM market_bars
            WHERE provider = $provider AND symbol = $symbol
              AND timestamp >= $start AND timestamp <= $end
            ORDER BY timestamp;
            """;
        command.Parameters.AddWithValue("$provider", provider);
        command.Parameters.AddWithValue("$symbol", symbol);
        command.Parameters.AddWithValue("$start", start.ToUniversalTime().Ticks);
        command.Parameters.AddWithValue("$end", end.ToUniversalTime().Ticks);
        return ReadBars(command);
    }

    public IReadOnlyList<(DateTimeOffset Start, DateTimeOffset End)> GetMissingSegments(
        string provider,
        string symbol,
        DateTimeOffset start,
        DateTimeOffset end)
    {
        var bars = GetBars(provider, symbol, start, end);
        if (bars.Count == 0)
        {
            return [(start, end)];
        }

        var segments = new List<(DateTimeOffset Start, DateTimeOffset End)>();
        var tolerance = TimeSpan.FromDays(4);
        var first = bars[0].Timestamp;
        if (first - start > tolerance)
        {
            segments.Add((start, first));
        }

        for (var index = 1; index < bars.Count; index++)
        {
            var previous = bars[index - 1].Timestamp;
            var current = bars[index].Timestamp;
            if (current - previous > TimeSpan.FromDays(4))
            {
                segments.Add((previous, current));
            }
        }

        var last = bars[^1].Timestamp;
        if (end - last > tolerance)
        {
            segments.Add((last, end));
        }

        return segments;
    }

    public void SaveBars(string provider, string symbol, IEnumerable<MarketBar> bars)
    {
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();
        foreach (var bar in bars)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = """
                INSERT INTO market_bars
                    (provider, symbol, timestamp, open, high, low, close, volume)
                VALUES ($provider, $symbol, $timestamp, $open, $high, $low, $close, $volume)
                ON CONFLICT(provider, symbol, timestamp) DO UPDATE SET
                    open = excluded.open,
                    high = excluded.high,
                    low = excluded.low,
                    close = excluded.close,
                    volume = excluded.volume;
                """;
            command.Parameters.AddWithValue("$provider", provider);
            command.Parameters.AddWithValue("$symbol", symbol);
            command.Parameters.AddWithValue("$timestamp", bar.Timestamp.ToUniversalTime().Ticks);
            command.Parameters.AddWithValue("$open", (object?)bar.Open ?? DBNull.Value);
            command.Parameters.AddWithValue("$high", (object?)bar.High ?? DBNull.Value);
            command.Parameters.AddWithValue("$low", (object?)bar.Low ?? DBNull.Value);
            command.Parameters.AddWithValue("$close", (object?)bar.Close ?? DBNull.Value);
            command.Parameters.AddWithValue("$volume", (object?)bar.Volume ?? DBNull.Value);
            command.ExecuteNonQuery();
        }

        transaction.Commit();
    }

    private void EnsureDatabase()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS market_bars (
                provider TEXT NOT NULL,
                symbol TEXT NOT NULL,
                timestamp INTEGER NOT NULL,
                open REAL NULL,
                high REAL NULL,
                low REAL NULL,
                close REAL NULL,
                volume REAL NULL,
                PRIMARY KEY (provider, symbol, timestamp)
            );
            CREATE INDEX IF NOT EXISTS idx_market_bars_lookup
                ON market_bars(provider, symbol, timestamp);
            """;
        command.ExecuteNonQuery();
    }

    private SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(
            new SqliteConnectionStringBuilder
            {
                DataSource = _databasePath,
                Mode = SqliteOpenMode.ReadWriteCreate
            }.ToString());
        connection.Open();
        return connection;
    }

    private static IReadOnlyList<MarketBar> ReadBars(SqliteCommand command)
    {
        var bars = new List<MarketBar>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            bars.Add(new MarketBar(
                new DateTimeOffset(new DateTime(reader.GetInt64(0), DateTimeKind.Utc)),
                reader.IsDBNull(1) ? null : reader.GetDouble(1),
                reader.IsDBNull(2) ? null : reader.GetDouble(2),
                reader.IsDBNull(3) ? null : reader.GetDouble(3),
                reader.IsDBNull(4) ? null : reader.GetDouble(4),
                reader.IsDBNull(5) ? null : reader.GetDouble(5)));
        }

        return bars;
    }
}
