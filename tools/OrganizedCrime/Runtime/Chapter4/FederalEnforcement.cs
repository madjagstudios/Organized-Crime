using Il2CppScheduleOne.Economy;
using Il2CppScheduleOne.NPCs;
using OrganizedCrime.Model;
using S1API.Money;
using UnityEngine;
using Player = S1API.Entities.Player;
using Property = Il2CppScheduleOne.Property.Property;

namespace OrganizedCrime.Runtime;

internal sealed class FederalEnforcement
{
    // Game-time delegates can still run on a disabled GameObject. These
    // prefixes affect only the exact components suspended by this host.
    private static readonly HashSet<IntPtr> Paused = new();
    private static bool _installed;
    private static bool PermitWork(Il2CppScheduleOne.Employees.Employee __instance) => !Paused.Contains(__instance.Pointer) || !Platform.FishNetHostGate.IsHostNow();
    private static bool PermitContract(Dealer __instance) => !Paused.Contains(__instance.Pointer) || !Platform.FishNetHostGate.IsHostNow();
    private static bool PermitSchedule(NPCScheduleManager __instance) => !Paused.Contains(__instance.Pointer) || !Platform.FishNetHostGate.IsHostNow();
    private static bool PermitBehaviour(Il2CppScheduleOne.NPCs.Behaviour.NPCBehaviour __instance) =>
        !Paused.Contains(__instance.Pointer) || !Platform.FishNetHostGate.IsHostNow();

    private static void Install()
    {
        if (_installed) return;
        var harmony = new HarmonyLib.Harmony("MadJag.OrganizedCrime.FederalCustody");
        void Guard(Type type, string member, string prefix, params Type[] args)
        {
            var target = HarmonyLib.AccessTools.Method(type, member, args);
            if (target == null || target.DeclaringType != type) throw new MissingMethodException(type.Name, member);
            harmony.Patch(target, prefix: new HarmonyLib.HarmonyMethod(typeof(FederalEnforcement), prefix));
        }
        try
        {
            Guard(typeof(Il2CppScheduleOne.Employees.Employee), "CanWork", nameof(PermitWork));
            Guard(typeof(Dealer), "ShouldAcceptContract", nameof(PermitContract),
                typeof(Il2CppScheduleOne.Quests.ContractInfo), typeof(Il2CppScheduleOne.Economy.Customer));
            Guard(typeof(NPCScheduleManager), "OnTick", nameof(PermitSchedule));
            Guard(typeof(NPCScheduleManager), "UpdateActions", nameof(PermitSchedule));
            Guard(typeof(Il2CppScheduleOne.NPCs.Behaviour.NPCBehaviour), "OnTick", nameof(PermitBehaviour));
            _installed = true;
        }
        catch
        {
            harmony.UnpatchSelf();
            throw;
        }
    }

    private readonly Dictionary<Guid, IntPtr[]> _components = new();
    private readonly Action<string> _log;
    private readonly Dictionary<Guid, NPC> _held = new();
    internal bool HasHolds => _held.Count != 0;
    private bool _warned;
    private readonly Func<IEnumerable<Il2CppScheduleOne.Employees.Employee>> _hires;
    internal FederalEnforcement(Action<string> log, Func<IEnumerable<Il2CppScheduleOne.Employees.Employee>> hires)
    {
        _hires = hires;
        _log = log;
    }

    private static IEnumerable<Dealer> Recruits()
    {
        var list = Dealer.AllPlayerDealers;
        if (list == null) yield break;
        for (var i = 0; i < list.Count; i++)
        {
            var dealer = list[i];
            if (dealer != null && dealer.IsRecruited) yield return dealer;
        }
    }

    private static Guid Key(NPC actor) =>
        Guid.TryParse(actor.GUID.ToString(), out var id) ? id : Guid.Empty;

    private static FederalDetainee? Pick(IEnumerable<NPC> roster) =>
        roster.Where(n => n.IsActive && n.gameObject.activeInHierarchy)
            .Select(n => new FederalDetainee(Key(n), n.LongDisplayName))
            .Where(n => n.Valid).OrderBy(n => n.Id).FirstOrDefault();

    // Reserve first. Only the writer that wins this exact case revision
    // can make the bank call. Recovery may confirm it but never replay it.
    private void Assess(Chapter4DockController controller, FederalInquiry file, FederalOrder order)
    {
        float balance = Money.GetOnlineBalance();
        if (!float.IsFinite(balance) || balance < 0) return;
        if (order.Levy == LevyState.Due)
        {
            var reserved = order with
            {
                Balance = balance, Levy = LevyState.Reserved,
                Employee = Pick(_hires()),
                Dealer = Pick(Recruits())
            };
            if (!controller.UpdateOrder(file.Shipment, order, reserved)) return;
            order = reserved;
            if (order.Amount > 0)
                Money.CreateOnlineTransaction("IRS", -order.Amount, 1, $"Federal order {file.Shipment}");
            _log($"[OC-68] Order {file.Shipment}, IRS {balance} less {order.Amount}, employee={order.Employee?.Name}, dealer={order.Dealer?.Name}, title={order.Title?.Site.Code}.");
        }
        if (Money.GetOnlineBalance() == order.Balance - order.Amount &&
            controller.UpdateOrder(file.Shipment, order, order with { Levy = LevyState.Applied }))
            _log($"[OC-68] IRS confirmed {file.Shipment}, bank {order.Balance - order.Amount}.");
    }

    private void Restore(Guid id)
    {
        var actor = _held[id];
        if (_components.Remove(id, out var components))
            foreach (var entry in components) Paused.Remove(entry);
        if (actor != null && Key(actor) == id && !actor.gameObject.activeSelf)
            actor.gameObject.SetActive(true);
        _held.Remove(id);
        _log($"[OC-68] Released {id}.");
    }

    internal void Reset()
    {
        foreach (var id in _held.Keys.ToArray())
        {
            try { Restore(id); }
            catch (Exception e) { _log($"[OC-68] Release unavailable during teardown ({e.GetType().Name})."); }
        }
        _held.Clear();
    }

    private void Hold(NPC actor, Guid id)
    {
        // NPC.SetActive(false) parks actors below the map while schedules keep
        // requesting paths. Suspend the spawned root in place instead.
        if (id == Guid.Empty || !actor.IsActive || !actor.gameObject.activeSelf) return;
        Install();
        if (_components.Remove(id, out var previous))
            foreach (var entry in previous) Paused.Remove(entry);
        var schedule = actor.GetComponentInChildren<NPCScheduleManager>(true);
        var components = new[] { actor.Pointer, actor.Behaviour?.Pointer ?? IntPtr.Zero,
            schedule?.Pointer ?? IntPtr.Zero };
        _components[id] = components;
        foreach (var entry in components) if (entry != IntPtr.Zero) Paused.Add(entry);
        _held[id] = actor;
        actor.gameObject.SetActive(false);
        _log($"[OC-68] Holding {actor.LongDisplayName}, in scene={actor.gameObject.activeInHierarchy}.");
    }

    private void Custody(FederalOrder order, bool detained)
    {
        var keep = new HashSet<Guid>();
        foreach (var employee in _hires())
        {
            var id = Key(employee);
            if (!(detained && order.Employee?.Id == id) && !order.Confiscated(employee.AssignedProperty.PropertyCode))
                continue;
            keep.Add(id);
            Hold(employee, id);
        }
        if (detained && order.Dealer != null)
        {
            foreach (var dealer in Recruits())
            {
                if (Key(dealer) != order.Dealer.Id) continue;
                keep.Add(order.Dealer.Id);
                Hold(dealer, order.Dealer.Id);
            }
        }
        foreach (var id in _held.Keys.Where(id => !keep.Contains(id)).ToArray()) Restore(id);
    }

    private void EnforceTitle(FederalTitle title, Player player)
    {
        var owned = Property.OwnedProperties;
        if (owned == null) return;
        for (var i = 0; i < owned.Count; i++)
        {
            var p = owned[i];
            if (p == null || !p.IsOwned || p.PropertyCode != title.Site.Code ||
                !p.DoBoundsContainPoint(player.Position)) continue;
            var exterior = S1API.Property.PropertyManager.GetOwnedProperties()
                .FirstOrDefault(x => x.PropertyCode == title.Site.Code && x.IsOwned);
            if (exterior == null) return;
            var exit = exterior.ExteriorSpawnPosition + Vector3.up * .65f;
            if (exit.sqrMagnitude > 1 && !p.DoBoundsContainPoint(exit))
            {
                player.Position = exit;
                _log($"[OC-68] Seized property {p.PropertyCode}, access refused.");
            }
            return;
        }
    }

    internal void Poll(Chapter4DockController controller)
    {
        if (controller.Waterfront is not { Inquiry: { Order: { } order } file } dock) return;
        try
        {
            if (dock.Pending != null || dock.Cargo != null || dock.Deposit != null) return;
            if (order.Levy != LevyState.Applied) Assess(controller, file, order);
            bool detained = dock.Day < (long)file.Opened + order.CustodyDays;
            if (order.Levy != LevyState.Due && (HasHolds || order.Title != null || detained && order.Rate > 0))
                Custody(order, detained);
            if (Player.Local is not { IsArrested: false, IsDead: false } player) return;
            if (order.Title is { } title) EnforceTitle(title, player);
        }
        catch (Exception e)
        {
            if (!_warned) _log($"[OC-68] Federal order pending. {e}");
            _warned = true;
        }
    }
}
