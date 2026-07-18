#if !NETFRAMEWORK
using Rhino.Geometry;

namespace Rhino.Testing.Tests
{
    // These types reproduce the discovery failure the startup hook fixes: RhinoCommon
    // types appear in member signatures of an interface, and a generic instantiation
    // with the implementing type appears in another type's declaration. Loading
    // PointHostComparer during NUnit's discovery type scan then forces the CLR to build
    // PointHost's interface map, which resolves the Point3d signature and requires
    // RhinoCommon to be resolvable — before any fixture has initialized Rhino.

    public interface IPointHost
    {
        Point3d Location { get; }
    }

    public sealed class PointHost : IPointHost
    {
        public PointHost(double x, double y, double z) => Location = new Point3d(x, y, z);

        public Point3d Location { get; }
    }

    public interface IHostComparer<T>
    {
        bool AreEqual(T expected, T actual);
    }

    public sealed class PointHostComparer : IHostComparer<PointHost>
    {
        public bool AreEqual(PointHost expected, PointHost actual)
            => expected.Location.DistanceTo(actual.Location) < RhinoMath.ZeroTolerance;
    }
}
#endif
