using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakeDebitWallet : IChapter3Wallet
{
    public int Balance { get; set; }
    public List<int> Debits { get; } = new();

    public Chapter3WalletDebit TryDebit(int amount)
    {
        Debits.Add(amount);
        if (amount > Balance)
            return Chapter3WalletDebit.Short;
        Balance -= amount;
        return Chapter3WalletDebit.Debited;
    }
}
