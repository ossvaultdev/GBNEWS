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

    public IReadOnlyList<(DateTimeOffset Timestamp, double Value)> GetMacroEconomicObservations(
        string provider,
        string code)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT timestamp, value
            FROM macroeconomic_observations
            WHERE provider = $provider AND code = $code
            ORDER BY timestamp;
            """;
        command.Parameters.AddWithValue("$provider", provider);
        command.Parameters.AddWithValue("$code", code);

        var observations = new List<(DateTimeOffset Timestamp, double Value)>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            observations.Add((
                new DateTimeOffset(new DateTime(reader.GetInt64(0), DateTimeKind.Utc)),
                reader.GetDouble(1)));
        }
        return observations;
    }

    public void SaveMacroEconomicObservations(
        string provider,
        string code,
        IEnumerable<(DateTimeOffset Timestamp, double Value)> observations)
    {
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();
        foreach (var observation in observations)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = """
                INSERT INTO macroeconomic_observations
                    (provider, code, timestamp, value)
                VALUES ($provider, $code, $timestamp, $value)
                ON CONFLICT(provider, code, timestamp) DO UPDATE SET value = excluded.value;
                """;
            command.Parameters.AddWithValue("$provider", provider);
            command.Parameters.AddWithValue("$code", code);
            command.Parameters.AddWithValue("$timestamp", observation.Timestamp.ToUniversalTime().Ticks);
            command.Parameters.AddWithValue("$value", observation.Value);
            command.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    public IReadOnlyList<(DateTimeOffset Date, string Type, double? Amount, string Details)> GetCorporateActions(
        string symbol)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT action_date, action_type, amount, details
            FROM corporate_actions
            WHERE symbol = $symbol
            ORDER BY action_date DESC;
            """;
        command.Parameters.AddWithValue("$symbol", symbol);

        var actions = new List<(DateTimeOffset Date, string Type, double? Amount, string Details)>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            actions.Add((
                new DateTimeOffset(new DateTime(reader.GetInt64(0), DateTimeKind.Utc)),
                reader.GetString(1),
                reader.IsDBNull(2) ? null : reader.GetDouble(2),
                reader.GetString(3)));
        }
        return actions;
    }

    public void SaveCorporateActions(
        string symbol,
        IEnumerable<(DateTimeOffset Date, string Type, double? Amount, string Details)> actions)
    {
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();
        foreach (var action in actions)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = """
                INSERT INTO corporate_actions
                    (symbol, action_date, action_type, amount, details)
                VALUES ($symbol, $date, $type, $amount, $details)
                ON CONFLICT(symbol, action_date, action_type) DO UPDATE SET
                    amount = excluded.amount,
                    details = excluded.details;
                """;
            command.Parameters.AddWithValue("$symbol", symbol);
            command.Parameters.AddWithValue("$date", action.Date.ToUniversalTime().Ticks);
            command.Parameters.AddWithValue("$type", action.Type);
            command.Parameters.AddWithValue("$amount", (object?)action.Amount ?? DBNull.Value);
            command.Parameters.AddWithValue("$details", action.Details);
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
            CREATE TABLE IF NOT EXISTS macroeconomic_observations (
                provider TEXT NOT NULL,
                code TEXT NOT NULL,
                timestamp INTEGER NOT NULL,
                value REAL NOT NULL,
                PRIMARY KEY (provider, code, timestamp)
            );
            CREATE INDEX IF NOT EXISTS idx_macroeconomic_lookup
                ON macroeconomic_observations(provider, code, timestamp);
            CREATE TABLE IF NOT EXISTS corporate_actions (
                symbol TEXT NOT NULL,
                action_date INTEGER NOT NULL,
                action_type TEXT NOT NULL,
                amount REAL NULL,
                details TEXT NOT NULL,
                PRIMARY KEY (symbol, action_date, action_type)
            );
            CREATE INDEX IF NOT EXISTS idx_corporate_actions_symbol
                ON corporate_actions(symbol, action_date);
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
