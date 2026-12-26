using Il2CppScheduleOne.Employees;
using Il2CppScheduleOne.NPCs;
using Il2CppScheduleOne.ObjectScripts;
using Il2CppScheduleOne.Police;
using Il2CppScheduleOne.UI;
using OrganizedCrime.Model;
using UnityEngine;
using UnityEngine.AI;

namespace OrganizedCrime.Runtime;

// A nearby player's view of an existing case. Only the short report survives
// a load. The shipment ledger already took the loss when the case opened.
internal sealed class FederalRaidScene
{
    private enum Phase { Assemble, Approach, Search, Interview, Reply, Findings, Question, Depart }
    private readonly OcOfficerRosterService _roster;
    private readonly Func<IEnumerable<Employee>> _hires;
    private readonly Action<string> _log;
    private readonly FederalEnforcement _orders;
    private bool _pursuing;
    private float? _pursuitEnded;
    internal void Reset()
    {
        _orders.Reset();
        Clear();
    }
    private readonly List<Agent> _agents = new();
    private FederalRaidSite? _site;
    private Vector3 _entrance;
    private Transform? _fixture;
    private bool _inspected;
    private int _floor;
    private Phase _phase;
    private float _since, _retry;
    private Employee? _employee;
    private string? _statement;
    private Guid _witness;
    private bool _fault;

    internal FederalRaidScene(OcOfficerRosterService roster, Func<IEnumerable<Employee>> hires, Action<string> log)
    {
        _roster = roster;
        _hires = hires;
        _log = log;
        _orders = new(log, hires);
    }

    private sealed class Agent
    {
        internal readonly string Owner;
        internal readonly int Handle;
        internal readonly Vector3 Arrival;
        internal PoliceOfficer? Actor;
        internal Vector3 Goal;

        internal Agent(string owner, int handle, Vector3 arrival)
        {
            Owner = owner;
            Handle = handle;
            Arrival = arrival;
        }

        internal bool Near(float distance) => Actor != null &&
            (Actor.transform.position - Goal).sqrMagnitude <= distance * distance;

        internal void Walk(Vector3 target)
        {
            Goal = target;
            if (Actor != null && Actor.Movement.CanMove && !Near(.65f))
                Actor.Movement.SetDestination(target);
        }
    }

    private void Release(Agent agent)
    {
        // Handles are slot numbers and can be reused by patrols.
        if (_roster.Snapshot().Any(s => s.Handle == agent.Handle && s.OwnerKey == agent.Owner))
            _roster.Release(agent.Handle);
    }

    internal void Clear()
    {
        foreach (var agent in _agents) Release(agent);
        if (_agents.Count > 0) _log($"[OC-68] Raid cleared at {_site?.Notice.Code}.");
        _agents.Clear();
        _pursuing = false;
        _pursuitEnded = null;
        _site = null;
        _employee = null;
        _fixture = null;
        _inspected = false;
        _statement = null;
        _witness = Guid.Empty;
        _phase = Phase.Assemble;
        _retry = 0;
    }

    internal string? Activity(FederalRaidSite? here) =>
        here == null || here != _site || _agents.Count == 0 ? null :
        _pursuing ? "Federal pursuit" : _phase switch
        {
            Phase.Assemble or Phase.Approach => "Federal agents arriving",
            Phase.Search => "Federal search",
            Phase.Interview or Phase.Reply when _employee != null => "Employee interview",
            Phase.Reply or Phase.Findings => "Federal findings",
            Phase.Question => "Agent waiting",
            _ => null
        };

    internal static bool SoloHost =>
        Il2CppFishNet.InstanceFinder.ServerManager?.Clients?.Count == 1 &&
        Il2CppFishNet.InstanceFinder.ClientManager?.Connection?.IsLocalClient == true;

    internal void Poll(Chapter4DockController controller)
    {
        try
        {
            var next = controller.RaidSite;
            if (!SoloHost)
            {
                if (_site != null || _orders.HasHolds) Reset();
                return;
            }
            _orders.Poll(controller);
            if (_site == null && next == null) return;
            var now = Time.time;
            var suspect = S1API.Entities.Player.Local;
            if (_pursuing)
            {
                if (suspect is { IsArrested: false, IsDead: false } &&
                    suspect.CrimeData?.CurrentPursuitLevel is S1API.Law.PursuitLevel.Lethal)
                {
                    _pursuitEnded = null;
                    return;
                }
                // Losing the target starts a native expression transition that
                // still writes the eyelids after this poll. Keep these handles
                // until the transition settles. Save and unload still clear now.
                _pursuitEnded ??= now;
                if (suspect != null && now - _pursuitEnded.Value < 1f) return;
                Clear();
                return;
            }
            if (suspect is not { IsDead: false, IsArrested: false })
            {
                Clear();
                return;
            }
            if (_site != null && _phase == Phase.Depart)
            {
                // A return from a locker can take longer than the interview.
                // Let each officer finish their own walk. A second address
                // takes precedence if the player has already moved on.
                if (next != null && (next.Shipment != _site.Shipment || next.Notice.Code != _site.Notice.Code))
                    Clear();
                else
                {
                    if (now - _since >= 18 || _agents.All(a => a.Near(1.5f)))
                    {
                        if (next == _site && _site.Notice.Visited) PauseVisit();
                        else Clear();
                    }
                    return;
                }
            }
            if (_site != next)
            {
                // An answer or early check-in ends the scene. The written
                // response also works after the visitors have gone.
                if (_site != null && _agents.Count > 0 && next == null &&
                    controller.Waterfront?.Inquiry is { } file && file.Shipment == _site.Shipment &&
                    file.Site(_site.Notice.Code) is { Visited: true } result && ActorsReady())
                {
                    var answer = result.Report?.Interview?.Answer;
                    if (answer == FederalAnswer.Signed)
                        Say(_agents[0].Actor!, "That's all we needed. We're done here.");
                    else if (_employee != null && InRange(_agents[0].Actor!) && answer != null)
                        Say(_employee, answer == FederalAnswer.Backed
                            ? "Thanks for standing up for me." : "You left me on my own back there.");
                    Depart(now);
                    return;
                }
                Clear();
                if (next == null || next.Notice.Report != null && !next.Notice.Visited) return;
                _site = next;
                _since = now;
            }
            if (_site == null || now < _retry) return;
            if (_agents.Count == 0)
            {
                if (!Arrive(_site)) { _retry = now + 5; return; }
                _since = now;
            }
            if (!ActorsReady())
            {
                if (now - _since >= 9 || _phase != Phase.Assemble) PauseVisit();
                return;
            }
            if (Serve(controller)) return;
            Advance(controller, now);
        }
        catch (Exception ex)
        {
            PauseVisit();
            if (!_fault) _log($"[OC-68] Raid paused, entrance check-in remains available. {ex}");
            _fault = true;
        }
    }

    private bool Serve(Chapter4DockController controller)
    {
        if (controller.Waterfront is not { Pressure.CaseActive: true, Inquiry: { Order: { Served: false } order } file } ||
            file.Shipment != _site?.Shipment || S1API.Entities.Player.Local is not { IsDead: false, IsArrested: false } player ||
            Il2CppScheduleOne.PlayerScripts.Player.Local is not { } target || player.CrimeData == null ||
            order.Lethal && string.IsNullOrWhiteSpace(target.PlayerCode)) return false;
        var level = player.CrimeData.CurrentPursuitLevel;
        if (!order.Lethal && level > S1API.Law.PursuitLevel.Arresting) return false;
        var nearest = _agents.Select(a => a.Actor!).OrderBy(a =>
            (a.transform.position - player.Position).sqrMagnitude).First();
        var distance = Vector3.Distance(nearest.transform.position, player.Position);
        if (_phase == Phase.Assemble)
            _log($"[OC-68] Warrant contact at {distance:F1} m, level={level}, code present={!string.IsNullOrWhiteSpace(target.PlayerCode)}.");
        if (distance > (order.Lethal ? 14 : 4.2f))
            return false;
        if (!controller.UpdateOrder(file.Shipment, order, order with { Served = true })) return false;
        if (!order.Lethal)
        {
            Say(nearest, "Federal warrant. You're under arrest.");
            S1API.Law.LawManager.SetWantedLevel(player, S1API.Law.PursuitLevel.Arresting);
            target.Arrest_Server();
            _log($"[OC-68] Federal arrest {file.Shipment}, arrested={player.IsArrested}.");
            Clear();
        }
        else
        {
            _pursuing = true;
            S1API.Law.LawManager.SetWantedLevel(player, S1API.Law.PursuitLevel.Lethal);
            _log($"[OC-68] Federal pursuit {file.Shipment}, level={player.CrimeData.CurrentPursuitLevel}.");
            foreach (var agent in _agents)
            {
                var actor = agent.Actor!;
                Police.OcOfficerNativeLifetime.BindHolsters(actor);
                actor.Awareness.SetAwarenessActive(true);
                actor.BeginFootPursuit(target.PlayerCode);
                actor.PursuitBehaviour.arrestingEnabled = false;
            }
        }
        return true;
    }

    private static NavMeshQueryFilter Officer => new() { agentTypeID = 0, areaMask = NavMesh.AllAreas };

    private static bool Reachable(Vector3 from, Vector3 requested, float radius, out Vector3 point,
        float limit = 10, int mask = NavMesh.AllAreas)
    {
        point = default;
        var filter = new NavMeshQueryFilter { agentTypeID = 0, areaMask = mask };
        if (!NavMesh.SamplePosition(requested, out var hit, radius, filter) ||
            Mathf.Abs(hit.position.y - from.y) > 2.2f) return false;
        var path = new NavMeshPath();
        if (!NavMesh.CalculatePath(from, hit.position, filter, path) ||
            path.status != NavMeshPathStatus.PathComplete) return false;
        float length = 0;
        var last = from;
        foreach (var corner in path.corners)
        {
            length += Vector3.Distance(last, corner);
            last = corner;
        }
        if (length > limit) return false;
        point = hit.position;
        return true;
    }

    private bool Arrive(FederalRaidSite site)
    {
        if (_roster.FederalCapacity == 0 ||
            !NavMesh.SamplePosition(new(site.Door.X, site.Door.Y, site.Door.Z), out var hit, 2.6f, Officer))
            return false;
        _entrance = hit.position;
        _floor = hit.mask;
        // Find a walkable approach, with separate positions for each actor.
        int count = site.Notice.Visited ? 1 : _roster.FederalCapacity;
        for (int i = 0; i < 12 && _agents.Count < count; ++i)
        {
            var direction = Quaternion.Euler(0, 60 + i * 30, 0) * Vector3.forward;
            if (!Reachable(_entrance, _entrance + direction * 7, 1.35f, out var spawn, 9) ||
                _agents.Any(a => (a.Arrival - spawn).sqrMagnitude < 3)) continue;
            var owner = $"federal:{site.Shipment}:{site.Notice.Code}:{_agents.Count}";
            var result = _roster.TryRequest(owner, new(spawn.x, spawn.y, spawn.z, 240 + i * 30), out var handle);
            if (result != OcOfficerRequestStatus.Accepted) break;
            _agents.Add(new(owner, handle, spawn));
        }
        if (_agents.Count == 0) return false;
        _log($"[OC-68] Raid arriving at {site.Notice.Code}, officers={_agents.Count}.");
        return true;
    }

    private bool ActorsReady()
    {
        foreach (var agent in _agents)
        {
            if (!_roster.TryFederalOfficer(agent.Handle, agent.Owner, out var active) ||
                active.Native is not PoliceOfficer actor || actor == null || actor.Movement == null ||
                !actor.Movement.CanMove) return false;
            // These actors belong exclusively to the federal visit. Their
            // native police awareness can otherwise initiate an unrelated
            // body search and fine while the interview is running.
            var awareness = actor.Awareness;
            if (awareness == null || !awareness.transform.IsChildOf(actor.transform)) return false;
            if (agent.Actor == null || awareness.IsAwarenessActive)
                awareness.SetAwarenessActive(false);
            // An offscreen template can have its body animator asleep at
            // spawn. Wake only this officer's own rig near the player.
            var avatar = actor.Avatar;
            if (avatar == null || avatar.Ragdolled) return false;
            var animator = avatar.Animation?._animator;
            if (animator == null || !animator.transform.IsChildOf(actor.transform)) return false;
            if (!animator.enabled) animator.enabled = true;
            if (agent.Actor == null)
            {
                var navigation = actor.Movement._agent;
                if (navigation == null || !navigation.enabled || !navigation.isOnNavMesh) return false;
                agent.Actor = actor;
                // Patrol officers normally exclude property floors. Permit
                // only the entrance surface on this temporary actor.
                navigation.areaMask |= _floor;
                // Initial placement can inherit an old template position.
                if (Vector3.Distance(actor.transform.position, agent.Arrival) > 2)
                    actor.Movement.Warp(agent.Arrival);
            }
            else if (agent.Actor != actor) return false;
        }
        return true;
    }

    private static bool Say(NPC actor, string line)
    {
        var bubble = actor.GetComponentInChildren<WorldspaceDialogueRenderer>(true);
        if (bubble == null) return false;
        bubble.ShowText(line, 3.5f);
        return true;
    }

    private bool Available(Employee? person) =>
        person != null && person.IsActive && !person.Fired && person.gameObject.activeInHierarchy &&
        person.AssignedProperty != null && person.AssignedProperty.IsOwned &&
        person.AssignedProperty.PropertyCode == _site!.Notice.Code &&
        person.Movement != null && person.Movement.CanMove && !person.IsAnyWorkInProgress() &&
        Vector3.Distance(person.transform.position, _entrance) < 11;

    private void Search(string agent, bool repeat)
    {
        var lead = _agents[0];
        foreach (var worker in _hires().Where(Available)
            .OrderBy(e => e.Movement.IsMoving)
            .ThenBy(e => (e.transform.position - _entrance).sqrMagnitude))
        {
            var position = worker.transform.position;
            // Stand beside the witness instead of hiding them from the door.
            var across = Vector3.Cross(Vector3.up, (position - _entrance).normalized);
            var spot = Vector3.MoveTowards(position, _entrance, .75f) - across * 1.65f;
            if (!Reachable(_entrance, spot, 1, out var target, 8, lead.Actor!.Movement._agent.areaMask)) continue;
            _employee = worker;
            lead.Walk(target);
            break;
        }

        var inspector = _agents[^1];
        if (_employee == null || inspector != lead)
        {
            inspector.Walk(SearchPoint(inspector.Actor!.Movement._agent.areaMask));
        }
        Say(lead.Actor!, repeat ? $"{agent}. We meet again." : $"{agent}, Federal Bureau. I'm here about Vince.");
        _log($"[OC-68] Searching {_site!.Notice.Code}, interview candidate={_employee != null}, storage={_fixture != null}.");
    }

    // Look for a real fixture and approach its outside edge. This observes
    // the furniture only. No containers, slots or item data are opened.
    private Vector3 SearchPoint(int mask)
    {
        foreach (var property in Il2CppScheduleOne.Property.Property.OwnedProperties)
        {
            if (property == null || !property.IsOwned || property.PropertyCode != _site!.Notice.Code ||
                property.BuildableItems == null) continue;
            var fixtures = new List<Transform>();
            foreach (var item in property.BuildableItems)
            {
                if (item == null || !item.gameObject.activeInHierarchy || item.ParentProperty != property ||
                    Vector3.Distance(item.transform.position, _entrance) > 13) continue;
                // Employee lockers count as furniture, but the game's beds
                // also present a storage component and are never a target.
                if ((item.TryCast<PlaceableStorageEntity>() != null || item.TryCast<SurfaceStorageEntity>() != null) &&
                    item.gameObject.GetComponentInChildren<Bed>(true) == null) fixtures.Add(item.transform);
            }
            foreach (var fixture in fixtures.OrderBy(f => (f.position - _entrance).sqrMagnitude).Take(6))
            {
                var spot = Vector3.MoveTowards(fixture.position, _entrance, 1.25f);
                if (!Reachable(_entrance, spot, 1.4f, out var target, 12, mask) ||
                    Vector3.Distance(target, fixture.position) > 2.35f) continue;
                _fixture = fixture;
                return target;
            }
        }

        // A new or empty property can still have its entrance inspected.
        var inward = ((_employee == null ? _agents[^1].Arrival : _employee.transform.position) - _entrance).normalized;
        foreach (int angle in new[] { 40, -40, 0, 90, -90, 180 })
        {
            var offset = Quaternion.Euler(0, angle, 0) * inward * 3.5f;
            if (Reachable(_entrance, _entrance + offset, 1.3f, out var target, 5, mask) &&
                Vector3.Distance(target, _entrance) > 2.2f) return target;
        }
        return _entrance;
    }

    private bool InRange(PoliceOfficer officer) => Available(_employee) &&
        Vector3.Distance(officer.transform.position, _employee!.transform.position) < 3.1f;

    private void Advance(Chapter4DockController controller, float now)
    {
        var elapsed = now - _since;
        var lead = _agents[0];
        var officer = lead.Actor!;
        var inspector = _agents[^1];
        var file = controller.Waterfront?.Inquiry;
        bool firstAddress = file?.First?.Code == _site!.Notice.Code;
        string agentName = file?.Agent(_site!.Notice) ?? "Federal Bureau";
        if (_phase is Phase.Search or Phase.Interview or Phase.Reply && !_inspected &&
            _fixture != null && inspector.Near(1.1f) &&
            Vector3.Distance(inspector.Actor!.transform.position, _fixture.position) <= 2.8f)
        {
            inspector.Actor.Movement.FacePoint(_fixture.position, .5f);
            _inspected = true;
            _log("[OC-68] Agent inspecting storage on site.");
        }
        switch (_phase)
        {
            case Phase.Assemble:
                // Leave the check-in point free for the player. On a narrow
                // landing a direct goal at the door blocks their view.
                foreach (var agent in _agents)
                {
                    var side = Vector3.MoveTowards(_entrance, agent.Arrival, agent == lead ? 1.85f : 2.7f);
                    agent.Walk(Reachable(_entrance, side, .85f, out var target, 4,
                        agent.Actor!.Movement._agent.areaMask) ? target : _entrance);
                }
                _phase = Phase.Approach;
                break;
            case Phase.Approach:
                if (!lead.Near(1.2f))
                {
                    if (elapsed > 14) { PauseVisit(); return; }
                    if (!officer.Movement.IsMoving) lead.Walk(lead.Goal);
                    return;
                }
                if (_site!.Notice.Visited)
                {
                    officer.Movement.FacePoint(_entrance, .5f);
                    Say(officer, $"{agentName}. Back for your statement about Vince.");
                    _log($"[OC-68] Follow-up at {_site.Notice.Code}.");
                    _phase = Phase.Question;
                    break;
                }
                Search(agentName, file?.PreviousCases > 0);
                if (_employee == null && _agents.Count > 1)
                    officer.Movement.FacePoint(_entrance, .5f);
                _phase = Phase.Search;
                break;
            case Phase.Search:
                if (elapsed < 4) return;
                if (_employee != null && InRange(officer) && Say(officer, firstAddress
                    ? "When did you last see Vince?" : "Who took over Vince's desk?"))
                {
                    officer.Movement.FacePoint(_employee.transform.position, .4f);
                    if (!_employee.Movement.IsMoving) _employee.Movement.FacePoint(officer.transform.position, .4f);
                    _phase = Phase.Interview;
                    break;
                }
                if (Available(_employee) && elapsed < 10) return;
                Say(officer, firstAddress ? "Vince's name is still on the paperwork." : "No statement today. Check the paperwork.");
                _phase = Phase.Reply;
                break;
            case Phase.Interview:
                if (elapsed < 3.6f) return;
                if (InRange(officer) && Say(_employee!, firstAddress
                    ? "His last shift. He said he'd be back in the morning."
                    : "The family sent someone. Vince never came back."))
                {
                    _statement = _employee!.FirstName;
                    Guid.TryParse(_employee.GUID.ToString(), out _witness);
                    if (!new FederalRaidReport(_statement).Valid) _statement = "a worker";
                    _log("[OC-68] Employee answered on site.");
                }
                _phase = Phase.Reply;
                break;
            case Phase.Reply:
                if (elapsed < 4 || _fixture != null && !_inspected && elapsed < 8) return;
                Say(inspector.Actor!, _inspected ? "Storage checked. Nothing else to take." :
                    "Search complete. The shipment is on file.");
                _phase = Phase.Findings;
                break;
            case Phase.Findings:
                if (elapsed < 3.6f) return;
                var report = new FederalRaidReport(_statement, _inspected,
                    _witness == Guid.Empty ? null : new(_witness));
                bool filed = controller.FileRaid(_site!, report);
                _log($"[OC-68] Raid report {_site!.Notice.Code} filed={filed} interview={_statement != null}.");
                if (filed && report.Interview is { } question &&
                    controller.Waterfront?.Inquiry?.Interviewed(question.Employee) == false)
                {
                    _site = _site with { Notice = _site.Notice with { Report = report } };
                    Say(officer, "Your turn. Who answers for that shift?");
                    _phase = Phase.Question;
                    break;
                }
                Depart(now);
                break;
            case Phase.Question:
                // The question is in the save. Never hold patrol slots indefinitely.
                if (elapsed < 30) return;
                Depart(now);
                break;
        }
        _since = now;
    }

    private void Depart(float now)
    {
        foreach (var agent in _agents) agent.Walk(agent.Arrival);
        _phase = Phase.Depart;
        _since = now;
    }

    private void PauseVisit()
    {
        var current = _site;
        Clear();
        _site = current;
        _retry = float.PositiveInfinity;
    }
}
