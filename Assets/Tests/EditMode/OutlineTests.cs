using System;
using System.Collections.Generic;
using System.Linq;
using CatConveyor.Machine;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class OutlineTests
    {
        [Test]
        public void RoundedRect_IsCounterClockwiseWithTheRightArea()
        {
            var rect = Outline.RoundedRect(1.1f, .92f, .22f);
            var expected = 1.1f * .92f - (4 - (float)Math.PI) * .22f * .22f;
            Assert.That(Outline.Area2(rect) / 2, Is.EqualTo(expected).Within(.01f));
            Assert.That(rect.Max(p => p.X), Is.EqualTo(.55f).Within(1e-4f));
            Assert.That(rect.Max(p => p.Z), Is.EqualTo(.46f).Within(1e-4f));
        }

        [Test]
        public void Stadium_HasTheBeltsArea()
        {
            var belt = Outline.Stadium(5.4f, .98f);
            var expected = 5.4f * 2 * .98f + (float)Math.PI * .98f * .98f;
            Assert.That(Outline.Area2(belt) / 2, Is.EqualTo(expected).Within(.02f));
        }

        [Test]
        public void StadiumsOfTheSameArcPairUpPointByPoint()
        {
            Assert.That(Outline.Stadium(5.4f, .2f).Length, Is.EqualTo(Outline.Stadium(5.4f, .98f).Length));
        }

        [Test]
        public void Inset_KeepsEveryEdgeTheSameDistanceIn()
        {
            var square = Outline.RoundedRect(2, 2, 0);
            var inner = Outline.Inset(square, .1f);
            Assert.That(Outline.Area2(inner) / 2, Is.EqualTo(1.8f * 1.8f).Within(1e-4f));
            var outer = Outline.Inset(square, -.1f);
            Assert.That(Outline.Area2(outer) / 2, Is.EqualTo(2.2f * 2.2f).Within(1e-4f));
        }

        [TestCaseSource(nameof(Shapes))]
        public void Triangulate_CoversTheOutlineWithCounterClockwiseTriangles(P2[] outline)
        {
            var triangles = Outline.Triangulate(outline);
            Assert.That(triangles.Length, Is.EqualTo(3 * (outline.Length - 2)));
            var area = 0f;
            for (var i = 0; i < triangles.Length; i += 3)
            {
                var triangle = new[] { outline[triangles[i]], outline[triangles[i + 1]], outline[triangles[i + 2]] };
                var a2 = Outline.Area2(triangle);
                Assert.That(a2, Is.GreaterThan(-1e-5f), "clockwise triangle");
                area += a2;
            }
            Assert.That(area, Is.EqualTo(Outline.Area2(outline)).Within(1e-3f));
        }

        [Test]
        public void FunnelOutlinesRunCounterClockwise()
        {
            Assert.That(Outline.Area2(MachineGeometry.FunnelFloor), Is.GreaterThan(0));
            Assert.That(Outline.Area2(MachineGeometry.FunnelRim), Is.GreaterThan(0));
        }

        private static IEnumerable<P2[]> Shapes()
        {
            yield return Outline.RoundedRect(1.5f, .62f, .31f);
            yield return Outline.Stadium(5.4f, .98f);
            yield return MachineGeometry.FunnelFloor;
            yield return MachineGeometry.FunnelRim;
            yield return Outline.Inset(MachineGeometry.FunnelRim, .03f);
        }
    }
}
