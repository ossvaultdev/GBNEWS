using System.Collections.Concurrent;
using System.Globalization;
using System.Reflection;
using Microsoft.Data.Sqlite;

namespace MCPSoftMaker.Core;

/// <summary>
/// The SQLite database holding every project. The interface and the MCP server each open it
/// in their own process, so every change is written at once, one row at a time.
/// </summary>
public sealed class MetadataStore : IDisposable
{
    private static readonly ConcurrentDictionary<Type, PropertyInfo[]> Columns = new();
    private readonly SqliteConnection _connection;
    private readonly Lock _lock = new();

    public MetadataStore(string? path = null)
    {
        DatabasePath = Path.GetFullPath(path ?? DefaultPath);
        Directory.CreateDirectory(Path.GetDirectoryName(DatabasePath)!);
        _connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath,
            ForeignKeys = true,
            Pooling = false,
            DefaultTimeout = 10
        }.ToString());
        _connection.Open();
        // With a write-ahead log, NORMAL keeps the database consistent without waiting for the disk at every change.
        Execute("PRAGMA journal_mode=WAL; PRAGMA synchronous=NORMAL;");
        Execute(Schema);
        AddColumn("CodeName", "TEXT NOT NULL DEFAULT ''");
        AddColumn("Security", "TEXT NOT NULL DEFAULT ''");
    }

    public static string DefaultPath =>
        Environment.GetEnvironmentVariable("MCPSOFTMAKER_DB") is { Length: > 0 } custom
            ? custom
            : Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "MCPSoftMaker",
                "softmaker.db");

    public string DatabasePath { get; }

    /// <summary>Changes only when another process has written to the database.</summary>
    public long ExternalVersion
    {
        get
        {
            lock (_lock)
            {
                using var command = CreateCommand("PRAGMA data_version;");
                return (long)command.ExecuteScalar()!;
            }
        }
    }

    /// <summary>Several reads that must agree with each other, whatever another process writes in the meantime.</summary>
    public T Read<T>(Func<T> read)
    {
        lock (_lock)
        {
            Execute("BEGIN;");
            try
            {
                return read();
            }
            finally
            {
                Execute("COMMIT;");
            }
        }
    }

    /// <summary>Several changes that succeed or fail together.</summary>
    public T Write<T>(Func<T> write)
    {
        lock (_lock)
        {
            Execute("BEGIN IMMEDIATE;");
            try
            {
                var result = write();
                Execute("COMMIT;");
                return result;
            }
            catch
            {
                Execute("ROLLBACK;");
                throw;
            }
        }
    }

    /// <summary>Adds a column that a database made by an earlier version is missing.</summary>
    private void AddColumn(string name, string definition)
    {
        if (Exists()) return;
        try
        {
            Execute($"ALTER TABLE SoftProject ADD COLUMN {name} {definition};");
        }
        catch (SqliteException) when (Exists())
        {
            // The MCP server or the interface has just added it.
        }

        bool Exists()
        {
            using var command = CreateCommand($"SELECT COUNT(*) FROM pragma_table_info('SoftProject') WHERE name = '{name}';");
            return (long)command.ExecuteScalar()! > 0;
        }
    }

    public IReadOnlyList<SoftApp> Apps() => Query<SoftApp>("ORDER BY Id");
    public SoftApp? App(long projectId) => Children<SoftApp>("ProjectId", projectId).FirstOrDefault();
    public IReadOnlyList<SoftProject> Projects() => Query<SoftProject>("ORDER BY GroupName COLLATE NOCASE, Name COLLATE NOCASE");
    public IReadOnlyList<Screen> Screens(long projectId) => Children<Screen>("ProjectId", projectId);
    public IReadOnlyList<ScreenControl> Controls(long screenId) => Children<ScreenControl>("ScreenId", screenId);
    public IReadOnlyList<ScreenControl> ProjectControls(long projectId) => Grandchildren<ScreenControl>("ScreenId", "Screen", projectId);
    public IReadOnlyList<ScreenLink> ScreenLinks(long projectId) => Children<ScreenLink>("ProjectId", projectId);
    public IReadOnlyList<SoftFunction> Functions(long projectId) => Children<SoftFunction>("ProjectId", projectId);
    public IReadOnlyList<FunctionNode> Nodes(long functionId) => Children<FunctionNode>("FunctionId", functionId);
    public IReadOnlyList<NodeLink> NodeLinks(long functionId) => Children<NodeLink>("FunctionId", functionId);
    public IReadOnlyList<FunctionNode> ProjectNodes(long projectId) => Grandchildren<FunctionNode>("FunctionId", "SoftFunction", projectId);
    public IReadOnlyList<NodeLink> ProjectNodeLinks(long projectId) => Grandchildren<NodeLink>("FunctionId", "SoftFunction", projectId);
    public IReadOnlyList<DataSource> DataSources(long projectId) => Children<DataSource>("ProjectId", projectId);
    public IReadOnlyList<AiModel> Models(long projectId) => Children<AiModel>("ProjectId", projectId);
    public IReadOnlyList<ClaudeRequest> Requests(long projectId) => Children<ClaudeRequest>("ProjectId", projectId);

    public T? Find<T>(long id) where T : class, IEntity, new() =>
        Query<T>("WHERE Id = $value", id).FirstOrDefault();

    /// <summary>Reads the saved values into the object again. Returns false when the row was deleted.</summary>
    public bool Refresh<T>(T entity) where T : class, IEntity, new()
    {
        if (Find<T>(entity.Id) is not { } saved) return false;
        foreach (var column in ColumnsOf(typeof(T))) column.SetValue(entity, column.GetValue(saved));
        return true;
    }

    public T Add<T>(T entity) where T : IEntity
    {
        var columns = ColumnsOf(typeof(T));
        lock (_lock)
        {
            using var command = CreateCommand(
                $"INSERT INTO {typeof(T).Name} ({string.Join(", ", columns.Select(c => $"\"{c.Name}\""))}) " +
                $"VALUES ({string.Join(", ", columns.Select(c => "$" + c.Name))}); SELECT last_insert_rowid();");
            Bind(command, columns, entity);
            entity.Id = (long)command.ExecuteScalar()!;
        }
        return entity;
    }

    public void Update<T>(T entity) where T : IEntity
    {
        var columns = ColumnsOf(typeof(T));
        lock (_lock)
        {
            using var command = CreateCommand(
                $"UPDATE {typeof(T).Name} SET {string.Join(", ", columns.Select(c => $"\"{c.Name}\" = ${c.Name}"))} WHERE Id = $Id;");
            Bind(command, columns, entity);
            command.Parameters.AddWithValue("$Id", entity.Id);
            command.ExecuteNonQuery();
        }
    }

    /// <summary>Deletes the row and everything that depends on it. Files on disk are never touched.</summary>
    public void Delete<T>(T entity) where T : IEntity
    {
        lock (_lock)
        {
            using var command = CreateCommand($"DELETE FROM {typeof(T).Name} WHERE Id = $Id;");
            command.Parameters.AddWithValue("$Id", entity.Id);
            command.ExecuteNonQuery();
        }
    }

    /// <summary>Takes a waiting request, so that two Claude Code sessions never process the same one.</summary>
    public bool TryStart(ClaudeRequest request)
    {
        lock (_lock)
        {
            using var command = CreateCommand(
                "UPDATE ClaudeRequest SET Status = 'Running' WHERE Id = $Id AND Status = 'Pending';");
            command.Parameters.AddWithValue("$Id", request.Id);
            if (command.ExecuteNonQuery() == 0)
            {
                return false;
            }
        }
        request.Status = RequestStatus.Running;
        return true;
    }

    public void Dispose() => _connection.Dispose();

    private IReadOnlyList<T> Children<T>(string column, long id) where T : IEntity, new() =>
        Query<T>($"WHERE {column} = $value ORDER BY Id", id);

    private IReadOnlyList<T> Grandchildren<T>(string column, string parent, long projectId) where T : IEntity, new() =>
        Query<T>($"WHERE {column} IN (SELECT Id FROM {parent} WHERE ProjectId = $value) ORDER BY Id", projectId);

    private IReadOnlyList<T> Query<T>(string suffix, long? value = null) where T : IEntity, new()
    {
        var columns = ColumnsOf(typeof(T));
        lock (_lock)
        {
            using var command = CreateCommand(
                $"SELECT Id, {string.Join(", ", columns.Select(c => $"\"{c.Name}\""))} FROM {typeof(T).Name} {suffix};");
            if (value.HasValue)
            {
                command.Parameters.AddWithValue("$value", value.Value);
            }

            var result = new List<T>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var entity = new T { Id = reader.GetInt64(0) };
                for (var index = 0; index < columns.Length; index++)
                {
                    columns[index].SetValue(entity, Read(reader, index + 1, columns[index].PropertyType));
                }
                result.Add(entity);
            }
            return result;
        }
    }

    private static object? Read(SqliteDataReader reader, int index, Type type)
    {
        if (reader.IsDBNull(index)) return null;
        type = Nullable.GetUnderlyingType(type) ?? type;
        if (type == typeof(string)) return reader.GetString(index);
        if (type == typeof(double)) return reader.GetDouble(index);
        if (type == typeof(bool)) return reader.GetInt64(index) != 0;
        if (type == typeof(DateTime))
        {
            return DateTime.Parse(reader.GetString(index), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
        }
        return type.IsEnum ? Enum.Parse(type, reader.GetString(index)) : reader.GetInt64(index);
    }

    private static void Bind(SqliteCommand command, PropertyInfo[] columns, IEntity entity)
    {
        foreach (var column in columns)
        {
            command.Parameters.AddWithValue("$" + column.Name, column.GetValue(entity) switch
            {
                null => DBNull.Value,
                DateTime date => date.ToString("O", CultureInfo.InvariantCulture),
                Enum text => text.ToString(),
                bool flag => flag ? 1L : 0L,
                var other => other
            });
        }
    }

    private static PropertyInfo[] ColumnsOf(Type type) => Columns.GetOrAdd(type, static t =>
        t.GetProperties().Where(p => p.CanWrite && p.Name != nameof(IEntity.Id)).ToArray());

    private SqliteCommand CreateCommand(string sql)
    {
        var command = _connection.CreateCommand();
        command.CommandText = sql;
        return command;
    }

    private void Execute(string sql)
    {
        using var command = CreateCommand(sql);
        command.ExecuteNonQuery();
    }

    private const string Schema = """
        CREATE TABLE IF NOT EXISTS SoftProject (
            Id INTEGER PRIMARY KEY, Name TEXT NOT NULL, Description TEXT NOT NULL, Type TEXT NOT NULL,
            Navigation TEXT NOT NULL, Language TEXT NOT NULL, Framework TEXT NOT NULL, Tools TEXT NOT NULL,
            Folder TEXT NOT NULL UNIQUE COLLATE NOCASE, RemoteUrl TEXT NOT NULL, AutoSync INTEGER NOT NULL,
            Editor TEXT NOT NULL, License TEXT NOT NULL, Author TEXT NOT NULL, ClaudeSession TEXT NOT NULL,
            GroupName TEXT NOT NULL, Locked INTEGER NOT NULL, ShowGrid INTEGER NOT NULL, ConfirmDelete INTEGER NOT NULL,
            CreatedAt TEXT NOT NULL, CodeName TEXT NOT NULL DEFAULT '', Security TEXT NOT NULL DEFAULT '');
        CREATE TABLE IF NOT EXISTS SoftApp (
            Id INTEGER PRIMARY KEY, ProjectId INTEGER NOT NULL UNIQUE REFERENCES SoftProject(Id) ON DELETE CASCADE,
            Version TEXT NOT NULL, Notes TEXT NOT NULL, Program TEXT NOT NULL, FinishedAt TEXT NOT NULL,
            Launches INTEGER NOT NULL, LastLaunchedAt TEXT);
        CREATE TABLE IF NOT EXISTS Screen (
            Id INTEGER PRIMARY KEY, ProjectId INTEGER NOT NULL REFERENCES SoftProject(Id) ON DELETE CASCADE,
            Name TEXT NOT NULL, Kind TEXT NOT NULL, Notes TEXT NOT NULL, Width REAL NOT NULL, Height REAL NOT NULL,
            MapX REAL NOT NULL, MapY REAL NOT NULL, UNIQUE (ProjectId, Name));
        CREATE TABLE IF NOT EXISTS ScreenControl (
            Id INTEGER PRIMARY KEY, ScreenId INTEGER NOT NULL REFERENCES Screen(Id) ON DELETE CASCADE,
            Kind TEXT NOT NULL, Name TEXT NOT NULL, Text TEXT NOT NULL, Notes TEXT NOT NULL,
            X REAL NOT NULL, Y REAL NOT NULL, Width REAL NOT NULL, Height REAL NOT NULL, UNIQUE (ScreenId, Name));
        CREATE TABLE IF NOT EXISTS ScreenLink (
            Id INTEGER PRIMARY KEY, ProjectId INTEGER NOT NULL REFERENCES SoftProject(Id) ON DELETE CASCADE,
            FromScreenId INTEGER NOT NULL REFERENCES Screen(Id) ON DELETE CASCADE,
            ToScreenId INTEGER NOT NULL REFERENCES Screen(Id) ON DELETE CASCADE,
            ControlId INTEGER REFERENCES ScreenControl(Id) ON DELETE SET NULL, Label TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS SoftFunction (
            Id INTEGER PRIMARY KEY, ProjectId INTEGER NOT NULL REFERENCES SoftProject(Id) ON DELETE CASCADE,
            Name TEXT NOT NULL, Notes TEXT NOT NULL, UNIQUE (ProjectId, Name));
        CREATE TABLE IF NOT EXISTS FunctionNode (
            Id INTEGER PRIMARY KEY, FunctionId INTEGER NOT NULL REFERENCES SoftFunction(Id) ON DELETE CASCADE,
            Kind TEXT NOT NULL, Target TEXT NOT NULL, Detail TEXT NOT NULL, X REAL NOT NULL, Y REAL NOT NULL);
        CREATE TABLE IF NOT EXISTS NodeLink (
            Id INTEGER PRIMARY KEY, FunctionId INTEGER NOT NULL REFERENCES SoftFunction(Id) ON DELETE CASCADE,
            FromNodeId INTEGER NOT NULL REFERENCES FunctionNode(Id) ON DELETE CASCADE,
            ToNodeId INTEGER NOT NULL REFERENCES FunctionNode(Id) ON DELETE CASCADE,
            Label TEXT NOT NULL, UNIQUE (FromNodeId, ToNodeId));
        CREATE TABLE IF NOT EXISTS DataSource (
            Id INTEGER PRIMARY KEY, ProjectId INTEGER NOT NULL REFERENCES SoftProject(Id) ON DELETE CASCADE,
            Name TEXT NOT NULL, Kind TEXT NOT NULL, Location TEXT NOT NULL, Tables TEXT NOT NULL,
            Notes TEXT NOT NULL, UNIQUE (ProjectId, Name));
        CREATE TABLE IF NOT EXISTS AiModel (
            Id INTEGER PRIMARY KEY, ProjectId INTEGER NOT NULL REFERENCES SoftProject(Id) ON DELETE CASCADE,
            Name TEXT NOT NULL COLLATE NOCASE, Kind TEXT NOT NULL, Source TEXT NOT NULL, Details TEXT NOT NULL,
            Notes TEXT NOT NULL, CreatedAt TEXT NOT NULL, UNIQUE (ProjectId, Name));
        CREATE TABLE IF NOT EXISTS ClaudeRequest (
            Id INTEGER PRIMARY KEY, ProjectId INTEGER NOT NULL REFERENCES SoftProject(Id) ON DELETE CASCADE,
            Prompt TEXT NOT NULL, Status TEXT NOT NULL, Result TEXT NOT NULL, CreatedAt TEXT NOT NULL);
        CREATE INDEX IF NOT EXISTS FunctionNodeByFunction ON FunctionNode (FunctionId);
        CREATE INDEX IF NOT EXISTS NodeLinkByFunction ON NodeLink (FunctionId);
        CREATE INDEX IF NOT EXISTS NodeLinkByTarget ON NodeLink (ToNodeId);
        CREATE INDEX IF NOT EXISTS ClaudeRequestByProject ON ClaudeRequest (ProjectId);
        -- SQLite gives the number of a deleted row to the next one: a step must not follow it to another object.
        CREATE TRIGGER IF NOT EXISTS ForgetControl AFTER DELETE ON ScreenControl BEGIN
            UPDATE FunctionNode SET Target = 'control:0' WHERE Target = 'control:' || OLD.Id; END;
        CREATE TRIGGER IF NOT EXISTS ForgetScreen AFTER DELETE ON Screen BEGIN
            UPDATE FunctionNode SET Target = 'screen:0' WHERE Target = 'screen:' || OLD.Id; END;
        CREATE TRIGGER IF NOT EXISTS ForgetData AFTER DELETE ON DataSource BEGIN
            UPDATE FunctionNode SET Target = 'data:0' WHERE Target = 'data:' || OLD.Id; END;
        CREATE TRIGGER IF NOT EXISTS ForgetModel AFTER DELETE ON AiModel BEGIN
            UPDATE FunctionNode SET Target = 'model:0' WHERE Target = 'model:' || OLD.Id; END;
        """;
}
