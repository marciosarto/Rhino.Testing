#if !NETFRAMEWORK
using System;
using System.Reflection;

// Entry point used by DiscoveryTypeScanTests: when this assembly is run directly
// (dotnet exec Rhino.Testing.Tests.StartupHook.dll) it performs the same eager type
// scan NUnit runs during test discovery and reports the outcome through its exit code.
// The test runner does not use this entry point - testhost loads the assembly itself.
internal static class Program
{
    internal const int TypeScanFailedExitCode = 2;

    private static int Main()
    {
        try
        {
            typeof(Program).Assembly.GetTypes();
            Console.WriteLine("TYPESCAN_OK");
            return 0;
        }
        catch (ReflectionTypeLoadException ex)
        {
            Console.WriteLine("TYPESCAN_FAILED");
            foreach (Exception le in ex.LoaderExceptions)
            {
                Console.WriteLine(le?.Message);
            }

            return TypeScanFailedExitCode;
        }
    }
}
#endif
