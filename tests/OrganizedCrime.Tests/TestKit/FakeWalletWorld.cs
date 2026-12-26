using OrganizedCrime.Model;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;

namespace OrganizedCrime.Tests.TestKit;

// Unconfigured calls throw. Handlers opt into only the capability a scenario exercises.
internal sealed class FakeWalletWorld : IWalletWorld
{
    public delegate Release1SmallCourtesyWorldReadStatus TryReadCashBalanceCallback(out float balance);
    public TryReadCashBalanceCallback? TryReadCashBalanceHandler { get; set; }
    public Release1SmallCourtesyWorldReadStatus TryReadCashBalance(out float balance)
    {
        if (TryReadCashBalanceHandler is null)
        {
            throw new NotSupportedException();
        }
        return TryReadCashBalanceHandler(out balance);
    }

    public delegate Release1SmallCourtesyWorldMutationStatus TryChangeCashBalanceCallback(float amount);
    public TryChangeCashBalanceCallback? TryChangeCashBalanceHandler { get; set; }
    public Release1SmallCourtesyWorldMutationStatus TryChangeCashBalance(float amount)
    {
        if (TryChangeCashBalanceHandler is null)
        {
            throw new NotSupportedException();
        }
        return TryChangeCashBalanceHandler(amount);
    }

    public delegate Release1SmallCourtesyWorldMutationStatus TryDebitCashBalanceCallback(float amount);
    public TryDebitCashBalanceCallback? TryDebitCashBalanceHandler { get; set; }
    public Release1SmallCourtesyWorldMutationStatus TryDebitCashBalance(float amount)
    {
        if (TryDebitCashBalanceHandler is null)
        {
            throw new NotSupportedException();
        }
        return TryDebitCashBalanceHandler(amount);
    }
}
