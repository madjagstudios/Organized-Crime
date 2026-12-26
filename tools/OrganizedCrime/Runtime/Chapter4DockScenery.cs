using OrganizedCrime.Model;
using UnityEngine;

namespace OrganizedCrime.Runtime;

internal sealed partial class Chapter4Waterfront
{
    private sealed partial class Pier
    {
        // The Docks models share a static scene batch. Draw just the three
        // sections owned by each renderer. Never attach the combined mesh to
        // a MeshFilter, read back its geometry or edit the source materials.
        private sealed record Container(Mesh Mesh, Matrix4x4 Local, int First, Material[] Materials)
        {
            internal static Container? Find(Transform? docks, string tint)
            {
                if (docks == null) return null;
                var source = docks.Find(tint + " Shipping Container/shipping container");
                if (source == null) return null;
                var renderer = source.GetComponent<MeshRenderer>();
                var filter = source.GetComponent<MeshFilter>();
                if (renderer == null || !renderer.isPartOfStaticBatch || filter == null) return null;
                var mesh = filter.sharedMesh;
                var first = renderer.subMeshStartIndex;
                if (mesh == null || first < 0 || first > mesh.subMeshCount - 3) return null;
                var materials = renderer.sharedMaterials;
                if (materials.Length != 3) return null;
                var bounds = renderer.bounds;
                if (bounds.size.y is < 2.55f or > 2.63f || bounds.size.magnitude > 10) return null;
                var names = new[] { "red", tint.ToLowerInvariant(), "base" };
                int[] counts = { 1440, 2484, 192 };
                for (int i = 0; i < names.Length; i++)
                {
                    if (materials[i] == null || materials[i].name != $"shipping container {names[i]} mat") return null;
                    var part = mesh.GetSubMesh(first + i);
                    if (part.indexCount != counts[i] || !bounds.Contains(part.bounds.center) ||
                        (part.bounds.center - bounds.center).sqrMagnitude > .01f ||
                        part.bounds.size.magnitude > 10) return null;
                }
                var local = Matrix4x4.Rotate(Quaternion.Inverse(source.rotation)) * Matrix4x4.Translate(-bounds.center);
                return new(mesh, local, first, new[] { materials[0], materials[1], materials[2] });
            }

            internal void Draw(Matrix4x4 placement, Camera camera)
            {
                var matrix = placement * Local;
                for (int i = 0; i < Materials.Length; ++i)
                    Graphics.DrawMesh(Mesh, matrix, Materials[i], 0, camera, First + i);
            }
        }

        private readonly List<Container> _containers = new();
        private readonly List<Matrix4x4> _yard = new();

        private void FindContainers(Transform? map)
        {
            var docks = map == null ? null : map.Find(Town + "Region_Docks");
            foreach (var tint in new[] { "Blue", "Red", "Green" })
            {
                try
                {
                    if (Container.Find(docks, tint) is { } container) _containers.Add(container);
                }
                catch (Exception ex) { _log($"[OC-208] Omitted {tint} container ({ex.GetType().Name})."); }
            }
        }

        private void Stack(float x, float z, int tiers, bool across = false)
        {
            if (_containers.Count == 0) return;
            float height = tiers * Chapter4PierPlan.ContainerHeight;
            float length = Chapter4PierPlan.ContainerLength;
            Box("Container bay", x, height / 2, z, across ? length : 2.46f, height,
                across ? 2.46f : length, Steel, true, proxy: true);
            for (int i = 0; i < tiers; ++i)
                _yard.Add(Matrix4x4.TRS(new Vector3(x, Floor + (i + .5f) * Chapter4PierPlan.ContainerHeight, z),
                    Quaternion.Euler(0, across ? 90 : 0, 0), Vector3.one));
        }

        private void DrawContainers()
        {
            if (_containers.Count == 0) return;
            var camera = Camera.main;
            if (camera == null || (camera.transform.position - new Vector3(-48, Floor, 199)).sqrMagnitude > 225 * 225)
                return;
            for (int i = 0; i < _yard.Count; i++)
                _containers[i % _containers.Count].Draw(_yard[i], camera);
            for (int i = 0; i < _cargo.Count; i++)
            {
                var load = _cargo[i];
                if (load.activeInHierarchy)
                    _containers[(i + 1) % _containers.Count].Draw(load.transform.localToWorldMatrix, camera);
            }
        }

        private Visual? _post;

        private void GuardPost(float x, float z, float baseHeight = 0)
        {
            _post?.Place(_root, "Safety bollard", new(x, baseHeight + .5f, z));
        }

        private void LoadingMarks(float x)
        {
            // Keep the middle of the target clear for the Handler and player.
            for (int s = -1; s <= 1; s += 2)
            {
                GuardPost(x - 1.28f, 201 + s * 2.04f);
                Box("Bay edge", x + s * 1.05f, .017f, 201, .125f, .016f, 3.5f, BayPaint);
                Box("Stop bar", x, .017f, 201 + s * 1.8f, 2.22f, .016f, .12f, BayPaint);
                for (int i = -2; i <= 2; i++)
                    Box("Bay hatch", x + i * .35f, .018f, 201 + s * 1.42f, .155f, .016f, .49f, BayPaint)
                        .transform.localRotation = Quaternion.Euler(0, 34, 0);
            }
            Lettering("01", new(x, .035f, 201), Quaternion.Euler(90, -90, 0), 14);
        }

        private void Foundation(Transform? map)
        {
            const float x = -60.5f, z = 208.5f;
            var footing = new Visual(map, Town + "Region_Downtown/ParkingGarage/Building/parkinggarage", "SmallPost");
            var rail = new Visual(map, Town + "Region_Downtown/Minibridge/Road safety barrier (3)/roadsafetybarrier", "Barrier");
            // Retain the tested navigation envelope around the crane.
            Box("Crane foundation", x, .2f, z, 3, .4f, 3, Deck, true);
            Box("Crane perimeter", x, 1, z, 2.72f, 2, 2.72f, Steel, true, proxy: true);
            for (int a = -1; a <= 1; a += 2)
            {
                for (int b = -1; b <= 1; b += 2)
                {
                    float px = x + a * .68f, pz = z + b * .68f;
                    if (footing.Place(_root, "Concrete footing", new(px, 1.11f, pz), 1.075f) == null)
                        Box("Footing", px, 1.11f, pz, .75f, 1.5f, .75f, Deck);
                    Box("Tower shoe", px, 1.87f, pz, .79f, .14f, .79f, Steel);
                    GuardPost(x + a * 1.3f, z + b * 1.3f, .4f);
                }
                rail.Place(_root, "Crane guard", new(x + a * 1.32f, .85f, z), 1.1f, a > 0 ? 180 : 0);
                rail.Place(_root, "Crane guard", new(x, .85f, z + a * 1.32f), 1.1f, 90 * a);
            }
        }

        private bool _heldLights;
        internal bool ContainerFailure { get; private set; }

        internal void Present(float dt)
        {
            if (!_heldLights)
            {
                try { Night(dt); }
                catch (Exception ex)
                {
                    _heldLights = true;
                    _log($"[OC-208] Dock lighting held ({ex}).");
                }
            }
            if (!ContainerFailure)
            {
                try { DrawContainers(); }
                catch (Exception ex)
                {
                    // The next update rebuilds without the yard colliders
                    // and uses the normal crate layout for the manifest.
                    ContainerFailure = true;
                    _log($"[OC-208] Switching Dock freight to crates ({ex}).");
                }
            }
        }

        private sealed record Fixture(Light Lamp, float Intensity, MeshRenderer? Lens, Material? Dark, Material? Lit);
        private readonly List<Fixture> _lights = new();
        // Existing Dock kit palette. Only materials owned by this pier emit.
        private const int SignalPaint = 0xe5ddbb, GlassPaint = 0x24303b, BayPaint = 0xd5a129;
        private static readonly Color Amber = new(1, .78f, .46f);
        private static readonly Color White = new(.76f, .89f, 1);
        private bool _night;
        private float _brightness = -1;
        private float _nextClock;

        private void Pool(GameObject parent, Vector3 at, Vector3 towards, Color tint, float range,
            float intensity, float width, MeshRenderer? lens = null, Material? lit = null, bool indoor = false)
        {
            var source = new GameObject("Dock light");
            source.transform.SetParent(parent.transform, false);
            source.transform.localPosition = at;
            source.transform.localRotation = Quaternion.LookRotation(towards - at);
            var lamp = source.AddComponent<Light>();
            lamp.enabled = false;
            lamp.type = LightType.Spot;
            lamp.shadows = LightShadows.None;
            lamp.range = range;
            lamp.color = tint;
            lamp.spotAngle = width;
            lamp.innerSpotAngle = width * .56f;
            if (indoor)
            {
                lamp.intensity = intensity;
                lamp.enabled = true;
                return;
            }
            _lights.Add(new(lamp, intensity, lens, lens == null ? null : lens.sharedMaterial, lit));
        }

        // 0.4.9 uses complete LOD meshes for both housings. Copy the visual
        // references only. Native culling, scripts and colliders stay in town.
        private sealed record LampPart(Mesh Mesh, Material Surface)
        {
            internal static LampPart? Read(Transform map, string path, string expected, float limit)
            {
                var part = map.Find(path);
                if (part == null) return null;
                var renderer = part.GetComponent<MeshRenderer>();
                var filter = part.GetComponent<MeshFilter>();
                if (renderer == null || renderer.isPartOfStaticBatch || filter == null ||
                    renderer.sharedMaterial == null) return null;
                var mesh = filter.sharedMesh;
                return mesh != null && mesh.name == expected && mesh.subMeshCount == 1 &&
                    mesh.bounds.size.magnitude <= limit ? new(mesh, renderer.sharedMaterial) : null;
            }

            internal MeshRenderer Place(GameObject parent, string name, Vector3 at, Quaternion rotation)
            {
                var item = new GameObject(name);
                item.transform.SetParent(parent.transform, false);
                item.transform.localPosition = at;
                item.transform.localRotation = rotation;
                item.AddComponent<MeshFilter>().sharedMesh = Mesh;
                var renderer = item.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = Surface;
                return renderer;
            }
        }

        private void Lighting(Transform? map)
        {
            if (map == null) return;
            const string street = Town + "Street Lights/StreetLight (7)/streetlight";
            const string canopy = "SpecialCustomerCamps/BusinessmenCamp/Container/Props/Gazebo/";
            var post = new Visual(map, street, "Pole", "Arm", "Housing");
            var tube = new Visual(map, canopy + "FluroBar/flurobar", "Body", "Light");
            var spot = new Visual(map, canopy + "Outdoor Spotlight/outdoorspotlight", "Body", "Reflective", "Light");
            const string metal = Town + "Street Lights/StreetLight (21)/";
            var pole = post.Available ? null : LampPart.Read(map,
                metal + "StreetLight_Metal/Streetlight01/Streetlight01_LOD0", "Streetlight01_LOD0", 7);
            var panel = pole == null ? null : LampPart.Read(map, metal + "StreetLight_Light", "StreetLight_Light_LOD0", 1);
            const string flood = canopy + "Outdoor Spotlight/";
            var housing = spot.Available ? null : new Visual(map, flood + "outdoorspotlight", "LOD0");
            var beam = map.Find(flood + "Spot Light");
            var unlit = map.Find(Town + "Region_Uptown/LawOffice/Outdoor Spotlight (1)/outdoorspotlight/LOD1")
                ?.GetComponent<MeshRenderer>()?.sharedMaterial;
            var bulb = map.Find(street + "/Light")?.GetComponent<MeshRenderer>();
            var glow = map.Find(canopy + "FluroBar/flurobar/Light")?.GetComponent<MeshRenderer>();
            void Street(float x, float z, float yaw)
            {
                if (pole != null && panel != null)
                {
                    // The source is scaled 2.7x. Use the six-metre model at unit
                    // scale and the lamp socket in the metal pole's local axes.
                    var rotation = Quaternion.Euler(0, yaw, 0);
                    var foot = new Vector3(x, 0, z);
                    var socket = foot + rotation * new Vector3(0, 6.15f, -2.2f);
                    pole.Place(_root, "Quay lamp", foot, rotation);
                    var lens = panel.Place(_root, "Quay lens", socket, rotation);
                    Box("Lamp post", x, 3, z, .2f, 6, .2f, Steel, true, proxy: true);
                    Pool(_root, socket - Vector3.up * .16f, socket - Vector3.up * 6,
                        Amber, 13, 14, 119, lens, glow?.sharedMaterial);
                    return;
                }
                var group = post.Place(_root, "Quay lamp", new Vector3(x, 0, z), 1, yaw - 20);
                if (group == null) return;
                Box("Lamp post", x, 3, z, .2f, 6, .2f, Steel, true, proxy: true);
                var head = group.transform.Find("Housing");
                var at = group.transform.localPosition + group.transform.localRotation * head.localPosition;
                var material = bulb != null && bulb.sharedMaterial != null && bulb.sharedMaterial.name == "streetlight_lighton_mat"
                    ? bulb.sharedMaterial : glow?.sharedMaterial;
                Pool(_root, at - Vector3.up * .12f, at - Vector3.up * 6, Amber,
                    13, 14, 119, head.GetComponent<MeshRenderer>(), material);
            }
            void ShedLight(float x, float z, float h, float length)
            {
                var at = new Vector3(x, h, z);
                var group = tube.Place(_root, "Ceiling strip", at, length);
                if (group == null) return;
                var lens = group.transform.Find("Light").GetComponent<MeshRenderer>();
                Pool(_root, at - Vector3.up * .14f, new Vector3(x, 0, z), White,
                    h + 5, 14, 137, lens, lens.sharedMaterial);
            }
            void Flood(GameObject parent, Vector3 at, Vector3 target, float range, float intensity)
            {
                var direction = (target - at).normalized;
                if (housing != null && beam != null)
                {
                    var fixture = housing.Place(parent, "Floodlight", at, 1.55f);
                    if (fixture == null) return;
                    fixture.transform.localRotation = Quaternion.FromToRotation(beam.forward, direction);
                    var shell = fixture.transform.Find("LOD0").GetComponent<MeshRenderer>();
                    var lit = shell.sharedMaterial;
                    if (unlit != null && unlit.name == "Outdoor spotlight mat" && lit != null &&
                        lit.name == "Outdoor spotlight lit mat") shell.sharedMaterial = unlit;
                    // The entire housing must still be visible in daylight.
                    Pool(parent, at + direction * .27f, target, White, range, intensity, 115,
                        shell.sharedMaterial == lit ? null : shell, lit);
                    return;
                }
                var group = spot.Place(parent, "Floodlight", at, 1.55f);
                if (group == null) return;
                var lens = group.transform.Find("Light");
                group.transform.localRotation = Quaternion.FromToRotation(lens.localPosition, direction);
                var face = lens.GetComponent<MeshRenderer>();
                Pool(parent, at + direction * .2f, target, White, range, intensity, 115, face, face.sharedMaterial);
            }

            if (_shutter != null)
            {
                // Lead the player from the street sign down the ramp to dispatch.
                Flood(_root, new(-33.68f, 2.68f, 170.33f), new(-34.68f, 0, 169.57f), 6, 5);
                Flood(_root, new(-27.5f, 2.65f, 169.32f), new(-25.9f, -.65f, 167.4f), 8, 9);
                Flood(_root, new(-22.1f, 3.34f, 173.58f), new(-20, -1.1f, 172.1f), 9, 11);
            }
            Street(-41.63f, 182.65f, -90);
            Street(_plan.West + .43f, Level >= 5 ? 195.4f : 197.95f, -128);
            Street(_plan.East - .41f, 191.9f, 90);
            if (Level >= 2) Street(_plan.East - .41f, Level == 6 ? 213.6f : _plan.End - 1.4f, 42);
            if (Level >= 3)
            {
                ShedLight(-39, 200, 5.18f, 2.25f);
                Flood(_root, new(-39, 4.52f, 194.22f), new(-39, 0, 190), 10, 15);
                Flood(_root, new(-39, 4.55f, 205.52f), new(-37, 1, 208), 10, 12);
                if (Level >= 5)
                    Flood(_root, new(-32.67f, 4.58f, 203.55f), new(-31, 1.4f, 202.7f), 10, 12);
                Street(_plan.West + .46f, 188.05f, -130);
            }
            if (Level >= 5)
            {
                ShedLight(-53, 191.5f, 5.07f, 2);
                Flood(_root, new(-53, 4.11f, 195.75f), new(-52, 0, 201), 11, 15);
                Flood(_root, new(-60.5f, 7.03f, 207.4f), new(-60.5f, 0, 205.9f), 10, 16);
                Flood(_root, new(-61.92f, 7.35f, 207.3f), new(-67, 0, 204), 17, 26);
            }
            if (Level == 6)
            {
                ShedLight(-45, 215.5f, 6.27f, 2.7f);
                Flood(_root, new(-45, 4.79f, 210.24f), new(-43, 0, 206), 12, 17);
                Street(-57, 221.47f, -12);
            }
            float cabin = Level >= 5 ? -10.35f : Level >= 3 ? -7.85f : -5.35f;
            Flood(_ship, new(0, 8.64f, cabin + 1.04f), new(0, 2.28f, cabin + 7.4f), 17, 30);
        }

        private void Night(float dt)
        {
            _nextClock -= dt;
            if (_nextClock <= 0)
            {
                _nextClock = .5f;
                _night = S1API.GameTime.TimeManager.IsNight;
            }
            float target = _night ? 1 : 0;
            if (_brightness == target) return;
            _brightness = _brightness < 0 ? target : Math.Clamp(_brightness + (_night ? dt : -dt), 0, 1);
            foreach (var fixture in _lights)
            {
                var lamp = fixture.Lamp;
                lamp.intensity = fixture.Intensity * _brightness;
                lamp.enabled = _brightness > 0;
                if (fixture.Lens == null) continue;
                if (fixture.Dark == fixture.Lit) fixture.Lens.enabled = _brightness > 0;
                else if (fixture.Lit != null)
                    fixture.Lens.sharedMaterial = _brightness > 0 ? fixture.Lit : fixture.Dark;
            }
            Glow(SignalPaint, new Color(2.1f, 1.75f, 1.1f));
            Glow(BayPaint, new Color(.24f, .105f, .015f));
            Glow(GlassPaint, new Color(.26f, .17f, .085f));
        }

        private void Glow(int rgb, Color color)
        {
            if (!_paint.TryGetValue(rgb, out var paint) || !paint.HasProperty("_EmissionColor")) return;
            paint.EnableKeyword("_EMISSION");
            paint.SetColor("_EmissionColor", color * _brightness);
        }
    }
}
