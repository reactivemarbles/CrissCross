#:property TargetFramework=net11.0

using System.Diagnostics;

if (args is not [var directory, var signer] ||
    Environment.GetEnvironmentVariable("CERTUM_USER_ID") is not { Length: > 0 } ||
    Environment.GetEnvironmentVariable("CERTUM_OTP_URI") is not { Length: > 0 })
{
    await Console.Error.WriteLineAsync("Expected the package directory, signer path, and Certum credentials.");
    return 2;
}

var packages = Directory.GetFiles(directory, "*.nupkg").Order(StringComparer.Ordinal).ToArray();
if (packages.Length == 0)
{
    await Console.Error.WriteLineAsync("No NuGet packages to sign.");
    return 1;
}

using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(20));
var cancellationToken = timeout.Token;
var fingerprint = Environment.GetEnvironmentVariable("CERTUM_CERT_FINGERPRINT");
string[] fingerprintOptions = string.IsNullOrWhiteSpace(fingerprint) ? [] : ["--certificate-fingerprint", fingerprint];
var result = await RunAsync(signer, ["sign", .. packages, "--provider", "certum", "--hash", "SHA256", "--timestamp-url", "http://time.certum.pl"], cancellationToken);
if (result != 0)
{
    return result;
}

foreach (var package in packages)
{
    result = await RunAsync("dotnet", ["nuget", "verify", package, "--all", .. fingerprintOptions], cancellationToken);
    if (result != 0)
    {
        return result;
    }
}

return 0;

static async Task<int> RunAsync(string executable, string[] arguments, CancellationToken cancellationToken)
{
    var startInfo = new ProcessStartInfo(executable);
    foreach (var argument in arguments)
    {
        startInfo.ArgumentList.Add(argument);
    }

    using var process = Process.Start(startInfo) ?? throw new InvalidOperationException($"Could not start {executable}.");
    await process.WaitForExitAsync(cancellationToken);
    return process.ExitCode;
}
