using Microsoft.EntityFrameworkCore;

namespace GBNews_PRJ1.Data;

public static class DatabaseSchemaInitializer
{
    private static readonly string[] UserProfileColumns =
    [
        "FirstName",
        "LastName",
        "Street",
        "HouseNumber",
        "City",
        "Country"
    ];

    public static async Task EnsureUserProfileColumnsAsync(ApplicationDbContext dbContext)
    {
        await dbContext.Database.OpenConnectionAsync();
        try
        {
            foreach (var column in UserProfileColumns)
            {
                await EnsureColumnAsync(dbContext, "AspNetUsers", column, "TEXT NOT NULL DEFAULT ''");
            }
        }
        finally
        {
            await dbContext.Database.CloseConnectionAsync();
        }
    }

    public static async Task EnsureDprmTablesAsync(ApplicationDbContext dbContext)
    {
        await dbContext.Database.OpenConnectionAsync();
        try
        {
            var connection = dbContext.Database.GetDbConnection();
            await using var command = connection.CreateCommand();
            command.CommandText = """
                CREATE TABLE IF NOT EXISTS "DprmWorkspaces" (
                    "Id" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    "Name" TEXT NOT NULL,
                    "UserId" TEXT NOT NULL,
                    "AcquisitionCompleted" INTEGER NOT NULL DEFAULT 0,
                    "TransformationCompleted" INTEGER NOT NULL DEFAULT 0,
                    "CreatedAt" TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS "DprmApiRequests" (
                    "Id" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    "Name" TEXT NOT NULL,
                    "Url" TEXT NOT NULL,
                    "Method" TEXT NOT NULL DEFAULT 'GET',
                    "Headers" TEXT NOT NULL DEFAULT '',
                    "Query" TEXT NOT NULL DEFAULT '',
                    "Description" TEXT NOT NULL DEFAULT '',
                    "ValidKey" TEXT NOT NULL DEFAULT '',
                    "StartKey" TEXT NOT NULL DEFAULT '',
                    "EndKey" TEXT NOT NULL DEFAULT '',
                    "WorkspaceId" INTEGER NOT NULL,
                    FOREIGN KEY ("WorkspaceId") REFERENCES "DprmWorkspaces" ("Id") ON DELETE CASCADE
                );
                CREATE TABLE IF NOT EXISTS "DprmAcquisitionResults" (
                    "Id" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    "WorkspaceId" INTEGER NOT NULL,
                    "RequestId" INTEGER NOT NULL,
                    "RequestName" TEXT NOT NULL,
                    "StatusCode" INTEGER NOT NULL,
                    "Content" TEXT NOT NULL DEFAULT '{}',
                    "TransformedContent" TEXT NOT NULL DEFAULT '{}',
                    "ExecutedAt" TEXT NOT NULL,
                    FOREIGN KEY ("WorkspaceId") REFERENCES "DprmWorkspaces" ("Id") ON DELETE CASCADE
                );
                CREATE TABLE IF NOT EXISTS "DprmTransformationDataSets" (
                    "Id" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    "Name" TEXT NOT NULL,
                    "Content" TEXT NOT NULL DEFAULT '{}',
                    "SourceResultIds" TEXT NOT NULL DEFAULT '',
                    "WorkspaceId" INTEGER NOT NULL,
                    "CreatedAt" TEXT NOT NULL,
                    FOREIGN KEY ("WorkspaceId") REFERENCES "DprmWorkspaces" ("Id") ON DELETE CASCADE
                );
                CREATE INDEX IF NOT EXISTS "IX_DprmWorkspaces_UserId" ON "DprmWorkspaces" ("UserId");
                CREATE INDEX IF NOT EXISTS "IX_DprmApiRequests_WorkspaceId" ON "DprmApiRequests" ("WorkspaceId");
                CREATE INDEX IF NOT EXISTS "IX_DprmAcquisitionResults_WorkspaceId" ON "DprmAcquisitionResults" ("WorkspaceId");
                CREATE INDEX IF NOT EXISTS "IX_DprmTransformationDataSets_WorkspaceId" ON "DprmTransformationDataSets" ("WorkspaceId");
                """;
            await command.ExecuteNonQueryAsync();
            await EnsureColumnAsync(dbContext, "DprmWorkspaces", "TablesAcquiredAt", "TEXT NULL");
            await EnsureColumnAsync(dbContext, "DprmWorkspaces", "TablesModified", "INTEGER NOT NULL DEFAULT 0");
        }
        finally
        {
            await dbContext.Database.CloseConnectionAsync();
        }
    }

    // Adds a column to a database created by an earlier version. The connection must be open.
    private static async Task EnsureColumnAsync(ApplicationDbContext dbContext, string table, string column, string definition)
    {
        var connection = dbContext.Database.GetDbConnection();
        await using (var command = connection.CreateCommand())
        {
            command.CommandText = $"PRAGMA table_info('{table}');";
            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                if (string.Equals(reader.GetString(1), column, StringComparison.OrdinalIgnoreCase)) return;
            }
        }

        await using var alter = connection.CreateCommand();
        alter.CommandText = $"ALTER TABLE \"{table}\" ADD COLUMN \"{column}\" {definition};";
        await alter.ExecuteNonQueryAsync();
    }
}
