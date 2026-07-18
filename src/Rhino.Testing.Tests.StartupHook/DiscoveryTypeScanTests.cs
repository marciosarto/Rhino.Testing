#if !NETFRAMEWORK
using System.Diagnostics;
using System.IO;

namespace Rhino.Testing.Tests
{
    // Asserts the discovery failure the startup hook fixes, in both directions. NUnit's
    // discovery calls Assembly.GetTypes() on the test assembly before any fixture or
    // attribute runs, so the failure can only be observed in a fresh process; these
    // tests spawn this assembly's own entry point (Program.cs), which performs that
    // exact type scan, with and without DOTNET_STARTUP_HOOKS.
    public class DiscoveryTypeScanTests
    {
        [Test]
        public void TypeScan_WithoutStartupHook_FailsToResolveRhinoCommon()
        {
            (int exitCode, string output) = RunTypeScan(startupHooks: null);

            Assert.That(exitCode, Is.EqualTo(Program.TypeScanFailedExitCode), output);
            Assert.That(output, Does.Contain("TYPESCAN_FAILED"));
            Assert.That(output, Does.Contain("RhinoCommon"));
        }

        [Test]
        public void TypeScan_WithStartupHook_Succeeds()
        {
            string rhinoTestingPath = Path.Combine(
                Path.GetDirectoryName(typeof(DiscoveryTypeScanTests).Assembly.Location)!,
                "Rhino.Testing.dll");

            (int exitCode, string output) = RunTypeScan(startupHooks: rhinoTestingPath);

            Assert.That(exitCode, Is.EqualTo(0), output);
            Assert.That(output, Does.Contain("TYPESCAN_OK"));
        }

        static (int ExitCode, string Output) RunTypeScan(string? startupHooks)
        {
            string assemblyPath = typeof(DiscoveryTypeScanTests).Assembly.Location;

            var startInfo = new ProcessStartInfo("dotnet", $"exec \"{assemblyPath}\"")
            {
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };

            // The testhost running these tests has DOTNET_STARTUP_HOOKS set through the
            // runsettings; the child must not inherit it for the failure case.
            startInfo.Environment.Remove("DOTNET_STARTUP_HOOKS");
            if (startupHooks is not null)
            {
                startInfo.Environment["DOTNET_STARTUP_HOOKS"] = startupHooks;
            }

            using Process process = Process.Start(startInfo)!;
            string output = process.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd();
            process.WaitForExit(60_000);

            return (process.ExitCode, output);
        }
    }
}
#endif
