using System.ComponentModel;
using Microsoft.Data.Sqlite;

namespace MCPSoftMaker.Core;

/// <summary>Failures that are explained to the user instead of stopping the program.</summary>
public static class Failures
{
    public static bool IsExpected(Exception exception) => exception is
        InvalidOperationException or IOException or UnauthorizedAccessException or SqliteException or Win32Exception;

    public static string Explain(Exception exception) => exception switch
    {
        SqliteException { SqliteErrorCode: 19 } => "This name is already used.",
        SqliteException => $"Database: {exception.Message}",
        _ => exception.Message
    };
}
