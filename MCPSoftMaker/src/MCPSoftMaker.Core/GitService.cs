namespace MCPSoftMaker.Core;

/// <summary>Keeps the local folder and its optional GitHub repository in step.</summary>
public static class GitService
{
    public static void ValidateRemote(string url)
    {
        var valid = Uri.TryCreate(url, UriKind.Absolute, out var uri)
            ? uri.Scheme is "https" or "ssh" || uri.IsFile
            : url.StartsWith("git@", StringComparison.Ordinal) && url.Contains(':');
        if (!valid || url.Any(char.IsWhiteSpace) && !Path.IsPathFullyQualified(url))
        {
            throw new InvalidOperationException(
                "Enter a repository address such as https://github.com/name/repository.git.");
        }
        if (uri is { UserInfo.Length: > 0, Scheme: "https" })
        {
            throw new InvalidOperationException(
                "Remove the password or token from the repository address: it would be saved unencrypted.");
        }
    }

    public static Task CloneAsync(string url, string folder, CancellationToken token) =>
        RunAsync(null, token, "clone", "--", url, folder);

    public static Task InitializeAsync(string folder, CancellationToken token) =>
        RunAsync(folder, token, "init", "-b", "main");

    /// <summary>Points a freshly initialized folder at a remote repository, without fetching from it.</summary>
    public static Task AddRemoteAsync(string folder, string url, CancellationToken token) =>
        RunAsync(folder, token, "remote", "add", "origin", url);

    /// <summary>
    /// Commits every local change, then exchanges commits with the remote repository.
    /// Nothing is ever forced: a conflict cancels the exchange and leaves the local work as it was.
    /// </summary>
    public static async Task<string> SynchronizeAsync(string folder, string message, CancellationToken token)
    {
        // Without its own repository, Git would commit into the one of a parent folder.
        if (!Path.Exists(Path.Combine(folder, ".git")))
        {
            throw new InvalidOperationException($"{folder} is not a Git repository. Run \"git init -b main\" in it first.");
        }
        await RunAsync(folder, token, "add", "--all");
        var committed = false;
        if (!(await TryAsync(folder, token, "diff", "--cached", "--quiet")).Success)
        {
            await RunAsync(folder, token, "commit", "-m", message);
            committed = true;
        }

        var saved = committed ? "Changes committed" : "No local change";
        if ((await RunAsync(folder, token, "remote")).Trim().Length == 0)
        {
            return $"{saved}. This project has no remote repository.";
        }

        var branch = (await RunAsync(folder, token, "symbolic-ref", "--short", "HEAD")).Trim();
        await RunAsync(folder, token, "fetch", "origin");
        if ((await TryAsync(folder, token, "rev-parse", "--verify", "--quiet", $"refs/remotes/origin/{branch}")).Success)
        {
            var rebase = await TryAsync(folder, token, "rebase", $"origin/{branch}");
            if (!rebase.Success)
            {
                await TryAsync(folder, token, "rebase", "--abort");
                throw new InvalidOperationException(
                    "The local and remote versions change the same lines. Nothing was lost: resolve the conflict in " +
                    $"your editor, then synchronize again.{Environment.NewLine}{rebase.Message}");
            }
        }
        await RunAsync(folder, token, "push", "-u", "origin", branch);
        return $"{saved}. Local folder and remote repository are synchronized.";
    }

    private static async Task<string> RunAsync(string? folder, CancellationToken token, params string[] arguments)
    {
        var result = await TryAsync(folder, token, arguments);
        return result.Success
            ? result.Output
            : throw new InvalidOperationException($"git {arguments[0]}: {result.Message}");
    }

    private static async Task<ProcessResult> TryAsync(string? folder, CancellationToken token, params string[] arguments)
    {
        for (var attempt = 1; ; attempt++)
        {
            var result = await ProcessRunner.RunAsync("git", arguments, folder, TimeSpan.FromMinutes(3),
                environment: variables => variables["GIT_TERMINAL_PROMPT"] = "0", cancellationToken: token);
            // An antivirus can hold a file that Git has just created. These commands can safely run again.
            var blocked = result.Interrupted && arguments[0] is not "commit"
                          || !result.Success && result.Message.Contains("Permission denied", StringComparison.Ordinal)
                                             && !result.Message.Contains("publickey", StringComparison.Ordinal);
            if (!blocked || attempt == 12 || arguments[0] is "clone" or "rebase") return result;
            await Task.Delay(Math.Min(300 * attempt, 2000), token);
        }
    }
}
