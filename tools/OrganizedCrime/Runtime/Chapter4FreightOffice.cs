using Il2CppTMPro;
using UnityEngine;

namespace OrganizedCrime.Runtime;

internal sealed partial class Chapter4Waterfront
{
    private sealed partial class Pier
    {
        private const float OfficeFloor = -5f - Floor;
        private const string Camp = "SpecialCustomerCamps/BusinessmenCamp/Container/Props/";
        private GameObject? _shutter;
        private bool _openedShutter;

        // The yard shutter is a single static panel. The street door is a
        // different, interactive object with a continuous wall behind it.
        private void Office(Transform map)
        {
            var shop = map.Find(Town + "Region_Northtown/Small warehouse/Bodyshop (1)");
            if (shop == null) return;
            var panel = shop.Find("bodyshop/GarageDoor (1)");
            var room = shop.Find("Interior");
            if (panel == null || room == null || room.gameObject.activeSelf ||
                panel.childCount != 0 || panel.GetComponent<MeshRenderer>() == null ||
                panel.GetComponent<BoxCollider>() == null ||
                (panel.position - new Vector3(-22.23f, -3.11f, 173.58f)).sqrMagnitude > .04f) return;

            // The dormant office has a solid box across the entire room.
            // Show just the existing trim and partition with a walkable opening.
            var partition = room.Find("Office");
            if (partition == null || !Fitting(partition, "Office")) return;
            for (int i = 0; i < room.childCount; i++)
            {
                var piece = room.GetChild(i);
                if (piece.name.StartsWith("Truss", StringComparison.Ordinal)) Fitting(piece, "Truss");
                if (piece.name.StartsWith("Rib", StringComparison.Ordinal)) Fitting(piece, "Rib");
            }
            // The partition is one-sided. Line the inside and leave the
            // original opening clear at the water end of the wall.
            var lining = partition.GetComponent<MeshRenderer>().sharedMaterials;
            void Wall(float z, float length, float bottom, float height)
            {
                var wall = Box("Office wall", -30.59f, OfficeFloor + bottom + height / 2, z,
                    .1f, height, length, Cream, true);
                if (lining.Length == 3) wall.GetComponent<Renderer>().sharedMaterial = lining[bottom == 0 ? 2 : 1];
            }
            Wall(172.73f, 6.44f, 0, .88f);
            Wall(172.73f, 6.44f, .88f, 1.68f);
            Wall(177.37f, .55f, 0, 2.56f);
            Wall(176.52f, 1.17f, 2.12f, .44f);
            Box("Office ceiling", -31.95f, OfficeFloor + 2.6f, 173.58f, 2.77f, .08f, 8.12f, Cream, true);
            _shutter = panel.gameObject;

            if (_desk.Place(_root, "Vince's desk", new(-32.77f, OfficeFloor + .525f, 171.15f)) != null)
            {
                Box("Desk", -32.77f, OfficeFloor + .525f, 171.15f, .75f, 1.05f, 1.77f, Blue, true, proxy: true);
                _computer.Place(_root, "Dispatch", new(-32.77f, OfficeFloor + 1.245f, 171.15f), .75f, 110);
                var cup = new Visual(map, Town + "Region_Northtown/Hardware Store/Small hardware store/Shop/Mug/mug", "Mug");
                cup.Place(_root, "Coffee mug", new(-32.94f, OfficeFloor + 1.105f, 171.76f), .78f, 20);
                var pad = new Visual(map, Town + "Region_Northtown/Motel/Office_Complete/Office Props", "Notepad");
                pad.Place(_root, "Notepad", new(-32.63f, OfficeFloor + 1.057f, 171.64f), 1.18f, -12);
            }
            var cabinet = new Visual(map, Camp + "Gazebo/Filing Cabinet/filing cabinet",
                "Main", "Draw", "Draw (1)", "Draw (2)");
            if (cabinet.Place(_root, "Files", new(-32.86f, OfficeFloor + .75f, 173.02f), 1, -45) != null)
                Box("Files", -32.86f, OfficeFloor + .75f, 173.02f, .66f, 1.5f, .66f, Steel, true, proxy: true);
            var chair = new Visual(map, Camp + "ConferenceTable/Chair_Business_Sittable1/Chair_Business", "Chair_Business");
            if (chair.Place(_root, "Office chair", new(-32.85f, OfficeFloor + .46f, 174.42f), 1, -163) != null)
                Box("Chair", -32.85f, OfficeFloor + .43f, 174.42f, .56f, .86f, .58f, Steel, true, proxy: true);

            Pallets(-26.35f, 170.7f, false, OfficeFloor);
            Pallets(-24.46f, 170.7f, true, OfficeFloor);
            Pallets(-26.85f, 176.45f, true, OfficeFloor);

            var tube = new Visual(map, Camp + "Gazebo/FluroBar/flurobar", "Body", "Light");
            void Overhead(float x, float z, float h, float length, float power, Color tint)
            {
                var at = new Vector3(x, OfficeFloor + h, z);
                if (tube.Place(_root, "Office light", at, length, 90) == null) return;
                Pool(_root, at - Vector3.up * .09f, at - Vector3.up, tint, h + 2.7f, power, 131, indoor: true);
            }
            Overhead(-31.77f, 171.52f, 2.46f, .96f, 4.5f, new(1, .89f, .73f));
            Overhead(-31.77f, 175.43f, 2.46f, .96f, 3.15f, new(1, .89f, .73f));
            Overhead(-28.78f, 173.58f, 4.48f, 1.8f, 12, White);
            Overhead(-24.96f, 173.58f, 4.48f, 1.8f, 10, White);
            Sign("DISPATCH   >", -33.65f, 1.57f, 170.33f, 90, 1.24f, .31f, 1.7f);
            Sign("DISPATCH", -22.04f, 2.8f, 173.58f, -90, 2.63f, .48f, 3.45f);
            Sign("VINCE'S OFFICE", -30.36f, 1.18f, 175.93f, -90, 2.09f, .32f, 1.96f);
            Sign("VINCE   /   DISPATCH", -33.28f, .62f, 171.15f, -90, 1.73f, .25f, 1.28f);
        }

        private void Arrow(GameObject guide, Vector3 at, Vector3 delta)
        {
            var heading = Quaternion.LookRotation(delta);
            for (int i = -1; i <= 1; i += 2)
            {
                var offset = at + heading * new Vector3(.103f * i, .037f, 0);
                Box("Guide", offset.x, offset.y - Floor, offset.z, .115f, .016f, .365f, BayPaint, parent: guide)
                    .transform.localRotation = heading * Quaternion.Euler(0, -i * 42, 0);
            }
        }

        // The existing ramp slopes down into the yard. Keep this leg separate
        // from the employee route, which starts on the waterfront.
        private void OfficeRoute(GameObject guide, Vector3 pier)
        {
            Vector3[] route =
            {
                new(-31.55f, -5, 172.65f), new(-31.55f, -5, 176.48f),
                new(-29.1f, -5, 176.48f), new(-27.88f, -5, 173.58f),
                new(-20.2f, -5, 173.58f), new(-20.2f, -5, 167.46f),
                new(-29.3f, -3.9f, 167.46f), new(-35.3f, -3.9f, 167.46f),
                new(-37.2f, -4, 171.55f), pier
            };
            for (int i = 1; i < route.Length; i++)
            {
                var leg = route[i] - route[i - 1];
                int count = Math.Max(1, (int)(leg.magnitude / 1.65f));
                for (int j = 0; j < count; ++j)
                    Arrow(guide, route[i - 1] + leg * ((j + .5f) / count), leg);
            }
        }

        private bool Fitting(Transform source, string meshName)
        {
            var filter = source.GetComponent<MeshFilter>();
            var renderer = source.GetComponent<MeshRenderer>();
            if (filter == null || renderer == null || renderer.isPartOfStaticBatch ||
                filter.sharedMesh == null || filter.sharedMesh.name != meshName) return false;
            var part = new GameObject(meshName);
            part.transform.SetParent(_root.transform, false);
            part.transform.position = source.position;
            part.transform.rotation = source.rotation;
            part.transform.localScale = source.lossyScale;
            part.AddComponent<MeshFilter>().sharedMesh = filter.sharedMesh;
            part.AddComponent<MeshRenderer>().sharedMaterials = renderer.sharedMaterials;
            return true;
        }

        private void Sign(string message, float x, float h, float z, float yaw, float width, float height, float size)
        {
            var board = Box("Sign", x, h, z, width, height, .035f, Steel);
            board.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            Lettering(message, board.transform.localPosition - board.transform.forward * .023f,
                board.transform.localRotation, size);
        }

        private void Lettering(string message, Vector3 at, Quaternion rotation, float size)
        {
            var label = new GameObject("Lettering");
            label.transform.SetParent(_root.transform, false);
            label.transform.localRotation = rotation;
            label.transform.localPosition = at;
            try
            {
                var text = label.AddComponent<TextMeshPro>();
                text.fontSize = size;
                text.color = new Color(.98f, .89f, .62f);
                text.alignment = TextAlignmentOptions.Center;
                text.enableWordWrapping = false;
                text.text = message;
            }
            catch (Exception ex)
            {
                UnityEngine.Object.Destroy(label);
                _log($"[OC-208] Omitted sign '{message}' ({ex.GetType().Name}).");
            }
        }
    }
}
