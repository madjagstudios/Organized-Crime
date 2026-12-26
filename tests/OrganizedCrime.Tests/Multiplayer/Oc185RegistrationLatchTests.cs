using OrganizedCrime.Runtime.Multiplayer;
using Xunit;
namespace OrganizedCrime.Tests.Multiplayer;
public sealed class Oc185RegistrationLatchTests
{
    [Fact]
    public void Oc185_partial_native_registration_cannot_be_retried_or_constructed()
    {
        var latch = new OcNativeRegistrationLatch();
        var calls = 0;
        var nativeClaimsRegistered = false;
        Assert.Throws<InvalidOperationException>(() => latch.Ensure(() =>
        {
            calls++;
            nativeClaimsRegistered = true;
            throw new InvalidOperationException("vtable registration failed after dictionary insertion");
        }));
        Assert.True(nativeClaimsRegistered);
        Assert.Throws<InvalidOperationException>(() => latch.Ensure(() => calls++));
        Assert.Throws<InvalidOperationException>(() => latch.RequireComplete());
        Assert.Equal(1, calls);
    }
    [Fact]
    public void Oc185_success_is_published_only_after_registration_returns()
    {
        var latch = new OcNativeRegistrationLatch();
        var calls = 0;
        latch.Ensure(() =>
        {
            calls++;
            Assert.Throws<InvalidOperationException>(() => latch.RequireComplete());
            Assert.Throws<InvalidOperationException>(() => latch.Ensure(() => calls++));
        });
        latch.RequireComplete();
        latch.Ensure(() => calls++);
        Assert.Equal(1, calls);
    }
}
