using System.Diagnostics;

namespace LilAgents.Core;

public static class ShellEnvironment
{
    private static Dictionary<string, string>? _cachedEnvironment;

    public static Task<Dictionary<string, string>?> ResolveAsync()
    {
        if (_cachedEnvironment is not null)
            return Task.FromResult<Dictionary<string, string>?>(_cachedEnvironment);

        return Task.Run(() =>
        {
            try
            {
                var psi = new ProcessStartInfo("cmd.exe", "/c set")
                {
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var proc = Process.Start(psi)!;
                var output = proc.StandardOutput.ReadToEnd();
                proc.WaitForExit();

                var env = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var line in output.Split('\n', StringSplitOptions.RemoveEmptyEntries))
                {
                    var trimmed = line.TrimEnd('\r');
                    var eqIdx = trimmed.IndexOf('=');
                    if (eqIdx > 0)
                    {
                        var key = trimmed[..eqIdx];
                        var value = trimmed[(eqIdx + 1)..];
                        env[key] = value;
                    }
                }

                // Also merge HKCU\Environment user PATH if available
                try
                {
                    var userPath = Microsoft.Win32.Registry.GetValue(
                        @"HKEY_CURRENT_USER\Environment", "PATH", null) as string;
                    if (!string.IsNullOrEmpty(userPath) && env.TryGetValue("PATH", out var existingPath))
                    {
                        var merged = MergePaths(existingPath, userPath);
                        env["PATH"] = merged;
                    }
                }
                catch { /* registry read is best-effort */ }

                _cachedEnvironment = env;
                return (Dictionary<string, string>?)env;
            }
            catch
            {
                return null;
            }
        });
    }

    public static async Task<string?> FindBinaryAsync(string name, IEnumerable<string> fallbackPaths)
    {
        var env = await ResolveAsync();

        // Search PATH
        if (env?.TryGetValue("PATH", out var pathVar) == true && !string.IsNullOrEmpty(pathVar))
        {
            foreach (var dir in pathVar.Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                var candidate = Path.Combine(dir.Trim(), name + ".exe");
                if (File.Exists(candidate)) return candidate;
                // Also check without .exe (scripts, wrappers)
                var candidateNoExt = Path.Combine(dir.Trim(), name);
                if (File.Exists(candidateNoExt)) return candidateNoExt;
                // Check .cmd wrapper (common for Node-installed CLIs)
                var candidateCmd = Path.Combine(dir.Trim(), name + ".cmd");
                if (File.Exists(candidateCmd)) return candidateCmd;
            }
        }

        // Fallback paths
        foreach (var fallback in fallbackPaths)
        {
            var expanded = Environment.ExpandEnvironmentVariables(fallback);
            if (File.Exists(expanded)) return expanded;
            if (File.Exists(expanded + ".exe")) return expanded + ".exe";
            if (File.Exists(expanded + ".cmd")) return expanded + ".cmd";
        }

        return null;
    }

    public static async Task<Dictionary<string, string>> BuildProcessEnvironmentAsync(
        IEnumerable<string>? extraPaths = null)
    {
        var env = await ResolveAsync() ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var result = new Dictionary<string, string>(env, StringComparer.OrdinalIgnoreCase);

        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var essential = new List<string>
        {
            Path.Combine(home, ".local", "bin"),
            Path.Combine(home, "AppData", "Local", "Programs"),
            Path.Combine(home, "AppData", "Roaming", "npm"),
            Path.Combine(home, ".npm-global", "bin"),
        };
        if (extraPaths != null) essential.AddRange(extraPaths);

        var currentPath = result.TryGetValue("PATH", out var p) ? p : "";
        var missing = essential.Where(ep => !currentPath.Contains(ep)).ToList();
        if (missing.Count > 0)
            result["PATH"] = string.Join(";", missing) + ";" + currentPath;

        result["TERM"] = "dumb";
        result.Remove("CLAUDECODE");
        result.Remove("CLAUDE_CODE_ENTRYPOINT");

        return result;
    }

    private static string MergePaths(string existing, string additional)
    {
        var parts = existing.Split(';').ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var p in additional.Split(';'))
            parts.Add(p);
        return string.Join(";", parts);
    }
}
