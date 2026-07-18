#if !NETFRAMEWORK
using System;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;

/// <summary>
/// .NET startup hook that lets the testhost resolve Rhino assemblies from the Rhino
/// installation before test discovery runs.
///
/// NUnit calls <c>Assembly.GetTypes()</c> on the test assembly during test discovery
/// and fails the whole assembly if any single type cannot be loaded. A type whose
/// declaration references RhinoCommon — for example a class implementing
/// <c>IComparer&lt;T&gt;</c> where <c>T</c> exposes <c>Point3d</c> or <c>Curve</c>
/// members through its interfaces — forces RhinoCommon to be resolvable during that
/// scan, before <c>RhinoSetupFixture</c> or <c>RhinoTestFixtureAttribute</c> get a
/// chance to run <c>RhinoCore.Initialize()</c>. Discovery then fails with
/// "NUnit failed to load ..." and the runner reports that no tests are available.
///
/// A startup hook is the only extension point that runs early enough: the runtime
/// invokes <see cref="Initialize"/> before the testhost's entry point. Enable it by
/// pointing DOTNET_STARTUP_HOOKS at this assembly in a .runsettings file:
///
/// <code>
/// &lt;RunSettings&gt;
///   &lt;RunConfiguration&gt;
///     &lt;EnvironmentVariables&gt;
///       &lt;DOTNET_STARTUP_HOOKS&gt;Rhino.Testing&lt;/DOTNET_STARTUP_HOOKS&gt;
///     &lt;/EnvironmentVariables&gt;
///   &lt;/RunConfiguration&gt;
/// &lt;/RunSettings&gt;
/// </code>
///
/// The hook only registers a passive resolver probing the same locations, in the same
/// order, as <c>RhinoInside.Resolver</c>. It deliberately does not call
/// <c>RhinoInside.Resolver.Initialize</c>, which can only be called once and is called
/// later by <c>RhinoCore.Initialize()</c> during fixture setup.
///
/// The startup hook contract requires this type to be named <c>StartupHook</c>,
/// outside of any namespace, with a static parameterless <c>Initialize</c> method.
/// </summary>
internal static class StartupHook
{
    public static void Initialize()
    {
        AssemblyLoadContext.Default.Resolving += ResolveFromRhinoSystemDirectory;
    }

    static Assembly ResolveFromRhinoSystemDirectory(AssemblyLoadContext context, AssemblyName assemblyName)
    {
        if (string.IsNullOrEmpty(assemblyName.Name)
            || assemblyName.Name.EndsWith(".resources", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        string systemDir = Rhino.Testing.Configs.Current.RhinoSystemDir;
        if (string.IsNullOrEmpty(systemDir))
        {
            return null;
        }

        foreach (string dir in new string[] { Path.Combine(systemDir, "netcore"), systemDir })
        {
            string path = Path.Combine(dir, assemblyName.Name + ".dll");
            if (File.Exists(path))
            {
                return context.LoadFromAssemblyPath(path);
            }
        }

        return null;
    }
}
#endif
