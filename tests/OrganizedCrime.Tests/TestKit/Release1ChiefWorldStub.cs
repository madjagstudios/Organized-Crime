using OrganizedCrime.Model;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;

namespace OrganizedCrime.Tests.TestKit;

// Shared strict world stub; overrides and exceptions are characterized in OC-157.
internal abstract class Release1ChiefWorldStub : IChiefWorld
{
    private FakeGameTimeWorld GameTime { get; } = new();
    private FakeWalletWorld Wallet { get; } = new();
    private FakeLockdownWorld Lockdown { get; } = new();

        public Release1SmallCourtesyWorldReadStatus TryReadContext(out Release1StoryHostContextSnapshot context) => GameTime.TryReadContext(out context);
        public virtual Release1SmallCourtesyWorldReadStatus TryReadCanonicalTotalMinutes(out double totalMinutes) => GameTime.TryReadCanonicalTotalMinutes(out totalMinutes);
        public virtual Release1SmallCourtesyWorldReadStatus TryReadCashBalance(out float balance) => Wallet.TryReadCashBalance(out balance);
        public virtual Release1SmallCourtesyWorldMutationStatus TryChangeCashBalance(float amount) => Wallet.TryChangeCashBalance(amount);
        public virtual Release1SmallCourtesyWorldMutationStatus TryDebitCashBalance(float amount) => Wallet.TryDebitCashBalance(amount);
        public virtual Release1SmallCourtesyWorldMutationStatus TryEngageLockdown(out string reason) => Lockdown.TryEngageLockdown(out reason);
        public virtual Release1SmallCourtesyWorldMutationStatus TryReleaseLockdown(out string reason) => Lockdown.TryReleaseLockdown(out reason);

}
