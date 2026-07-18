using Rhino.Geometry;
using Rhino.Testing.Fixtures;

namespace Rhino.Testing.Tests
{
    // The real regression assertion of this project is that its tests are DISCOVERED at
    // all: GeometryHostTypes.cs contains types that make NUnit's discovery type scan
    // require RhinoCommon, which only resolves because the startup hook is active (see
    // Rhino.Testing.Tests.StartupHook.runsettings). Without it, the whole assembly
    // fails discovery and the runner reports that no tests are available.
    public class DiscoveryTest : RhinoTestFixture
    {
        [Test]
        public void Test()
        {
            Point3d point = new(1, 2, 3);
            Assert.That(point.X, Is.GreaterThan(0));
            Assert.That(point.Y, Is.GreaterThan(0));
            Assert.That(point.Z, Is.GreaterThan(0));
        }

#if !NETFRAMEWORK
        [Test]
        public void ComparerTest()
        {
            PointHostComparer comparer = new();
            Assert.That(comparer.AreEqual(new PointHost(1, 2, 3), new PointHost(1, 2, 3)), Is.True);
            Assert.That(comparer.AreEqual(new PointHost(1, 2, 3), new PointHost(4, 5, 6)), Is.False);
        }
#endif
    }
}
