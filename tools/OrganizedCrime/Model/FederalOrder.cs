namespace OrganizedCrime.Model;

// One active property order. A later file inherits the exact title and price
// until repurchase. Never delete a native property or transfer its inventory.
internal sealed record FederalTitle(FederalNotice Site, int Price)
{
    internal bool Valid => Site is { Valid: true, Report: null, Visited: false } &&
        FederalOrder.Eligible(Site) && Price is 350_000 or 600_000;
}

internal sealed record FederalDetainee(Guid Id, string Name)
{
    internal bool Valid => Id != Guid.Empty && Name is { Length: > 0 and <= 48 } &&
        !string.IsNullOrWhiteSpace(Name) && Name.All(c => !char.IsControl(c) && c is not ('<' or '>'));
}

internal enum LevyState { Due, Reserved, Applied }
internal sealed record FederalOrder(int Rate, FederalTitle? Title, bool Served = false,
    FederalDetainee? Employee = null, FederalDetainee? Dealer = null,
    LevyState Levy = LevyState.Due, float Balance = 0)
{
    internal bool Lethal => Rate == 30;
    internal int CustodyDays => Lethal ? 7 : 4;
    internal int Amount => (int)Math.Min(1_000_000_000d, Math.Floor((double)Balance * Rate / 100));
    internal static bool Eligible(FederalNotice? address) => address != null &&
        !address.Code.Equals("oc_fishwarehouse", StringComparison.OrdinalIgnoreCase) &&
        !address.Code.Equals("rv", StringComparison.OrdinalIgnoreCase);

    internal static FederalOrder Issue(FederalInquiry? previous, FederalNotice? first, FederalNotice? second)
    {
        if (previous == null) return new(0, null, Levy: LevyState.Applied);
        var site = Eligible(second) ? second : Eligible(first) ? first : null;
        bool max = previous.PreviousCases >= 1;
        var title = previous.Order?.Title ?? (site == null ? null : new FederalTitle(site, max ? 600_000 : 350_000));
        return new(max ? 30 : 15, title);
    }

    internal bool Allows(FederalOrder next) =>
        !Served && next == this with { Served = true } ||
        Levy == LevyState.Due && next.Levy == LevyState.Reserved &&
            this == next with { Levy = LevyState.Due, Balance = 0, Employee = null, Dealer = null } ||
        Levy == LevyState.Reserved && next == this with { Levy = LevyState.Applied };

    internal bool ValidFor(int prior) => Rate == (prior == 0 ? 0 : prior == 1 ? 15 : 30) &&
        (prior > 0 || Title == null && Levy == LevyState.Applied && Balance == 0 && Employee == null && Dealer == null) &&
        (prior != 1 || Title?.Price != 600_000) && Title is not { Valid: false } &&
        Employee is not { Valid: false } && Dealer is not { Valid: false } &&
        (Employee == null || Employee.Id != Dealer?.Id) &&
        Enum.IsDefined(Levy) && float.IsFinite(Balance) && Balance >= 0 &&
        (Levy != LevyState.Due || Balance == 0 && Employee == null && Dealer == null);

    internal bool Confiscated(string? code) => Title != null && Title.Site.Code == code;
    internal string Summary(int day, int opened)
    {
        var tax = Levy switch
        {
            LevyState.Applied => $"IRS levy   ${Amount:N0}",
            LevyState.Reserved => "IRS levy awaiting bank confirmation",
            _ => $"IRS assessment   {Rate}%"
        };
        string holds = day >= (long)opened + CustodyDays ? "" :
            (Employee == null ? "" : $"\nEmployee held   {Employee.Name}") +
            (Dealer == null ? "" : $"\nDealer held   {Dealer.Name}");
        return (Served ? "Warrant served" : day >= (long)opened + 2 ? "Warrant expired" :
            Lethal ? "Wanted dead or alive" : "Arrest warrant") +
            (Rate == 0 ? "" : $"\n{tax}") + (holds == "" ? "" : holds + $"\nRelease day   {(long)opened + CustodyDays}") +
            (Title == null ? "" : $"\nSeized   {Title.Site.Name}\nBuy back at the property   ${Title.Price:N0}");
    }
}
