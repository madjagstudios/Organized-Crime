using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class CaptureCreditWallet : IChapter3Wallet
{
    private readonly IChapter3Wallet _inner; private readonly Action _capture;
    internal CaptureCreditWallet(IChapter3Wallet inner, Action capture) { _inner = inner; _capture = capture; }
    public Chapter3WalletDebit TryDebit(int amount) => _inner.TryDebit(amount);
    public Chapter3WalletCredit TryCredit(int amount) { _capture(); return _inner.TryCredit(amount); }
}
