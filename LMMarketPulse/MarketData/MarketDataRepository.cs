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

    /// <summary>Period for which a complete daily history was downloaded, if any.</summary>
    public (DateTimeOffset Start, DateTimeOffset End)? GetCoverage(string provider, string symbol)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT start_ticks, end_ticks FROM market_coverage
            WHERE provider = $provider AND symbol = $symbol;
            """;
        command.Parameters.AddWithValue("$provider", provider);
        command.Parameters.AddWithValue("$symbol", symbol);
        using var reader = command.ExecuteReader();
        return reader.Read()
            ? (new DateTimeOffset(reader.GetInt64(0), TimeSpan.Zero), new DateTimeOffset(reader.GetInt64(1), TimeSpan.Zero))
            : null;
    }

    /// <summary>
    /// Replaces every bar from <paramref name="start"/> onwards, so that partial intraday bars
    /// and bars of another granularity do not remain next to the downloaded ones.
    /// </summary>
    public void ReplaceBars(
        string provider,
        string symbol,
        DateTimeOffset start,
        DateTimeOffset coverageStart,
        DateTimeOffset coverageEnd,
        IReadOnlyList<MarketBar> bars)
    {
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();
        using (var delete = connection.CreateCommand())
        {
            delete.Transaction = transaction;
            delete.CommandText = """
                DELETE FROM market_bars
                WHERE provider = $provider AND symbol = $symbol AND timestamp >= $start;
                """;
            delete.Parameters.AddWithValue("$provider", provider);
            delete.Parameters.AddWithValue("$symbol", symbol);
            delete.Parameters.AddWithValue(
                "$start",
                Math.Min(start.UtcTicks, bars.Count > 0 ? bars.Min(bar => bar.Timestamp.UtcTicks) : long.MaxValue));
            delete.ExecuteNonQuery();
        }

        using (var insert = connection.CreateCommand())
        {
            insert.Transaction = transaction;
            insert.CommandText = """
                INSERT OR REPLACE INTO market_bars
                    (provider, symbol, timestamp, open, high, low, close, volume)
                VALUES ($provider, $symbol, $timestamp, $open, $high, $low, $close, $volume);
                """;
            insert.Parameters.AddWithValue("$provider", provider);
            insert.Parameters.AddWithValue("$symbol", symbol);
            var timestamp = insert.Parameters.Add("$timestamp", SqliteType.Integer);
            var open = insert.Parameters.Add("$open", SqliteType.Real);
            var high = insert.Parameters.Add("$high", SqliteType.Real);
            var low = insert.Parameters.Add("$low", SqliteType.Real);
            var close = insert.Parameters.Add("$close", SqliteType.Real);
            var volume = insert.Parameters.Add("$volume", SqliteType.Real);
            foreach (var bar in bars)
            {
                timestamp.Value = bar.Timestamp.UtcTicks;
                open.Value = (object?)bar.Open ?? DBNull.Value;
                high.Value = (object?)bar.High ?? DBNull.Value;
                low.Value = (object?)bar.Low ?? DBNull.Value;
                close.Value = (object?)bar.Close ?? DBNull.Value;
                volume.Value = (object?)bar.Volume ?? DBNull.Value;
                insert.ExecuteNonQuery();
            }
        }

        using (var coverage = connection.CreateCommand())
        {
            coverage.Transaction = transaction;
            coverage.CommandText = """
                INSERT OR REPLACE INTO market_coverage (provider, symbol, start_ticks, end_ticks)
                VALUES ($provider, $symbol, $start, $end);
                """;
            coverage.Parameters.AddWithValue("$provider", provider);
            coverage.Parameters.AddWithValue("$symbol", symbol);
            coverage.Parameters.AddWithValue("$start", coverageStart.UtcTicks);
            coverage.Parameters.AddWithValue("$end", coverageEnd.UtcTicks);
            coverage.ExecuteNonQuery();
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
        var timestamp = command.Parameters.Add("$timestamp", SqliteType.Integer);
        var value = command.Parameters.Add("$value", SqliteType.Real);
        foreach (var observation in observations)
        {
            timestamp.Value = observation.Timestamp.UtcTicks;
            value.Value = observation.Value;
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
            CREATE TABLE IF NOT EXISTS market_coverage (
                provider TEXT NOT NULL,
                symbol TEXT NOT NULL,
                start_ticks INTEGER NOT NULL,
                end_ticks INTEGER NOT NULL,
                PRIMARY KEY (provider, symbol)
            );
            CREATE TABLE IF NOT EXISTS macroeconomic_observations (
                provider TEXT NOT NULL,
                code TEXT NOT NULL,
                timestamp INTEGER NOT NULL,
                value REAL NOT NULL,
                PRIMARY KEY (provider, code, timestamp)
            );
            CREATE TABLE IF NOT EXISTS corporate_actions (
                symbol TEXT NOT NULL,
                action_date INTEGER NOT NULL,
                action_type TEXT NOT NULL,
                amount REAL NULL,
                details TEXT NOT NULL,
                PRIMARY KEY (symbol, action_date, action_type)
            );
            -- These indexes only duplicated the primary keys and slowed down every write.
            DROP INDEX IF EXISTS idx_market_bars_lookup;
            DROP INDEX IF EXISTS idx_macroeconomic_lookup;
            DROP INDEX IF EXISTS idx_corporate_actions_symbol;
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
