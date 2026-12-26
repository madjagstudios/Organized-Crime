using OrganizedCrime.Model;
using Xunit;

namespace OrganizedCrime.Tests;

public sealed class Chapter4PierPlanTests
{
    [Theory]
    [InlineData(1, 4)]
    [InlineData(2, 4)]
    [InlineData(3, 6)]
    [InlineData(4, 6)]
    [InlineData(5, 8)]
    [InlineData(6, 8)]
    public void Freight_clears_cabin_and_neighbours_and_stays_in_reach(int level, int slots)
    {
        var plan = Chapter4PierPlan.For(level);
        Assert.Equal(slots, plan.Positions);
        foreach (bool containers in new[] { true, false })
        {
            float width = containers ? 2.46f * plan.ContainerScale : 2.24f;
            float length = containers ? 6.19f * plan.ContainerScale : 3.36f;
            float height = containers ? 2.59f * plan.ContainerScale : 2.24f;
            var loads = Enumerable.Range(0, slots).Select(i => plan.Stow(i, containers)).ToArray();
            for (int i = 0; i < slots; ++i)
            {
                var (x, h, z) = loads[i];
                Assert.InRange(z, 4.89f - plan.ShipLength / 2 + length / 2, (plan.ShipLength - length) / 2);
                Assert.True(Math.Abs(x) + width / 2 < 3);
                float bottom = h - height / 2;
                if (level >= 5 && i >= 4)
                {
                    var below = loads[i - 4];
                    Assert.Equal((below.X, below.Z), (x, z));
                    Assert.Equal(below.H + height / 2, bottom, 3);
                }
                else Assert.Equal(2.27f, bottom, 3);
                if (level >= 5)
                {
                    float dx = plan.West - 7 + x - (-60.5f);
                    float dz = 188 + plan.ShipLength / 2 + z - 208.5f;
                    Assert.True(dx * dx + dz * dz <= 13 * 13);
                }
                foreach (var other in loads.Take(i))
                    Assert.True(Math.Abs(x - other.X) >= width || Math.Abs(z - other.Z) >= length ||
                        Math.Abs(h - other.H) >= height - .001f);
            }
        }
    }
}
