using OrganizedCrime.Core.Multiplayer;
using OrganizedCrime.Model;
using UnityEngine;
using UnityEngine.AI;
using Object = UnityEngine.Object;

namespace OrganizedCrime.Runtime;

// A projection of the authenticated session. No property registration, world
// saves or changes to the original Small Warehouse and its colliders.
internal sealed partial class Chapter4Waterfront : IChapter4Waterfront
{
    private readonly Action<string> _log;
    private readonly Func<bool> _host;
    private GameObject? _landing;
    private Pier? _pier;
    private OfficeCanvas.Monitor? _monitor;

    public void PrepareFamilyScreen() => (_monitor ??= new()).LightScreen(true, _log);

    internal Chapter4Waterfront(Action<string> log, Func<bool> host)
    {
        _log = log;
        _host = host;
    }

    // Physics resumes before the story store is ready. Catch only a player
    // loading over the measured site, without moving them or reading a save.
    public void PrepareLanding(Chapter4Site? site)
    {
        if (site is not { NeedsLanding: true } || !_host())
        {
            ClearLanding();
            return;
        }
        if (_landing != null || _pier != null) return;
        _landing = new GameObject("OC_DockLanding");
        _landing.transform.position = new Vector3(site.Player.X, -4.115f, site.Player.Z);
        _landing.AddComponent<BoxCollider>().size = new Vector3(3, .45f, 3);
        _log("[OC-208] Supporting player over pier during load.");
    }

    private void ClearLanding()
    {
        if (_landing == null) return;
        _landing.SetActive(false);
        Object.Destroy(_landing);
        _landing = null;
    }

    public bool Update(Chapter4Dock dock, float delta)
    {
        PresentPier(Chapter4DockHost.View(dock), delta, guest: false);
        return _pier!.Load(dock, delta);
    }

    internal void PresentGuest(OcPierView pier, float delta) => PresentPier(pier, delta, guest: true);

    private void PresentPier(OcPierView view, float delta, bool guest)
    {
        int level = view.Level;
        if (_pier?.Level != level || _pier.ContainerFailure)
        {
            var next = new Pier(Chapter4PierPlan.For(level), _log, useContainers: _pier?.Level != level);
            try { next.Build(guest); }
            catch { next.Dispose(); throw; }
            _pier?.Dispose();
            _pier = next;
            next.Open(guest);
            (_monitor ??= new()).LightScreen(false, _log);
            _log($"[OC-208] Shared Dock props at level {level} · {next.Props}.");
            ClearLanding();
            _log($"[OC-208] Waterfront opened at level {level}.");
        }
        _pier.Sail(view, delta);
        _pier.Present(delta);
    }

    public void Dispose()
    {
        ClearLanding();
        _monitor?.Dispose();
        _monitor = null;
        _pier?.Dispose();
        _pier = null;
    }

    internal static bool AtFamilyComputer(Vector3 player) => Pier.AtFamilyComputer(player);

    private sealed partial class Pier : IDisposable
    {
        private const float Floor = -3.89f;
        private const int Employee = -1923039037;
        private const int Steel = 0x293940, Deck = 0x696967, Cream = 0xe4dcca, Gold = 0xbfa254,
            Blue = 0x466573, Rubber = 0x1c2328;
        private readonly Chapter4PierPlan _plan;
        private readonly GameObject _root = new("OC_Dock");
        private readonly Dictionary<int, Material> _paint = new();
        private readonly Il2CppSystem.Collections.Generic.List<NavMeshBuildSource> _sources = new();
        private NavMeshData? _mesh;
        private NavMeshDataInstance _surface;
        private NavMeshLinkInstance _link;
        private readonly List<GameObject> _cargo = new();
        private GameObject _ship = null!;
        private Vector3 _mooring;
        private float _travel = -1;
        private int _loaded = -1;
        private GameObject? _hoist;
        private Transform? _boom;
        private readonly Transform[] _cables = new Transform[2];
        private Transform? _spreader;
        private readonly List<Vector3> _stowage = new();
        private int _settled, _visible;
        private float _lift;
        private readonly List<GameObject> _stock = new();
        private int _stored = -1;

        internal int Level => _plan.Level;

        private readonly Action<string> _log;

        internal Pier(Chapter4PierPlan plan, Action<string> log, bool useContainers)
        {
            _log = log;
            _plan = plan;
            var map = GameObject.Find("/Map")?.transform;
            if (useContainers) FindContainers(map);
            _post = new(map, Town + "Region_Downtown/Gas Station/gas station/Bodyshop/Bollard_Yellow (2)", "bollard");
            _desk = DeskModel(map);
            _computer = ComputerModel(map);
            _carton = new(map, Town + "Region_Downtown/Gas Station/gas station/Interior/2.0x0.5_storagerack (1)/LargeBox/largebox", "Box", "Tape");
            _pallet = new(map, Town + "Region_Downtown/GroceryStore/Pallet/pallet",
                "BaseBoards", "Blocks", "Midboards", "SupportBoards", "Topboards");
            _crate = new(map, Town + "Region_Westville/Construction Site/Wood Crate Prop (1)/wood crate", "Cube");
            _drum = new(map, Town + "Region_Docks/Dark Market Area/Docks Warehouse/Interior/Liquid Drum Prop/liquid drum", "LiquidDrum_LOD0");
            _root.SetActive(false);
        }

        private readonly Dictionary<int, Texture2D> _surfaces = new();
        private readonly List<Texture2D> _textures = new();

        private Material Paint(int rgb)
        {
            if (_paint.TryGetValue(rgb, out var existing)) return existing;
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if (shader == null) throw new InvalidOperationException("Dock shader unavailable");
            var mat = new Material(shader);
            _paint.Add(rgb, mat);
            static float Channel(int value) => (value & 255) / 300f + .012f;
            var color = new Color(Channel(rgb >> 16), Channel(rgb >> 8), Channel(rgb));
            mat.SetColor(mat.HasProperty("_BaseColor") ? "_BaseColor" : "_Color", color);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", .09f);
            if (_surfaces.TryGetValue(rgb, out var texture))
                mat.SetTexture(mat.HasProperty("_BaseMap") ? "_BaseMap" : "_MainTex", texture);
            return mat;
        }

        // Local heights are measured from the walking surface or ship waterline.
        private GameObject Box(string name, float x, float h, float z, float width, float height, float depth,
            int rgb, bool solid = false, GameObject? parent = null, bool proxy = false)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.transform.SetParent((parent ?? _root).transform, false);
            box.name = name;
            box.transform.localPosition = new Vector3(x, h, z);
            box.transform.localScale = new Vector3(width, height, depth);
            box.GetComponent<BoxCollider>().enabled = solid;
            if (proxy) box.GetComponent<Renderer>().enabled = false;
            else box.GetComponent<Renderer>().sharedMaterial = Paint(rgb);
            if (solid)
            {
                var pad = h > 0 ? .8f : 0;
                _sources.Add(new NavMeshBuildSource
                {
                    shape = NavMeshBuildSourceShape.Box,
                    transform = Matrix4x4.TRS(new Vector3(x, Floor + h, z), Quaternion.identity, Vector3.one),
                    size = new Vector3(width + pad, height, depth + pad),
                    area = 0
                });
            }
            return box;
        }

        // Mesh library exported by tools/Art/dock_kit.py. Share meshes across
        // the whole pier. Native objects are scoped to this scene generation.
        private readonly Dictionary<string, List<(Mesh Mesh, int Color)>> _models = new();

        private void ReadModels()
        {
            using var source = typeof(Chapter4Waterfront).Assembly.GetManifestResourceStream("DockKit.gz")
                ?? throw new InvalidOperationException("Missing DockKit.gz");
            using var compressed = new System.IO.Compression.GZipStream(source, System.IO.Compression.CompressionMode.Decompress);
            using var reader = new BinaryReader(compressed);
            if (reader.ReadInt32() != 0x324b4344) throw new InvalidDataException("Unsupported Dock kit");
            int surfaces = reader.ReadInt32();
            for (int i = 0; i < surfaces; i++)
            {
                int size = reader.ReadInt32();
                int tints = reader.ReadInt32();
                var texture = new Texture2D(size, size, TextureFormat.RGB24, true);
                _textures.Add(texture);
                for (int j = 0; j < tints; j++) _surfaces.Add(reader.ReadInt32(), texture);
                // Single-channel masks share a texture across paint colours.
                var mask = reader.ReadBytes(size * size);
                var pixels = new Color32[mask.Length];
                for (int p = 0; p < mask.Length; p++)
                    pixels[p] = new Color32(mask[p], mask[p], mask[p], 255);
                texture.SetPixels32(pixels);
                texture.Apply(true, true);
            }
            int count = reader.ReadInt32();
            for (int i = 0; i < count; ++i)
            {
                var key = reader.ReadString();
                var parts = new List<(Mesh, int)>();
                _models.Add(key, parts);
                int groups = reader.ReadInt32();
                for (int j = 0; j < groups; ++j)
                {
                    var rgb = reader.ReadInt32();
                    int n = reader.ReadInt32();
                    var vertices = new Vector3[n];
                    var uv = new Vector2[n];
                    var indices = new int[n];
                    for (int k = 0; k < n; ++k)
                    {
                        vertices[k] = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
                        uv[k] = new Vector2(reader.ReadSingle(), reader.ReadSingle());
                        indices[k] = k;
                    }
                    var mesh = new Mesh { name = key };
                    parts.Add((mesh, rgb));
                    mesh.vertices = vertices;
                    mesh.uv = uv;
                    mesh.triangles = indices;
                    mesh.RecalculateNormals();
                    mesh.RecalculateBounds();
                }
            }
        }

        private GameObject ModelPart(string key, Vector3 at, GameObject? parent = null)
        {
            var group = new GameObject(key);
            group.transform.SetParent((parent ?? _root).transform, false);
            group.transform.localPosition = at;
            foreach (var part in _models[key])
            {
                var detail = new GameObject("Detail");
                detail.transform.SetParent(group.transform, false);
                detail.AddComponent<MeshFilter>().sharedMesh = part.Mesh;
                detail.AddComponent<MeshRenderer>().sharedMaterial = Paint(part.Color);
            }
            return group;
        }

        // Resolve only the visual parts of known standalone props. The original scene
        // owns the shared resources. A missing or batched part omits the whole prop.
        private sealed class Visual
        {
            private readonly List<MeshRenderer> _parts = new();
            private Vector3 _center;

            internal bool Available => _parts.Count != 0;

            private static string ExpectedMesh(string part) => part switch
            {
                "Draw (1)" or "Draw (2)" => "Draw",
                "SmallPost" => "Post.007",
                "bollard" => "Bollard",
                _ => part
            };

            internal Visual(Transform? map, string path, params string[] parts)
            {
                try
                {
                    if (map == null) return;
                    var source = map.Find(path);
                    if (source == null) return;
                    var bounds = new Bounds();
                    foreach (var name in parts)
                    {
                        var child = source.Find(name);
                        var renderer = child == null ? null : child.GetComponent<MeshRenderer>();
                        var filter = child == null ? null : child.GetComponent<MeshFilter>();
                        if (renderer == null || renderer.isPartOfStaticBatch || filter == null ||
                            filter.sharedMesh == null || filter.sharedMesh.name != ExpectedMesh(name) ||
                            renderer.sharedMaterials.Length < filter.sharedMesh.subMeshCount ||
                            renderer.bounds.size.magnitude > (name == "Pole" ? 7 : 4))
                        {
                            _parts.Clear();
                            return;
                        }
                        if (_parts.Count == 0) bounds = renderer.bounds;
                        else bounds.Encapsulate(renderer.bounds);
                        _parts.Add(renderer);
                    }
                    _center = bounds.center;
                    if (parts[0] == "Pole")
                    {
                        var pole = _parts[0].bounds;
                        _center = pole.center - Vector3.up * pole.extents.y;
                    }
                }
                catch { _parts.Clear(); }
            }

            internal GameObject? Place(GameObject parent, string name, Vector3 center, float scale = 1, float yaw = 0)
            {
                if (!Available) return null;
                var group = new GameObject(name);
                group.transform.SetParent(parent.transform, false);
                group.transform.localPosition = center;
                group.transform.localScale = Vector3.one * scale;
                group.transform.localRotation = Quaternion.Euler(0, yaw, 0);
                try
                {
                    foreach (var source in _parts)
                    {
                        var detail = new GameObject(source.name);
                        var t = detail.transform;
                        t.SetParent(group.transform, false);
                        t.localPosition = source.transform.position - _center;
                        t.localRotation = source.transform.rotation;
                        t.localScale = source.transform.lossyScale;
                        detail.AddComponent<MeshFilter>().sharedMesh = source.GetComponent<MeshFilter>().sharedMesh;
                        detail.AddComponent<MeshRenderer>().sharedMaterials = source.sharedMaterials;
                    }
                    return group;
                }
                catch
                {
                    Object.Destroy(group);
                    _parts.Clear();
                    return null;
                }
            }
        }

        private const string Town = "Hyland Point/";

        private static Visual DeskModel(Transform? map) =>
            new(map, Town + "Region_Docks/Barbershop/barbershop", "Desk");

        private static Visual ComputerModel(Transform? map) =>
            new(map, "SpecialCustomerCamps/BusinessmenCamp/Container/Props/Gazebo/Plastic Table/OldComputer/oldcomputer (1)",
                "Computer", "Keyboard", "MousePad", "Mouse");

        // This room is rebuilt on entry. Parent the entire terminal to its
        // current root so it cannot survive the HQ's save/scene teardown.
        internal static bool AtFamilyComputer(Vector3 player)
        {
            var room = GameObject.Find("/" + SyndicateHqContract.RootName);
            if (room == null || (room.transform.position - player).sqrMagnitude > 100) return false;
            const string name = "Family terminal";
            var at = new Vector3(.72f, 0, 4.11f);
            var existing = room.transform.Find(name);
            if (existing == null)
            {
                var map = GameObject.Find("/Map")?.transform;
                var desk = DeskModel(map);
                var pc = ComputerModel(map);
                var group = new GameObject(name);
                group.transform.SetParent(room.transform, false);
                group.transform.localPosition = at;
                if (desk.Place(group, "Desk", new(0, .525f, 0), 1, 90) == null ||
                    pc.Place(group, "Family computer", new(0, 1.245f, 0), .75f, 200) == null)
                {
                    group.SetActive(false);
                    return false;
                }
                var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
                block.name = "Desk boundary";
                block.transform.SetParent(group.transform, false);
                block.transform.localPosition = new(0, .525f, 0);
                block.transform.localScale = new(1.77f, 1.05f, .75f);
                block.GetComponent<Renderer>().enabled = false;
            }
            else if (!existing.gameObject.activeInHierarchy) return false;
            var delta = player - room.transform.position - at;
            return delta.y is > 0 and < 2.4f && delta.z < .35f && Math.Abs(delta.x) < 1.18f &&
                delta.x * delta.x + delta.z * delta.z <= 4.41f;
        }
        private readonly Visual _carton, _pallet, _crate, _drum, _desk, _computer;

        internal string Props => string.Join(", ", new[]
        {
            (_carton, "carton"), (_pallet, "pallet"), (_crate, "crate"),
            (_drum, "drum"), (_desk, "desk"), (_computer, "computer")
        }.Where(p => p.Item1.Available).Select(p => p.Item2));

        private GameObject? _carry, _parcel;
        private Camera? _carryingView;
        private GameObject? _guide;
        private readonly List<Vector3> _path = new();
        private float _breath;

        private void LoadingBay()
        {
            float x = _plan.West + 1.8f;
            LoadingMarks(x);
            _carry = _carton.Place(_root, "Freight", Vector3.zero, .56f);
            _carry?.SetActive(false);
            _parcel = _carton.Place(_root, "Parcel", Vector3.zero, .53f);
            _parcel?.SetActive(false);
        }

        private bool Route()
        {
            var query = new NavMeshQueryFilter { agentTypeID = Employee, areaMask = NavMesh.AllAreas };
            var from = new Vector3(-39.6f, Floor, 184.65f);
            var to = new Vector3(_plan.West + 1.8f, Floor, 201);
            var path = new NavMeshPath();
            if (!NavMesh.CalculatePath(from, to, query, path) || path.status != NavMeshPathStatus.PathComplete)
                return false;
            _path.AddRange(path.corners);
            if (_path.Count > 1) return true;
            _path.Clear();
            return false;
        }

        private void Guide()
        {
            if (_path.Count == 0 && !Route()) return;
            _guide = new GameObject("Delivery line");
            _guide.transform.SetParent(_root.transform, false);
            var start = new Vector3(-38.25f, Floor, 178);
            if (_shutter != null) OfficeRoute(_guide, start);
            foreach (var end in _path)
            {
                var delta = end - start;
                int count = (int)(delta.magnitude / 1.25f);
                for (int i = 0; i < count; ++i)
                {
                    var at = start + delta * ((i + .5f) / count);
                    Arrow(_guide, at, delta);
                }
                start = end;
            }
        }

        internal bool Load(Chapter4Dock dock, float dt)
        {
            var carrying = dock.Delivery == Chapter4Delivery.Player;
            if (carrying && _guide == null) Guide();
            if (_guide != null && _guide.activeSelf != carrying) _guide.SetActive(carrying);
            var camera = carrying && _carry != null ? Camera.main : null;
            if (_carry != null && _carry.activeSelf != (camera != null)) _carry.SetActive(camera != null);
            if (_carry != null && camera != _carryingView)
            {
                _carryingView = camera;
                _carry.transform.SetParent(camera != null ? camera.transform : _root.transform, false);
                _carry.transform.localPosition = new Vector3(.23f, -.255f, .66f);
            }

            dt = Math.Clamp(dt, 0, .1f);
            _breath = (_breath + dt * 2.6f) % MathF.Tau;
            if (camera != null && _carry != null)
            {
                _carry.transform.localPosition = new Vector3(.19f, -.425f + MathF.Sin(_breath) * .006f, .59f);
                _carry.transform.localRotation = Quaternion.Euler(-6, -9, 1.2f * MathF.Sin(_breath));
            }
            try { return Work(dock, dt); }
            catch (Exception ex)
            {
                if (!_held) _log($"[OC-208] Dock shift paused ({ex.GetType().Name}). Recall remains available.");
                _held = true;
                PutDown();
                _retry = 2;
                return false;
            }
        }

        private Il2CppScheduleOne.Employees.Employee? _worker;
        private readonly List<NavMeshAgent> _crossing = new();
        private float _nextCrossing;
        private Guid _id;
        private Vector3 _home, _goal;
        private bool _loadedParcel, _held;
        private float _retry;

        // A save can restore a returning employee already on the pier, even
        // after a shift ends. Only handle a native hire crossing this exact link.
        private void Crossing(float dt)
        {
            RestoreTraversal(false);
            _nextCrossing -= dt;
            if (_nextCrossing > 0) return;
            _nextCrossing = .4f;
            static bool OnLink(Vector3 at, float z) => Math.Abs(at.z - z) < .65f &&
                Math.Abs(at.x + 37.2f) < 1.6f && Math.Abs(at.y - Floor) < .6f;
            foreach (var e in Chapter4DockWorld.Hires())
            {
                var at = e.transform.position;
                if (at.x is < -41 or > -34 || at.z is < 175 or > 182) continue;
                var agent = e.GetComponentInChildren<NavMeshAgent>();
                if (agent == null || !agent.isOnNavMesh || !agent.isOnOffMeshLink || agent.autoTraverseOffMeshLink) continue;
                var data = agent.currentOffMeshLinkData;
                if (!(OnLink(data.startPos, 177) && OnLink(data.endPos, 179.5f) ||
                      OnLink(data.startPos, 179.5f) && OnLink(data.endPos, 177))) continue;
                agent.autoTraverseOffMeshLink = true;
                _crossing.Add(agent);
            }
        }

        private void RestoreTraversal(bool closing)
        {
            for (int i = _crossing.Count - 1; i >= 0; --i)
            {
                var agent = _crossing[i];
                if (agent != null)
                {
                    if (!closing && agent.isOnNavMesh && agent.isOnOffMeshLink) continue;
                    agent.autoTraverseOffMeshLink = false;
                }
                _crossing.RemoveAt(i);
            }
        }

        private const string CarryPose = "Hold_RightHandOpen";
        private Animator? _pose;

        private void PutDown()
        {
            if (_parcel != null) _parcel.SetActive(false);
            var animator = _pose;
            _pose = null;
            if (animator != null) animator.SetBool(CarryPose, false);
        }

        private void Carry()
        {
            if (_parcel == null || _worker == null) return;
            var avatar = _worker.Avatar;
            if (avatar == null || avatar.RightHandAlignmentPoint == null || avatar.CurrentEquippable != null)
            {
                PutDown();
                return;
            }
            var animator = avatar.Animation?._animator;
            if (animator != _pose) PutDown();
            if (animator == null || !animator.isActiveAndEnabled)
            {
                PutDown();
                return;
            }
            if (_pose == null)
            {
                if (animator.GetBool(CarryPose)) return;
                animator.SetBool(CarryPose, true);
                _pose = animator;
            }
            _parcel.transform.position = avatar.RightHandAlignmentPoint.position + Vector3.up * .105f;
            _parcel.transform.rotation = _worker.transform.rotation;
            if (!_parcel.activeSelf) _parcel.SetActive(true);
        }

        private bool Work(Chapter4Dock dock, float dt)
        {
            Crossing(dt);
            var id = dock.Delivery == Chapter4Delivery.Crew && dock.Accounts.LoaderReady
                ? dock.Accounts.Crew?.At(dock.Accounts.LoaderSlot) ?? Guid.Empty : Guid.Empty;
            if (id != _id)
            {
                _loadedParcel = false;
                PutDown();
                if (_worker != null && !_worker.Fired && _worker.Movement.CanMove && !_worker.IsAnyWorkInProgress() &&
                    (_worker.Movement.CurrentDestination - _goal).sqrMagnitude < 1)
                    _worker.SetDestination(_home, false);
                _worker = null;
                _id = id;
                _retry = 0;
            }
            if (id == Guid.Empty) return false;
            _retry -= dt;
            if (_worker == null)
            {
                if (_retry > 0) return false;
                _retry = 2;
                _worker = Chapter4DockWorld.Handler(id);
                if (_worker == null) return false;
                _home = _worker.transform.position;
                if (_home.z > 176 && _home.x is > -66 and < -26)
                    _home = new Vector3(-39, -4, 175);
                _retry = 0;
                _goal = default;
                _held = false;
                _log("[OC-208] Dock shift started.");
            }

            var actor = _worker.transform;
            var target = _loadedParcel ? new Vector3(_plan.West + 1.8f, Floor, 201)
                                       : new Vector3(-39.6f, Floor, 184.65f);
            if (_loadedParcel && _parcel != null)
            {
                // A culled avatar or changed animation rig must never hold freight.
                try { Carry(); }
                catch (Exception ex)
                {
                    PutDown();
                    _parcel = null;
                    _log($"[OC-208] Skipping carton visual ({ex.GetType().Name}).");
                }
            }
            bool reached = (actor.position - target).sqrMagnitude < 1.21f;
            if (_retry > 0 && !reached) return false;
            if (Chapter4DockWorld.Hold(_worker) != null) return false;
            if (!reached)
            {
                _retry = 1;
                if (_goal != target || !_worker.Movement.IsMoving ||
                    (_worker.Movement.CurrentDestination - target).sqrMagnitude > 1)
                {
                    _worker.SetDestination(target, false);
                    _goal = target;
                }
                return false;
            }
            _loadedParcel = !_loadedParcel;
            _retry = 0;
            if (!_loadedParcel) PutDown();
            _log(_loadedParcel ? "[OC-208] Dock shift picked up freight." : "[OC-208] Dock shift reached berth.");
            return !_loadedParcel;
        }

        internal void Build(bool guest)
        {
            _root.transform.position = new Vector3(0, Floor, 0);
            float w = _plan.West, e = _plan.East, end = _plan.End;
            float x = (e + w) / 2, z = (186 + end) / 2;
            ReadModels();
            ModelPart("bridge", new Vector3(-39, 0, 182));
            Box("Approach", -39, -.225f, 182, 6, .45f, 8, Deck, true, proxy: true);
            Box("Apron", x, -.225f, z, e - w, .45f, end - 186, Deck, true, proxy: true);
            Rail(-41.9f, 182, .12f, 8);
            Rail(-36.1f, 182, .12f, 8);
            Rail(x, end - .1f, e - w, .16f);
            Rail(e - .1f, z, .16f, end - 186);
            if (w < -43) Rail((w - 42) / 2, 186.1f, -42 - w, .16f);
            if (e > -35) Rail((e - 36) / 2, 186.1f, e + 36, .16f);
            Box("Quay", w, -.75f, z, .45f, 1.45f, end - 186, Steel);
            Box("Safety stripe", w + .64f, .01f, z, .17f, .02f, end - 186, Gold);
            Box("Berth edge", w + .1f, .14f, z, .24f, .28f, end - 186, Steel, true);
            for (float at = 187; at < end; at += 4)
            {
                Box("Fender", w - .3f, -1, at, .6f, 2.4f, .75f, Rubber);
                Box("Bollard", w, .31f, at, .44f, .62f, .44f, Gold, true, proxy: true);
                ModelPart("bollard", new Vector3(w, 0, at));
            }
            ModelPart("apron" + (Level == 4 ? 3 : Level), new Vector3(x, 0, z));
            LoadingBay();
            var map = GameObject.Find("/Map")?.transform;
            if (map != null)
            {
                try { Office(map); }
                catch (Exception ex) { _log($"[OC-208] Office fittings incomplete ({ex})."); }
            }
            if (Level >= 2) Pallets(e - 1.7f, 191.5f, false);
            if (Level == 2) Stack(-35.85f, 201.6f, 1);
            if (Level is 3 or 4) Stack(-35, 208.5f, Level - 2, true);
            if (Level >= 3) Shed("Freight", -39, 200, 12, 10, 5.35f, 3.91f);
            if (Level >= 5)
            {
                Shed("Service", -53, 191.5f, 10, 7, 5.24f, 3.48f);
                Pallets(-32.6f, 188.55f, true);
                Pallets(-59.42f, 192.3f, false);
                Stack(-30.05f, 199.25f, Level - 4);
                Crane(map);
            }
            if (Level >= 6)
            {
                Shed("Terminal", -45, 215.5f, 20, 9, 6.45f, 4.15f);
                if (_containers.Count != 0) Stack(-30.05f, 205.86f, 1);
                else
                {
                    Pallets(-31, 205, true);
                    Pallets(-31, 207, false);
                }
                Pallets(-57, 216, true);
            }
            Vessel();
            try { Lighting(map); }
            catch (Exception ex) { _log($"[OC-208] Some Dock light fixtures unavailable ({ex})."); }
            _log($"[OC-208] {_lights.Count} lamps, {_containers.Count} container finishes, {_yard.Count} in yard.");
            if (guest) return; // Only the host routes employees.
            _mesh = NavMeshBuilder.BuildNavMeshData(NavMesh.GetSettingsByID(Employee), _sources,
                new Bounds(new Vector3(-45, 0, 200), new Vector3(48, 22, 52)), Vector3.zero, Quaternion.identity);
            if (_mesh == null) throw new InvalidOperationException("Dock surface unavailable");
        }

        private void Rail(float x, float z, float width, float depth)
        {
            Box("Railing", x, .45f, z, width, .9f, depth, Steel, true, proxy: true);
        }

        private void Pallets(float x, float z, bool drums, float bottom = 0)
        {
            var count = drums ? 1 : 5;
            if (!_pallet.Available) return;
            for (int i = 0; i < count; i++)
                if (_pallet.Place(_root, "Pallet", new Vector3(x, bottom + .1f + i * .2f, z)) == null) return;
            float height = count * .2f;
            if (drums && _drum.Available)
            {
                for (int i = 0; i < 4; i++)
                    _drum.Place(_root, "Drum", new Vector3(x + i % 2 * .64f - .32f, bottom + .65f, z + i / 2 * .64f - .32f));
                height += .9f;
            }
            Box("Pallets", x, bottom + height / 2, z, 1.65f, height, 1.65f, Steel, true, proxy: true);
        }

        private void Shed(string name, float x, float z, float width, float depth, float h, float opening)
        {
            ModelPart(name, new Vector3(x, 0, z));
            Box(name, x, h, z, width + .6f, .3f, depth + .6f, Steel, true, proxy: true);
            foreach (int s in new[] { -1, 1 })
            {
                float side = x + (width / 2 - .1f) * s, end = z + (depth / 2 - .1f) * s;
                Box("Cladding", side, h / 2, z, .2f, h, depth, Steel, true, proxy: true);
                Box("Lintel", x, (opening + h) / 2, end, width, h - opening, .24f, Steel, true, proxy: true);
                foreach (int t in new[] { -1, 1 })
                {
                    float span = (width - 5) / 2;
                    Box("Front", x + (2.5f + span / 2) * t, h / 2, end, span, h, .2f, Steel, true, proxy: true);
                    Box("Door post", x + 2.52f * t, 1, end, .24f, 2, .42f, Steel, true, proxy: true);
                }
                Box("Storage", side - s * 1.52f, 1.32f, z, 2.5f, 2.64f, depth - 3, Steel, true, proxy: true);
                if (name == "Freight")
                    for (int i = -1; i <= 1; ++i)
                    {
                        var rack = new Vector3(side - s * 1.62f, .7f, z + i * 2.18f);
                        var crate = _crate.Place(_root, "Stored freight", rack);
                        if (crate != null) _stock.Add(crate);
                        var carton = _carton.Place(_root, "Stored carton", rack + Vector3.up * .93f);
                        if (carton != null) _stock.Add(carton);
                    }
            }
        }

        private void Crane(Transform? map)
        {
            Foundation(map);
            Box("Tower", -60.5f, 6, 208.5f, 1.5f, 9, 1.5f, Gold, true, proxy: true);
            ModelPart("crane", new Vector3(-60.5f, 0, 208.5f));
            var boom = new GameObject("Crane turntable");
            _boom = boom.transform;
            _boom.SetParent(_root.transform, false);
            _boom.localPosition = new Vector3(-60.5f, 0, 208.5f);
            ModelPart("jib", new Vector3(-4, 10, 0), boom);
            Box("Counterweight", 4, 9, 0, 2, 2, 2, Steel, parent: boom);
            _hoist = new GameObject("Gantry trolley");
            _hoist.transform.SetParent(_root.transform, false);
            for (int i = 0; i < 2; i++)
                _cables[i] = Box("Hoist", 0, 0, 0, .08f, 1, .08f, Steel, parent: _hoist).transform;
            _spreader = Box("Spreader", 0, 0, 0, 3, .34f, 1.4f, Gold, parent: _hoist).transform;
            PositionHoist(-63.5f, 5.6f, 208.5f);
        }

        private void PositionHoist(float x, float height, float z)
        {
            _hoist!.transform.localPosition = new Vector3(x, 0, z);
            _boom!.localRotation = Quaternion.Euler(0, MathF.Atan2(z - 208.5f, -60.5f - x) * 180 / MathF.PI, 0);
            float beam = height + (_containers.Count > 0 ? Chapter4PierPlan.ContainerHeight / 2 + .17f : 1.29f);
            _spreader!.localPosition = new Vector3(0, beam, 0);
            for (int i = 0; i < 2; i++)
            {
                _cables[i].localPosition = new Vector3(i == 0 ? -1 : 1, (beam + 9.8f) / 2, 0);
                _cables[i].localScale = new Vector3(.08f, 9.8f - beam, .08f);
            }
        }

        private void Vessel()
        {
            _ship = new GameObject("Freighter");
            _ship.transform.SetParent(_root.transform, false);
            float length = _plan.ShipLength;
            _mooring = new Vector3(_plan.West - 7, -6.5f - Floor, 188 + length / 2);
            ModelPart(Level >= 5 ? "boat5" : Level >= 4 ? "boat4" : Level >= 3 ? "boat3" : "boat1",
                Vector3.zero, _ship);
            bool containers = _containers.Count > 0;
            for (int i = 0; i < _plan.Positions; i++)
            {
                if (!containers && !_crate.Available) break;
                var (x, h, z) = _plan.Stow(i, containers);
                var slot = new Vector3(x, h, z);
                var load = new GameObject("Freight");
                load.transform.SetParent(_ship.transform, false);
                load.transform.localPosition = slot;
                if (containers) load.transform.localScale = Vector3.one * _plan.ContainerScale;
                else
                {
                    for (int j = 0; j < 12; j++)
                    {
                        var offset = new Vector3(j % 2 - .5f, j / 6 - .5f, j / 2 % 3 - 1) * 1.12f;
                        _crate.Place(load, "Crate", offset, 1.11f);
                    }
                }
                _stowage.Add(slot);
                _cargo.Add(load);
            }
        }

        internal void Sail(OcPierView view, float delta)
        {
            if (_stored != view.Stock)
            {
                _stored = view.Stock;
                for (int i = 0; i < _stock.Count; ++i)
                    _stock[i].SetActive(i * view.Storage < _stored * _stock.Count);
            }
            bool away = view.Away;
            float target = away ? 1 : 0;
            int units = view.Units;
            if (_loaded != units || away && _lift > 0)
            {
                int capacity = view.Capacity;
                int count = Math.Min(_cargo.Count, (units * _cargo.Count + capacity - 1) / capacity);
                if (_loaded < 0 || away || _hoist == null || units < _loaded)
                {
                    // A restored manifest, departure or recall snaps to its saved state.
                    _settled = count;
                    _lift = 0;
                    if (_hoist != null) PositionHoist(-63.5f, 5.6f, 208.5f);
                    for (int i = 0; i < _cargo.Count; i++)
                    {
                        _cargo[i].transform.localPosition = _stowage[i];
                        _cargo[i].SetActive(i < count);
                    }
                }
                _visible = count;
                _loaded = units;
            }
            if (_settled < _visible || _lift > 0) LiftCargo(delta);
            if (_travel == target) return;
            // Reopening an underway save must not replay departure. Stay inside
            // the surveyed channel and hide at the end of the short transit.
            _travel = _travel < 0 ? target : Math.Clamp(_travel + (away ? delta : -delta) / 9, 0, 1);
            _ship.transform.localPosition = _mooring + Vector3.forward * (26 * _travel);
            _ship.SetActive(_travel < 1);
        }

        // Move one load from the quay to its deck position.
        // This is presentation only. The berth receipt owns the stock count.
        private void LiftCargo(float delta)
        {
            static float Ease(float value)
            {
                var t = Math.Clamp(value, 0, 1);
                return t * t * (3 - 2 * t);
            }
            _lift = Math.Min(1, _lift + delta / 6);
            var start = new Vector3(-63.5f, 5.6f, 208.5f);
            var end = _mooring + _stowage[_settled];
            float reach = Ease(_lift / .36f) - Ease((_lift - .8f) / .2f);
            float lower = Ease((_lift - .36f) / .26f) - Ease((_lift - .62f) / .18f);
            var pos = new Vector3(start.x + (end.x - start.x) * reach,
                start.y + (end.y - start.y) * lower, start.z + (end.z - start.z) * reach);
            PositionHoist(pos.x, pos.y, pos.z);
            var box = _cargo[_settled];
            if (!box.activeSelf) box.SetActive(true);
            box.transform.localPosition = _lift < .62f ? pos - _mooring : _stowage[_settled];
            if (_lift < 1) return;
            _settled++;
            _lift = 0;
        }

        internal void Open(bool guest)
        {
            _root.SetActive(true);
            if (_shutter != null && _shutter.activeSelf)
            {
                _shutter.SetActive(false);
                _openedShutter = true;
            }
            if (guest) return;
            _surface = NavMesh.AddNavMeshData(_mesh, Vector3.zero, Quaternion.identity);
            _link = NavMesh.AddLink(new NavMeshLinkData
            {
                startPosition = new Vector3(-37.2f, -3.99f, 177),
                endPosition = new Vector3(-37.2f, Floor, 179.5f),
                agentTypeID = Employee, area = 0, costModifier = -1, width = 1.25f, bidirectional = true
            }, Vector3.zero, Quaternion.identity);
        }

        public void Dispose()
        {
            if (_carry != null && _carryingView != null)
            {
                _carry.SetActive(false);
                Object.Destroy(_carry);
            }
            PutDown();
            RestoreTraversal(true);
            if (_openedShutter && _shutter != null)
            {
                _shutter.SetActive(true);
                _openedShutter = false;
            }
            if (_link.valid) _link.Remove();
            if (_surface.valid) _surface.Remove();
            if (_root != null)
            {
                _root.SetActive(false);
                Object.Destroy(_root);
            }
            if (_mesh != null) Object.Destroy(_mesh);
            foreach (var group in _models.Values)
                foreach (var part in group)
                    if (part.Mesh != null) Object.Destroy(part.Mesh);
            foreach (var material in _paint.Values)
                if (material != null) Object.Destroy(material);
            foreach (var texture in _textures)
                if (texture != null) Object.Destroy(texture);
        }
    }
}
