using OrganizedCrime.Model;
using Il2CppScheduleOne.Persistence;
using Il2CppScheduleOne.Employees;
using UnityEngine;
using Il2CppScheduleOne.PlayerScripts;
using Il2CppScheduleOne.Product;
using ApiPlayer = S1API.Entities.Player;

namespace OrganizedCrime.Runtime;

// The street entrance remains the location anchor. The office uses the
// separate yard shutter and leaves the native street interaction intact.
internal sealed class Chapter4DockWorld : IChapter4Inventory, IChapter4Staff
{
    public static IReadOnlyList<Native.NativeContract> Contracts => Native.NativeStoryContracts.Chapter4DockWorld();

    private readonly string _slot;
    private readonly Func<string?> _active;
    private readonly Action<string> _log;
    private bool _seen;
    private bool _atGate;
    private bool _familyProbeFailed;

    internal Chapter4DockWorld(string slot, Func<string?> active, Action<string> log)
    {
        _slot = slot;
        _active = active;
        _log = log;
    }

    internal static bool GuestHudReady() =>
        LoadManager.Instance is { IsGameLoaded: true, IsLoading: false };

    internal Chapter4Site? Read()
    {
        if (!Chapter4Site.SameSlot(_slot, _active())) return null;
        // The beta can publish both the player and the save path while its
        // loading screen is still active. Don't expose commands during replay.
        var load = LoadManager.Instance;
        if (load == null || !load.IsLoading && !load.IsGameLoaded) return null;
        var root = GameObject.Find("/" + Chapter4Site.Path);
        if (root == null || !root.activeInHierarchy) return null;
        var transform = root.transform;
        var door = transform.Find("Industrial Metal Door (Static)");
        if (door == null || !door.gameObject.activeInHierarchy ||
            transform.Find("Bodyshop (1)/Interior/Office") == null ||
            transform.Find("Forklift") == null || transform.Find("Foundation") == null) return null;

        var player = ApiPlayer.Local;
        if (player is null) return null;
        var site = new Chapter4Site(Point(transform.position), Point(door.position), Point(player.Position));
        if (!site.Valid) return null;
        if (load.IsLoading) return site with { Loading = true };
        if (!_seen || site.AtGate != _atGate)
        {
            _seen = true;
            _atGate = site.AtGate;
            _log($"[OC-208] Small Warehouse hierarchy matched. Entrance range={_atGate}, root={transform.position}, door={door.position}.");
        }
        var familyDesk = false;
        try { familyDesk = Chapter4Waterfront.AtFamilyComputer(player.Position); }
        catch (Exception ex)
        {
            if (!_familyProbeFailed) _log($"[OC-208] HQ computer unavailable ({ex.GetType().Name}).");
            _familyProbeFailed = true;
        }
        return site with { Inventory = this, Staff = this, FamilyDesk = familyDesk, Properties = Properties };
    }

    private bool _propertiesUnavailable;
    private IReadOnlyList<FederalAddress> Properties()
    {
        try
        {
            var addresses = new List<FederalAddress>();
            foreach (var property in S1API.Property.PropertyManager.GetOwnedProperties())
            {
                if (property == null || !property.IsOwned) continue;
                var notice = new FederalNotice(property.PropertyCode, property.PropertyName);
                if (!notice.Valid) continue;
                var door = property.ExteriorSpawnPosition;
                if (float.IsFinite(door.x) && float.IsFinite(door.y) && float.IsFinite(door.z) &&
                    (door.x != 0 || door.z != 0))
                    addresses.Add(new(notice, Point(door)));
            }
            _propertiesUnavailable = false;
            return addresses;
        }
        catch (Exception ex)
        {
            if (!_propertiesUnavailable) _log($"[OC-68] Property list unavailable ({ex.GetType().Name}).");
            _propertiesUnavailable = true;
            return Array.Empty<FederalAddress>();
        }
    }

    private bool _rosterUnavailable;

    public IReadOnlyList<Chapter4Employee> Employees()
    {
        try
        {
            var employees = Roster().Select(pair => pair.Person)
                .OrderBy(p => !p.Available).ThenBy(p => !p.Handler).ThenBy(p => p.Name).ThenBy(p => p.Id).ToArray();
            _rosterUnavailable = false;
            return employees;
        }
        catch (Exception ex)
        {
            if (!_rosterUnavailable) _log($"[OC-208] Dock shifts paused ({ex.GetType().Name}).");
            _rosterUnavailable = true;
            return Array.Empty<Chapter4Employee>();
        }
    }

    // S1API's older PropertyWrapper has no ToS1, and FromS1 returns null
    // for these hires. Both game versions expose the owned-property roster.
    internal static IEnumerable<Employee> Hires()
    {
        var owned = Il2CppScheduleOne.Property.Property.OwnedProperties;
        if (owned == null) yield break;
        for (int p = 0; p < owned.Count; ++p)
        {
            var property = owned[p];
            if (property == null || !property.IsOwned) continue;
            var workers = property.Employees;
            if (workers == null) continue;
            for (int i = 0; i < workers.Count; i++)
            {
                var e = workers[i];
                if (e != null && !e.Fired && e.AssignedProperty == property) yield return e;
            }
        }
    }

    private static IEnumerable<(Chapter4Employee Person, Employee Actor)> Roster()
    {
        foreach (var e in Hires())
        {
            if (!Guid.TryParse(e.GUID.ToString(), out var id) || id == Guid.Empty) continue;
            var person = new Chapter4Employee(id, e.LongDisplayName, e.AssignedProperty.PropertyName,
                e.EmployeeType.ToString(), Hold(e), e.AssignedProperty.PropertyCode);
            yield return (person, e);
        }
    }

    internal static Employee? Handler(Guid id) =>
        Roster().SingleOrDefault(p => p.Person.Id == id && p.Person.Handler && p.Person.Available).Actor;

    internal static string? Hold(Employee e)
    {
        if (e.Fired || !e.IsActive || !e.gameObject.activeInHierarchy) return "Off duty";
        if (e.GetHome() == null) return "Assign a bed or locker at home";
        if (!e.PaidForToday) return "Pay today's wage at home";
        if (!e.CanWork() || e.Movement == null || !e.Movement.CanMove) return "Unavailable for work";
        if (e.IsAnyWorkInProgress() || e.TryCast<Packager>()?.configuration?.AssignedStationCount > 0)
            return "Busy at the home property";
        return null;
    }

    private PlayerInventory? Inventory => Chapter4Site.SameSlot(_slot, _active()) &&
        LoadManager.Instance is { IsGameLoaded: true, IsLoading: false } ? PlayerInventory.Instance : null;

    public int Slots => Math.Min(16, Inventory?.hotbarSlots?.Count ?? 0);

    public bool Read(int slot, out Chapter4Stack? stack, out string name) =>
        Inspect(slot, out stack, out name, out _);

    private bool Inspect(int index, out Chapter4Stack? stack, out string name, out HotbarSlot? source)
    {
        stack = null;
        name = "";
        source = null;
        try
        {
            var inventory = Inventory;
            var slots = inventory?.hotbarSlots;
            if (slots == null || index < 0 || index >= slots.Count || index >= 16) return false;
            var slot = slots[index];
            if (slot == null || slot == inventory!.equippedSlot || slot.IsLocked || slot.IsRemovalLocked) return false;
            var item = slot.ItemInstance;
            if (item == null) return slot.Quantity == 0;
            var product = item.TryCast<ProductItemInstance>();
            var pack = product?.AppliedPackaging;
            if (pack == null || product!.Definition == null) return false;
            stack = new(index, product.Definition.ID, pack.ID, (int)product.Quality, slot.Quantity, pack.Quantity);
            name = product.Name;
            source = slot;
            return stack.Valid;
        }
        catch (Exception ex)
        {
            _log($"[OC-208] Cannot inspect Dock delivery slot {index + 1}: {ex.Message}");
            return false;
        }
    }

    public bool AttemptRemoval(Chapter4Deposit receipt)
    {
        if (!Inspect(receipt.Before.Slot, out var stack, out _, out var slot) || stack != receipt.Before) return false;
        try { slot!.ChangeQuantity(-receipt.Packages, true); }
        catch (Exception ex) { _log($"[OC-208] Delivery needs a slot check: {ex.Message}"); }
        return true;
    }

    private static Release1WorldPoint Point(Vector3 position) => new(position.x, position.y, position.z);
}
