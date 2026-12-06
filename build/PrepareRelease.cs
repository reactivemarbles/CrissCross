#:property TargetFramework=net11.0

using System.Diagnostics;
using System.Globalization;

if (args is not [var bump, var channel] ||
    bump is not ("patch" or "minor" or "major") ||
    channel is not ("none" or "alpha" or "beta" or "rc"))
{
    await Console.Error.WriteLineAsync("Expected a release bump and a release channel.");
    return 2;
}

using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(2));
var cancellationToken = timeout.Token;
var tags = await ReadGitAsync(["tag", "--list", "v[0-9]*"], cancellationToken);
var current = new Version(3, 4, 0);
foreach (var tag in tags)
{
    if (Version.TryParse(tag.AsSpan(1), out var candidate) && candidate.Build >= 0 && candidate.Revision < 0 && candidate > current)
    {
        current = candidate;
    }
}

var next = bump switch
{
    "major" => new Version(current.Major + 1, 0, 0),
    "minor" => new Version(current.Major, current.Minor + 1, 0),
    _ => new Version(current.Major, current.Minor, current.Build + 1),
};
var version = next.ToString(3);
var prerelease = channel != "none";
if (prerelease)
{
    var prefix = $"v{version}-{channel}.";
    var sequence = 0;
    foreach (var existing in tags)
    {
        if (existing.StartsWith(prefix, StringComparison.Ordinal) &&
            int.TryParse(existing.AsSpan(prefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var number))
        {
            sequence = Math.Max(sequence, number);
        }
    }

    version = string.Create(CultureInfo.InvariantCulture, $"{version}-{channel}.{sequence + 1}");
}

var releaseTag = $"v{version}";
if (tags.Contains(releaseTag, StringComparer.Ordinal))
{
    await Console.Error.WriteLineAsync($"The tag {releaseTag} already exists.");
    return 1;
}

var source = (await ReadGitAsync(["rev-parse", "HEAD"], cancellationToken)).Single();
var output = Environment.GetEnvironmentVariable("GITHUB_OUTPUT") ??
    throw new InvalidOperationException("GITHUB_OUTPUT must be set.");
await File.AppendAllLinesAsync(output, [$"version={version}", $"tag={releaseTag}", $"source={source}", $"prerelease={(prerelease ? "true" : "false")}"], cancellationToken);
return 0;

static async Task<string[]> ReadGitAsync(string[] arguments, CancellationToken cancellationToken)
{
    var startInfo = new ProcessStartInfo("git") { RedirectStandardOutput = true };
    foreach (var argument in arguments)
    {
        startInfo.ArgumentList.Add(argument);
    }

    using var process = Process.Start(startInfo) ?? throw new InvalidOperationException("Could not start git.");
    var result = await process.StandardOutput.ReadToEndAsync(cancellationToken);
    await process.WaitForExitAsync(cancellationToken);
    if (process.ExitCode != 0)
    {
        throw new InvalidOperationException($"git {arguments[0]} failed with exit code {process.ExitCode}.");
    }

    return result.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
