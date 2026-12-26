namespace OrganizedCrime.Runtime.Native;

// Literal expectations reviewed from source call sites and referenced CLR metadata (OC-156).
public static partial class NativeStoryContracts
{
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> FederalEnforcement()
    {
        const string c = "FederalEnforcement";
        var dealer = typeof(Il2CppScheduleOne.Economy.Dealer);
        return new NativeContract[]
        {
            new NativePropertyContract(c, dealer, "AllPlayerDealers",
                typeof(Il2CppSystem.Collections.Generic.List<Il2CppScheduleOne.Economy.Dealer>), true, true, true),
            new NativePropertyContract(c, dealer, "IsRecruited", typeof(bool), true, false, false),
            Method(c, typeof(UnityEngine.GameObject), "SetActive", typeof(void), typeof(bool)),
            Method(c, typeof(Il2CppScheduleOne.NPCs.NPCScheduleManager), "OnTick", typeof(void)),
            Method(c, typeof(Il2CppScheduleOne.NPCs.NPCScheduleManager), "UpdateActions", typeof(void)),
            Method(c, typeof(Il2CppScheduleOne.NPCs.Behaviour.NPCBehaviour), "OnTick", typeof(void)),
            Method(c, dealer, "ShouldAcceptContract", typeof(bool), typeof(Il2CppScheduleOne.Quests.ContractInfo), typeof(Il2CppScheduleOne.Economy.Customer)),
            Method(c, typeof(Il2CppScheduleOne.Property.Property), "DoBoundsContainPoint", typeof(bool), typeof(UnityEngine.Vector3)),
            new NativeMethodContract(c, typeof(S1API.Money.Money), "CreateOnlineTransaction",
                new[] { typeof(string), typeof(float), typeof(float), typeof(string) }, typeof(void), true, false)
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> FederalRaidScene()
    {
        const string c = "FederalRaidScene";
        // Chapter4DockWorld checks the shared NPC, employment and ownership
        // reads. UnityNativeNavigationAdapter covers filtered path queries.
        var movement = typeof(Il2CppScheduleOne.NPCs.NPCMovement);
        return new NativeContract[]
        {
            new NativePropertyContract(c, typeof(Il2CppScheduleOne.NPCs.Behaviour.PursuitBehaviour), "arrestingEnabled", typeof(bool), true, true, false),
            Method(c, typeof(Il2CppScheduleOne.Police.PoliceOfficer), "BeginFootPursuit", typeof(void), typeof(string)),
            Method(c, typeof(Il2CppScheduleOne.PlayerScripts.Player), "Arrest_Server", typeof(void)),
            new NativeMethodContract(c, movement, "Warp", new[] { typeof(UnityEngine.Vector3) }, typeof(void), false, false),
            new NativeMethodContract(c, movement, "SetDestination", new[] { typeof(UnityEngine.Vector3) }, typeof(void), false, false),
            Method(c, movement, "FacePoint", typeof(void), typeof(UnityEngine.Vector3), typeof(float)),
            Method(c, typeof(Il2CppScheduleOne.UI.WorldspaceDialogueRenderer), "ShowText", typeof(void), typeof(string), typeof(float)),
            new NativePropertyContract(c, movement, "IsMoving", typeof(bool), true, false, false),
            new NativePropertyContract(c, movement, "_agent", typeof(UnityEngine.AI.NavMeshAgent), true, true, false),
            new NativePropertyContract(c, typeof(UnityEngine.AI.NavMeshAgent), "areaMask", typeof(int), true, true, false),
            new NativePropertyContract(c, typeof(UnityEngine.AI.NavMeshHit), "mask", typeof(int), true, false, false),
            new NativePropertyContract(c, typeof(Il2CppScheduleOne.NPCs.NPC), "FirstName", typeof(string), true, false, false),
            new NativePropertyContract(c, typeof(Il2CppScheduleOne.NPCs.NPC), "Awareness", typeof(Il2CppScheduleOne.NPCs.NPCAwareness), true, true, false),
            new NativePropertyContract(c, typeof(Il2CppScheduleOne.NPCs.NPCAwareness), "IsAwarenessActive", typeof(bool), true, true, false),
            Method(c, typeof(Il2CppScheduleOne.NPCs.NPCAwareness), "SetAwarenessActive", typeof(void), typeof(bool)),
            new NativePropertyContract(c, typeof(Il2CppScheduleOne.AvatarFramework.Avatar), "Ragdolled", typeof(bool), true, false, false),
            new NativePropertyContract(c, typeof(Il2CppFishNet.Connection.NetworkConnection), "IsLocalClient", typeof(bool), true, false, false),
            new NativePropertyContract(c, typeof(Il2CppFishNet.Managing.Client.ClientManager), "Connection", typeof(Il2CppFishNet.Connection.NetworkConnection), true, false, false)
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> OfficeCanvas()
    {
        const string c = "OfficeCanvas";
        // Base GUI calls are shared with Chapter4Board and the prompt host.
        // Chapter4Waterfront also verifies the texture constructor and upload.
        return new NativeContract[]
        {
            new NativePropertyContract(c, typeof(global::UnityEngine.Texture), "filterMode", typeof(global::UnityEngine.FilterMode), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GUIStyle), "hover", typeof(global::UnityEngine.GUIStyleState), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GUIStyle), "active", typeof(global::UnityEngine.GUIStyleState), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.TextureFormat), "RGBA32", typeof(global::UnityEngine.TextureFormat), (int)4) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.FilterMode), "Point", typeof(global::UnityEngine.FilterMode), (int)0) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.TextAnchor), "UpperLeft", typeof(global::UnityEngine.TextAnchor), (int)0) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.TextAnchor), "MiddleLeft", typeof(global::UnityEngine.TextAnchor), (int)3) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Chapter4FreightOffice()
    {
        const string c = "Chapter4FreightOffice";
        return new NativeContract[]
        {
            new NativePropertyContract(c, typeof(global::Il2CppTMPro.TMP_Text), "text", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppTMPro.TMP_Text), "fontSize", typeof(float), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppTMPro.TMP_Text), "alignment", typeof(global::Il2CppTMPro.TextAlignmentOptions), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppTMPro.TMP_Text), "enableWordWrapping", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppTMPro.TMP_Text), "color", typeof(global::UnityEngine.Color), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Transform), "childCount", typeof(int), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Transform), "forward", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Transform), "lossyScale", typeof(global::UnityEngine.Vector3), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GameObject), "activeSelf", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Renderer), "isPartOfStaticBatch", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.MeshFilter), "sharedMesh", typeof(global::UnityEngine.Mesh), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Renderer), "sharedMaterial", typeof(global::UnityEngine.Material), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "AddComponent", new Type[] { }, typeof(global::Il2CppTMPro.TextMeshPro), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppTMPro.TextMeshPro) } },
            new NativeMethodContract(c, typeof(global::UnityEngine.Component), "GetComponent", new Type[] { }, typeof(global::UnityEngine.BoxCollider), false, false) { GenericArguments = new Type[] { typeof(global::UnityEngine.BoxCollider) } },
            new NativeMethodContract(c, typeof(global::UnityEngine.Component), "GetComponent", new Type[] { }, typeof(global::UnityEngine.MeshRenderer), false, false) { GenericArguments = new Type[] { typeof(global::UnityEngine.MeshRenderer) } },
            new NativeMethodContract(c, typeof(global::UnityEngine.Component), "GetComponent", new Type[] { }, typeof(global::UnityEngine.MeshFilter), false, false) { GenericArguments = new Type[] { typeof(global::UnityEngine.MeshFilter) } },
            new NativeConstantContract(c, typeof(global::Il2CppTMPro.TextAlignmentOptions), "Center", typeof(global::Il2CppTMPro.TextAlignmentOptions), (int)514),
            new NativeMethodContract(c, typeof(global::UnityEngine.Transform), "GetChild", new Type[] { typeof(int) }, typeof(global::UnityEngine.Transform), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Transform), "Find", new Type[] { typeof(string) }, typeof(global::UnityEngine.Transform), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Renderer), "sharedMaterials", typeof(global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<global::UnityEngine.Material>), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Chapter4DockScenery()
    {
        const string c = "Chapter4DockScenery";
        return new NativeContract[]
        {
            new NativePropertyContract(c, typeof(global::S1API.GameTime.TimeManager), "IsNight", typeof(bool), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.MeshRenderer), "subMeshStartIndex", typeof(int), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Mesh), "GetSubMesh", new Type[] { typeof(int) }, typeof(global::UnityEngine.Rendering.SubMeshDescriptor), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Rendering.SubMeshDescriptor), "indexCount", typeof(int), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Rendering.SubMeshDescriptor), "bounds", typeof(global::UnityEngine.Bounds), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Bounds), "Contains", new Type[] { typeof(global::UnityEngine.Vector3) }, typeof(bool), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Graphics), "DrawMesh", new Type[] { typeof(global::UnityEngine.Mesh), typeof(global::UnityEngine.Matrix4x4), typeof(global::UnityEngine.Material), typeof(int), typeof(global::UnityEngine.Camera), typeof(int) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Matrix4x4), "Rotate", new Type[] { typeof(global::UnityEngine.Quaternion) }, typeof(global::UnityEngine.Matrix4x4), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Matrix4x4), "Translate", new Type[] { typeof(global::UnityEngine.Vector3) }, typeof(global::UnityEngine.Matrix4x4), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Quaternion), "FromToRotation", new Type[] { typeof(global::UnityEngine.Vector3), typeof(global::UnityEngine.Vector3) }, typeof(global::UnityEngine.Quaternion), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Transform), "localToWorldMatrix", typeof(global::UnityEngine.Matrix4x4), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Camera), "main", typeof(global::UnityEngine.Camera), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GameObject), "activeInHierarchy", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "AddComponent", new Type[] {  }, typeof(global::UnityEngine.Light), false, false) { GenericArguments = new Type[] { typeof(global::UnityEngine.Light) } },
            new NativePropertyContract(c, typeof(global::UnityEngine.Behaviour), "enabled", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Light), "type", typeof(global::UnityEngine.LightType), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Light), "shadows", typeof(global::UnityEngine.LightShadows), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Light), "color", typeof(global::UnityEngine.Color), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Light), "intensity", typeof(float), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Light), "range", typeof(float), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Light), "spotAngle", typeof(float), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Light), "innerSpotAngle", typeof(float), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.LightType), "Spot", typeof(global::UnityEngine.LightType), (int)0),
            new NativeConstantContract(c, typeof(global::UnityEngine.LightShadows), "None", typeof(global::UnityEngine.LightShadows), (int)0),
            new NativeMethodContract(c, typeof(global::UnityEngine.Material), "HasProperty", new Type[] { typeof(string) }, typeof(bool), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Material), "EnableKeyword", new Type[] { typeof(string) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Material), "SetColor", new Type[] { typeof(string), typeof(global::UnityEngine.Color) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Chapter4Waterfront()
    {
        const string c = "Chapter4Waterfront";
        return new NativeContract[]
        {
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.Employees.Employee), "SetDestination", new Type[] { typeof(global::UnityEngine.Vector3), typeof(bool) }, typeof(void), false, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPCMovement), "IsMoving", typeof(bool), true, false, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPCMovement), "CurrentDestination", typeof(global::UnityEngine.Vector3), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.Renderer), "isPartOfStaticBatch", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Renderer), "sharedMaterials", typeof(global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<global::UnityEngine.Material>), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Renderer), "bounds", typeof(global::UnityEngine.Bounds), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshAgent), "isOnNavMesh", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshAgent), "isOnOffMeshLink", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshAgent), "currentOffMeshLinkData", typeof(global::UnityEngine.AI.OffMeshLinkData), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshAgent), "autoTraverseOffMeshLink", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.OffMeshLinkData), "startPos", typeof(global::UnityEngine.Vector3), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.OffMeshLinkData), "endPos", typeof(global::UnityEngine.Vector3), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Mesh), "subMeshCount", typeof(int), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.Transform), "lossyScale", typeof(global::UnityEngine.Vector3), true, false, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Bounds), "Encapsulate", new Type[] { typeof(global::UnityEngine.Bounds) }, typeof(void), false, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Component), "GetComponent", new Type[] { }, typeof(global::UnityEngine.MeshFilter), false, false) { GenericArguments = new Type[] { typeof(global::UnityEngine.MeshFilter) } },
            new NativeMethodContract(c, typeof(global::UnityEngine.Component), "GetComponent", new Type[] { }, typeof(global::UnityEngine.MeshRenderer), false, false) { GenericArguments = new Type[] { typeof(global::UnityEngine.MeshRenderer) } },
            new NativeMethodContract(c, typeof(global::UnityEngine.Component), "GetComponentInChildren", new Type[] { }, typeof(global::UnityEngine.AI.NavMeshAgent), false, false) { GenericArguments = new Type[] { typeof(global::UnityEngine.AI.NavMeshAgent) } },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPC), "Avatar", typeof(global::Il2CppScheduleOne.AvatarFramework.Avatar), true, true, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.AvatarFramework.Avatar), "Animation", typeof(global::Il2CppScheduleOne.AvatarFramework.Animation.AvatarAnimation), true, true, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.AvatarFramework.Avatar), "CurrentEquippable", typeof(global::Il2CppScheduleOne.AvatarFramework.Equipping.AvatarEquippable), true, true, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.AvatarFramework.Avatar), "RightHandAlignmentPoint", typeof(global::UnityEngine.Transform), true, false, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.AvatarFramework.Animation.AvatarAnimation), "_animator", typeof(global::UnityEngine.Animator), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.Behaviour), "isActiveAndEnabled", typeof(bool), true, false, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Animator), "GetBool", new Type[] { typeof(string) }, typeof(bool), false, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Animator), "SetBool", new Type[] { typeof(string), typeof(bool) }, typeof(void), false, false),
            new NativeConstantContract(c, typeof(global::UnityEngine.TextureFormat), "RGB24", typeof(global::UnityEngine.TextureFormat), (int)3),
            new NativeConstructorContract(c, typeof(global::UnityEngine.Texture2D), new Type[] { typeof(int), typeof(int), typeof(global::UnityEngine.TextureFormat), typeof(bool) }),
            new NativeConstructorContract(c, typeof(global::UnityEngine.Vector2), new Type[] { typeof(float), typeof(float) }),
            new NativeConstructorContract(c, typeof(global::UnityEngine.Color32), new Type[] { typeof(byte), typeof(byte), typeof(byte), typeof(byte) }),
            new NativePropertyContract(c, typeof(global::UnityEngine.Mesh), "uv", typeof(global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<global::UnityEngine.Vector2>), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.Renderer), "enabled", typeof(bool), true, true, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Texture2D), "SetPixels32", new Type[] { typeof(global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<global::UnityEngine.Color32>) }, typeof(void), false, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Texture2D), "Apply", new Type[] { typeof(bool), typeof(bool) }, typeof(void), false, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Material), "SetFloat", new Type[] { typeof(string), typeof(float) }, typeof(void), false, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Material), "SetTexture", new Type[] { typeof(string), typeof(global::UnityEngine.Texture) }, typeof(void), false, false),
            new NativeConstantContract(c, typeof(global::UnityEngine.AI.NavMeshPathStatus), "PathComplete", typeof(global::UnityEngine.AI.NavMeshPathStatus), (int)0),
            new NativeConstructorContract(c, typeof(global::UnityEngine.AI.NavMeshPath), new Type[] {  }),
            new NativeFieldContract(c, typeof(global::UnityEngine.AI.NavMesh), "AllAreas", typeof(int), true),
            new NativeMethodContract(c, typeof(global::UnityEngine.AI.NavMesh), "CalculatePath", new Type[] { typeof(global::UnityEngine.Vector3), typeof(global::UnityEngine.Vector3), typeof(global::UnityEngine.AI.NavMeshQueryFilter), typeof(global::UnityEngine.AI.NavMeshPath) }, typeof(bool), true, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "AddComponent", new Type[] {  }, typeof(global::UnityEngine.MeshFilter), false, false) { GenericArguments = new Type[] { typeof(global::UnityEngine.MeshFilter) } },
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "AddComponent", new Type[] {  }, typeof(global::UnityEngine.MeshRenderer), false, false) { GenericArguments = new Type[] { typeof(global::UnityEngine.MeshRenderer) } },
            new NativeMethodContract(c, typeof(global::UnityEngine.Quaternion), "Euler", new Type[] { typeof(float), typeof(float), typeof(float) }, typeof(global::UnityEngine.Quaternion), true, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Transform), "TransformPoint", new Type[] { typeof(global::UnityEngine.Vector3) }, typeof(global::UnityEngine.Vector3), false, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshPath), "status", typeof(global::UnityEngine.AI.NavMeshPathStatus), true, false, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshQueryFilter), "agentTypeID", typeof(int), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshQueryFilter), "areaMask", typeof(int), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.GameObject), "activeInHierarchy", typeof(bool), true, false, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.MeshFilter), "sharedMesh", typeof(global::UnityEngine.Mesh), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.Transform), "localRotation", typeof(global::UnityEngine.Quaternion), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.Transform), "rotation", typeof(global::UnityEngine.Quaternion), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.Vector3), "magnitude", typeof(float), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Vector3), "sqrMagnitude", typeof(float), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Vector3), "up", typeof(global::UnityEngine.Vector3), true, false, true),
            new NativeConstructorContract(c, typeof(global::UnityEngine.Mesh), Type.EmptyTypes),
            new NativePropertyContract(c, typeof(global::UnityEngine.Camera), "main", typeof(global::UnityEngine.Camera), true, false, true),
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshPath), "corners", typeof(global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<global::UnityEngine.Vector3>), true, false, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.Mesh), "vertices", typeof(global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<global::UnityEngine.Vector3>), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.Mesh), "triangles", typeof(global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<int>), true, true, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Mesh), "RecalculateBounds", Type.EmptyTypes, typeof(void), false, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Mesh), "RecalculateNormals", Type.EmptyTypes, typeof(void), false, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Quaternion), "LookRotation", new Type[] { typeof(global::UnityEngine.Vector3) }, typeof(global::UnityEngine.Quaternion), true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.GameObject), "activeSelf", typeof(bool), true, false, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "AddComponent", new Type[] {  }, typeof(global::UnityEngine.BoxCollider), false, false) { GenericArguments = new Type[] { typeof(global::UnityEngine.BoxCollider) } },
            new NativePropertyContract(c, typeof(global::UnityEngine.BoxCollider), "size", typeof(global::UnityEngine.Vector3), true, true, false),
            new NativeConstructorContract(c, typeof(global::UnityEngine.Color), new Type[] { typeof(float), typeof(float), typeof(float) }),
            new NativeConstantContract(c, typeof(global::UnityEngine.AI.NavMeshBuildSourceShape), "Box", typeof(global::UnityEngine.AI.NavMeshBuildSourceShape), (int)2),
            new NativeConstantContract(c, typeof(global::UnityEngine.PrimitiveType), "Cube", typeof(global::UnityEngine.PrimitiveType), (int)3),
            new NativeConstructorContract(c, typeof(global::Il2CppSystem.Collections.Generic.List<global::UnityEngine.AI.NavMeshBuildSource>), new Type[] {  }),
            new NativeConstructorContract(c, typeof(global::UnityEngine.Bounds), new Type[] { typeof(global::UnityEngine.Vector3), typeof(global::UnityEngine.Vector3) }),
            new NativeConstructorContract(c, typeof(global::UnityEngine.GameObject), new Type[] { typeof(string) }),
            new NativeConstructorContract(c, typeof(global::UnityEngine.Material), new Type[] { typeof(global::UnityEngine.Shader) }),
            new NativeConstructorContract(c, typeof(global::UnityEngine.Vector3), new Type[] { typeof(float), typeof(float), typeof(float) }),
            new NativeMethodContract(c, typeof(global::Il2CppSystem.Collections.Generic.List<global::UnityEngine.AI.NavMeshBuildSource>), "Add", new Type[] { typeof(global::UnityEngine.AI.NavMeshBuildSource) }, typeof(void), false, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.AI.NavMesh), "AddLink", new Type[] { typeof(global::UnityEngine.AI.NavMeshLinkData), typeof(global::UnityEngine.Vector3), typeof(global::UnityEngine.Quaternion) }, typeof(global::UnityEngine.AI.NavMeshLinkInstance), true, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.AI.NavMesh), "AddNavMeshData", new Type[] { typeof(global::UnityEngine.AI.NavMeshData), typeof(global::UnityEngine.Vector3), typeof(global::UnityEngine.Quaternion) }, typeof(global::UnityEngine.AI.NavMeshDataInstance), true, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.AI.NavMesh), "GetSettingsByID", new Type[] { typeof(int) }, typeof(global::UnityEngine.AI.NavMeshBuildSettings), true, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.AI.NavMeshBuilder), "BuildNavMeshData", new Type[] { typeof(global::UnityEngine.AI.NavMeshBuildSettings), typeof(global::Il2CppSystem.Collections.Generic.List<global::UnityEngine.AI.NavMeshBuildSource>), typeof(global::UnityEngine.Bounds), typeof(global::UnityEngine.Vector3), typeof(global::UnityEngine.Quaternion) }, typeof(global::UnityEngine.AI.NavMeshData), true, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.AI.NavMeshDataInstance), "Remove", new Type[] {  }, typeof(void), false, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.AI.NavMeshLinkInstance), "Remove", new Type[] {  }, typeof(void), false, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "CreatePrimitive", new Type[] { typeof(global::UnityEngine.PrimitiveType) }, typeof(global::UnityEngine.GameObject), true, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "GetComponent", new Type[] {  }, typeof(global::UnityEngine.Renderer), false, false) { GenericArguments = new Type[] { typeof(global::UnityEngine.Renderer) } },
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "GetComponent", new Type[] {  }, typeof(global::UnityEngine.BoxCollider), false, false) { GenericArguments = new Type[] { typeof(global::UnityEngine.BoxCollider) } },
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "SetActive", new Type[] { typeof(bool) }, typeof(void), false, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Material), "HasProperty", new Type[] { typeof(string) }, typeof(bool), false, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Material), "SetColor", new Type[] { typeof(string), typeof(global::UnityEngine.Color) }, typeof(void), false, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Matrix4x4), "TRS", new Type[] { typeof(global::UnityEngine.Vector3), typeof(global::UnityEngine.Quaternion), typeof(global::UnityEngine.Vector3) }, typeof(global::UnityEngine.Matrix4x4), true, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Object), "Destroy", new Type[] { typeof(global::UnityEngine.Object) }, typeof(void), true, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Shader), "Find", new Type[] { typeof(string) }, typeof(global::UnityEngine.Shader), true, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Transform), "SetParent", new Type[] { typeof(global::UnityEngine.Transform), typeof(bool) }, typeof(void), false, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshBuildSource), "area", typeof(int), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshBuildSource), "shape", typeof(global::UnityEngine.AI.NavMeshBuildSourceShape), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshBuildSource), "size", typeof(global::UnityEngine.Vector3), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshBuildSource), "transform", typeof(global::UnityEngine.Matrix4x4), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshDataInstance), "valid", typeof(bool), true, false, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshLinkData), "agentTypeID", typeof(int), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshLinkData), "area", typeof(int), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshLinkData), "bidirectional", typeof(bool), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshLinkData), "costModifier", typeof(float), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshLinkData), "endPosition", typeof(global::UnityEngine.Vector3), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshLinkData), "startPosition", typeof(global::UnityEngine.Vector3), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshLinkData), "width", typeof(float), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshLinkInstance), "valid", typeof(bool), true, false, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.Collider), "enabled", typeof(bool), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.GameObject), "transform", typeof(global::UnityEngine.Transform), true, false, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.Object), "name", typeof(string), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.Quaternion), "identity", typeof(global::UnityEngine.Quaternion), true, false, true),
            new NativePropertyContract(c, typeof(global::UnityEngine.Renderer), "sharedMaterial", typeof(global::UnityEngine.Material), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.Transform), "localPosition", typeof(global::UnityEngine.Vector3), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.Transform), "localScale", typeof(global::UnityEngine.Vector3), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.Transform), "position", typeof(global::UnityEngine.Vector3), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.Vector3), "forward", typeof(global::UnityEngine.Vector3), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Vector3), "one", typeof(global::UnityEngine.Vector3), true, false, true),
            new NativePropertyContract(c, typeof(global::UnityEngine.Vector3), "zero", typeof(global::UnityEngine.Vector3), true, false, true),
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Chapter4DockWorld()
    {
        const string c = "Chapter4DockWorld";
        return new NativeContract[]
        {
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "OwnedProperties", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.Property.Property>), true, true, true),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "IsOwned", typeof(bool), true, true, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "Employees", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.Employees.Employee>), true, true, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "PropertyName", typeof(string), true, false, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Employees.Employee), "Fired", typeof(bool), true, true, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Employees.Employee), "EmployeeType", typeof(global::Il2CppScheduleOne.Employees.EEmployeeType), true, false, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Employees.Employee), "AssignedProperty", typeof(global::Il2CppScheduleOne.Property.Property), true, true, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Employees.Employee), "PaidForToday", typeof(bool), true, true, false),
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.Employees.Employee), "GetHome", new Type[] {  }, typeof(global::Il2CppScheduleOne.Employees.EmployeeHome), false, false),
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.Employees.Employee), "CanWork", new Type[] {  }, typeof(bool), false, false),
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.Employees.Employee), "IsAnyWorkInProgress", new Type[] {  }, typeof(bool), false, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Employees.Packager), "configuration", typeof(global::Il2CppScheduleOne.Management.PackagerConfiguration), true, true, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Management.PackagerConfiguration), "AssignedStationCount", typeof(int), true, false, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPC), "GUID", typeof(global::Il2CppSystem.Guid), true, true, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPC), "LongDisplayName", typeof(string), true, false, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPC), "IsActive", typeof(bool), true, true, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPC), "Movement", typeof(global::Il2CppScheduleOne.NPCs.NPCMovement), true, true, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPCMovement), "CanMove", typeof(bool), true, false, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.PlayerSingleton<global::Il2CppScheduleOne.PlayerScripts.PlayerInventory>), "Instance", typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerInventory), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerInventory), "hotbarSlots", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.PlayerScripts.HotbarSlot>), true, true, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerInventory), "equippedSlot", typeof(global::Il2CppScheduleOne.PlayerScripts.HotbarSlot), true, false, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemInstance), "Definition", typeof(global::Il2CppScheduleOne.ItemFramework.ItemDefinition), true, false, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "ItemInstance", typeof(global::Il2CppScheduleOne.ItemFramework.ItemInstance), true, true, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "Quantity", typeof(int), true, false, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "IsLocked", typeof(bool), true, false, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "IsRemovalLocked", typeof(bool), true, true, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.QualityItemInstance), "Quality", typeof(global::Il2CppScheduleOne.ItemFramework.EQuality), true, true, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Product.ProductItemInstance), "AppliedPackaging", typeof(global::Il2CppScheduleOne.Product.Packaging.PackagingDefinition), true, false, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Product.ProductItemInstance), "Name", typeof(string), true, false, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Product.Packaging.PackagingDefinition), "Quantity", typeof(int), true, true, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Core.Items.Framework.BaseItemDefinition), "ID", typeof(string), true, false, false),
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "ChangeQuantity", new[] { typeof(int), typeof(bool) }, typeof(void), false, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Persistence.LoadManager), "IsGameLoaded", typeof(bool), true, true, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Persistence.LoadManager), "IsLoading", typeof(bool), true, true, false),
            new NativePropertyContract(c, typeof(global::S1API.Entities.Player), "Local", typeof(global::S1API.Entities.Player), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.Player), "Position", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "Find", new Type[] { typeof(string) }, typeof(global::UnityEngine.GameObject), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Transform), "Find", new Type[] { typeof(string) }, typeof(global::UnityEngine.Transform), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GameObject), "activeInHierarchy", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GameObject), "transform", typeof(global::UnityEngine.Transform), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Component), "gameObject", typeof(global::UnityEngine.GameObject), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Transform), "position", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Chapter3ArthurAppearance()
    {
        const string c = "Chapter3ArthurAppearance";
        return new NativeContract[]
        {
            new NativeConstructorContract(c, typeof(global::UnityEngine.Color32), new Type[] { typeof(byte), typeof(byte), typeof(byte), typeof(byte) }) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance },
            new NativeFieldContract(c, typeof(global::S1API.Entities.Appearances.AccessoryFields.Chest), "Blazer", typeof(string), true) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::S1API.Entities.Appearances.AccessoryFields.FacialHairAccessory), "Chevron", typeof(string), true) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::S1API.Entities.Appearances.AccessoryFields.Feet), "DressShoes", typeof(string), true) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::S1API.Entities.Appearances.AccessoryFields.Head), "FlatCap", typeof(string), true) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::S1API.Entities.Appearances.AccessoryFields.Neck), "GoldChain", typeof(string), true) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::S1API.Entities.Appearances.AccessoryFields.Waist), "Belt", typeof(string), true) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::S1API.Entities.Appearances.CustomizationFields.HairStyle), "BowlCut", typeof(string), true) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::S1API.Entities.Appearances.FaceLayerFields.Face), "Agitated", typeof(string), true) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder), "WithAppearanceDefaults", new Type[] { typeof(global::System.Action<global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder>) }, typeof(global::S1API.Entities.NPCPrefabBuilder), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "WithAccessoryLayer", new Type[] { typeof(string), typeof(global::UnityEngine.Color) }, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), false, false) { GenericArguments = new Type[] { typeof(global::S1API.Entities.Appearances.AccessoryFields.Chest) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "WithAccessoryLayer", new Type[] { typeof(string), typeof(global::UnityEngine.Color) }, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), false, false) { GenericArguments = new Type[] { typeof(global::S1API.Entities.Appearances.AccessoryFields.FacialHairAccessory) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "WithAccessoryLayer", new Type[] { typeof(string), typeof(global::UnityEngine.Color) }, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), false, false) { GenericArguments = new Type[] { typeof(global::S1API.Entities.Appearances.AccessoryFields.Feet) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "WithAccessoryLayer", new Type[] { typeof(string), typeof(global::UnityEngine.Color) }, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), false, false) { GenericArguments = new Type[] { typeof(global::S1API.Entities.Appearances.AccessoryFields.Head) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "WithAccessoryLayer", new Type[] { typeof(string), typeof(global::UnityEngine.Color) }, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), false, false) { GenericArguments = new Type[] { typeof(global::S1API.Entities.Appearances.AccessoryFields.Neck) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "WithAccessoryLayer", new Type[] { typeof(string), typeof(global::UnityEngine.Color) }, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), false, false) { GenericArguments = new Type[] { typeof(global::S1API.Entities.Appearances.AccessoryFields.Waist) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "WithBodyLayer", new Type[] { typeof(string), typeof(global::UnityEngine.Color) }, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "WithFaceLayer", new Type[] { typeof(string), typeof(global::UnityEngine.Color) }, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "WithFaceLayer", new Type[] { typeof(string), typeof(global::UnityEngine.Color) }, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), false, false) { GenericArguments = new Type[] { typeof(global::S1API.Entities.Appearances.FaceLayerFields.Face) }, LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "EyeballMaterialIdentifier", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "EyeBallTint", typeof(global::UnityEngine.Color), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "EyebrowRestingAngle", typeof(float), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "EyebrowRestingHeight", typeof(float), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "EyebrowScale", typeof(float), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "EyebrowThickness", typeof(float), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "Gender", typeof(float), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "HairColor", typeof(global::UnityEngine.Color), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "HairPath", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "Height", typeof(float), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "LeftEye", typeof((float topLidOpen, float bottomLidOpen)), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "LeftEyeLidColor", typeof(global::UnityEngine.Color), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "PupilDilation", typeof(float), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "RightEye", typeof((float topLidOpen, float bottomLidOpen)), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "RightEyeLidColor", typeof(global::UnityEngine.Color), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "SkinColor", typeof(global::UnityEngine.Color32), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder.AvatarDefaultsBuilder), "Weight", typeof(float), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Chapter3ArthurNpc()
    {
        const string c = "Chapter3ArthurNpc";
        return new NativeContract[]
        {
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPC), "ConfigurePrefab", new Type[] { typeof(global::S1API.Entities.NPCPrefabBuilder) }, typeof(void), false, false) { LookupFlags = NativeContract.AllMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPCPrefabBuilder), "WithIdentity", new Type[] { typeof(string), typeof(string), typeof(string) }, typeof(global::S1API.Entities.NPCPrefabBuilder), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPC), "IsPhysical", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
        }.Concat(SupplementChapter3ArthurNpc(c)).ToArray();
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Chapter3ArthurResponsePatch()
    {
        const string c = "Chapter3ArthurResponsePatch";
        return new NativeContract[]
        {
            new NativeConstructorContract(c, typeof(global::HarmonyLib.HarmonyMethod), new Type[] { typeof(global::System.Reflection.MethodInfo) }) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance },
            new NativeMethodContract(c, typeof(global::HarmonyLib.AccessTools), "Method", new Type[] { typeof(global::System.Type), typeof(string), typeof(global::System.Type[]), typeof(global::System.Type[]) }, typeof(global::System.Reflection.MethodInfo), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::HarmonyLib.Harmony), "Patch", new Type[] { typeof(global::System.Reflection.MethodBase), typeof(global::HarmonyLib.HarmonyMethod), typeof(global::HarmonyLib.HarmonyMethod), typeof(global::HarmonyLib.HarmonyMethod), typeof(global::HarmonyLib.HarmonyMethod), typeof(global::HarmonyLib.HarmonyMethod) }, typeof(global::System.Reflection.MethodInfo), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPC), "ID", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPCHealth), "_npc", typeof(global::Il2CppScheduleOne.NPCs.NPC), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.Responses.NPCResponses), "npc", typeof(global::Il2CppScheduleOne.NPCs.NPC), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        }.Concat(SupplementChapter3ArthurResponsePatch(c)).ToArray();
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Chapter3DayClockAdapter()
    {
        const string c = "Chapter3DayClockAdapter";
        return new NativeContract[]
        {
            new NativeFieldContract(c, typeof(global::S1API.GameTime.TimeManager), "OnDayPass", typeof(global::System.Action), true) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::S1API.GameTime.TimeManager), "OnWeekPass", typeof(global::System.Action), true) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "add_OnLoadComplete", new Type[] { typeof(global::System.Action) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "add_OnPreLoad", new Type[] { typeof(global::System.Action) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "add_OnPreSceneChange", new Type[] { typeof(global::System.Action) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "remove_OnLoadComplete", new Type[] { typeof(global::System.Action) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "remove_OnPreLoad", new Type[] { typeof(global::System.Action) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "remove_OnPreSceneChange", new Type[] { typeof(global::System.Action) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.GameTime.TimeManager), "ElapsedDays", typeof(int), true, false, true) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Chapter3JobQuest()
    {
        const string c = "Chapter3JobQuest";
        return new NativeContract[]
        {
            new NativeConstantContract(c, typeof(global::S1API.Quests.Constants.QuestState), "Active", typeof(global::S1API.Quests.Constants.QuestState), (int)1) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::S1API.Quests.Constants.QuestState), "Completed", typeof(global::S1API.Quests.Constants.QuestState), (int)2) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::S1API.Quests.Constants.QuestState), "Inactive", typeof(global::S1API.Quests.Constants.QuestState), (int)0) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstructorContract(c, typeof(global::UnityEngine.Vector3), new Type[] { typeof(float), typeof(float), typeof(float) }) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance },
            new NativeMethodContract(c, typeof(global::S1API.Quests.Quest), "AddEntry", new Type[] { typeof(string), typeof(global::UnityEngine.Vector3?) }, typeof(global::S1API.Quests.QuestEntry), false, false) { LookupFlags = NativeContract.AllMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "Begin", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "ClearPOI", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "Complete", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "SetState", new Type[] { typeof(global::S1API.Quests.Constants.QuestState) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.Quest), "Description", typeof(string), true, false, false) { LookupFlags = NativeContract.AllMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.Quest), "Title", typeof(string), true, false, false) { LookupFlags = NativeContract.AllMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.QuestEntry), "POIPosition", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.QuestEntry), "State", typeof(global::S1API.Quests.Constants.QuestState), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.QuestEntry), "Title", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        }.Concat(SupplementChapter3JobQuest(c)).ToArray();
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Chapter3OvernightLineAdapter()
    {
        const string c = "Chapter3OvernightLineAdapter";
        return new NativeContract[]
        {
            new NativeAssignableContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), typeof(global::Il2CppScheduleOne.UI.SleepMessage.SleepMessage), true),
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.NetworkSingleton<global::Il2CppScheduleOne.GameTime.SleepController>), typeof(global::Il2CppScheduleOne.GameTime.SleepController), true),
            new NativeConstructorContract(c, typeof(global::Il2CppScheduleOne.UI.SleepMessage.SleepMessage), new Type[] { typeof(string), typeof(float), typeof(int) }) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance },
            new NativeFieldContract(c, typeof(global::S1API.GameTime.TimeManager), "OnSleepStart", typeof(global::System.Action), true) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.GameTime.ISleepEvent), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.GameTime.ISleepEvent) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.GameTime.SleepController), "AddSleepEvent", new Type[] { typeof(global::Il2CppScheduleOne.GameTime.ISleepEvent) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "add_OnLoadComplete", new Type[] { typeof(global::System.Action) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "add_OnPreLoad", new Type[] { typeof(global::System.Action) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "add_OnPreSceneChange", new Type[] { typeof(global::System.Action) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "remove_OnLoadComplete", new Type[] { typeof(global::System.Action) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "remove_OnPreLoad", new Type[] { typeof(global::System.Action) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "remove_OnPreSceneChange", new Type[] { typeof(global::System.Action) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Object), "op_Equality", new Type[] { typeof(global::UnityEngine.Object), typeof(global::UnityEngine.Object) }, typeof(bool), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.NetworkSingleton<global::Il2CppScheduleOne.GameTime.SleepController>), "Instance", typeof(global::Il2CppScheduleOne.GameTime.SleepController), true, true, true) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Chapter3QaConsoleCommand()
    {
        const string c = "Chapter3QaConsoleCommand";
        return new NativeContract[]
        {
            new NativeMethodContract(c, typeof(global::S1API.Console.BaseConsoleCommand), "ExecuteCommand", new Type[] { typeof(global::System.Collections.Generic.List<string>) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Console.BaseConsoleCommand), "CommandDescription", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Console.BaseConsoleCommand), "CommandWord", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Console.BaseConsoleCommand), "ExampleUsage", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
        }.Concat(SupplementChapter3QaConsoleCommand(c)).ToArray();
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> LocalPressureHostLifecycleAdapter()
    {
        const string c = "LocalPressureHostLifecycleAdapter";
        return new NativeContract[]
        {
            new NativeAssignableContract(c, typeof(global::Il2CppFishNet.Object.NetworkBehaviour), typeof(global::Il2CppScheduleOne.PlayerScripts.Player), true),
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.NetworkSingleton<global::Il2CppScheduleOne.GameTime.TimeManager>), typeof(global::Il2CppScheduleOne.GameTime.TimeManager), true),
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.Singleton<global::Il2CppScheduleOne.Persistence.LoadManager>), typeof(global::Il2CppScheduleOne.Persistence.LoadManager), true),
            new NativeFieldContract(c, typeof(global::Il2CppScheduleOne.GameTime.GameDateTime), "elapsedDays", typeof(int), false) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::Il2CppScheduleOne.GameTime.GameDateTime), "time", typeof(int), false) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::S1API.GameTime.TimeManager), "OnSleepEnd", typeof(global::System.Action<int>), true) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.DelegateSupport), "ConvertDelegate", new Type[] { typeof(global::System.Delegate) }, typeof(global::Il2CppSystem.Action), true, false) { GenericArguments = new Type[] { typeof(global::Il2CppSystem.Action) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.GameTime.GameDateTime), "GetMinSum", new Type[] {  }, typeof(int), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.GameTime.TimeManager), "GetDateTime", new Type[] {  }, typeof(global::Il2CppScheduleOne.GameTime.GameDateTime), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "add_OnLoadComplete", new Type[] { typeof(global::System.Action) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "add_OnPreLoad", new Type[] { typeof(global::System.Action) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "add_OnPreSceneChange", new Type[] { typeof(global::System.Action) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "add_OnSaveComplete", new Type[] { typeof(global::System.Action) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "add_OnSaveStart", new Type[] { typeof(global::System.Action) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "remove_OnLoadComplete", new Type[] { typeof(global::System.Action) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "remove_OnPreLoad", new Type[] { typeof(global::System.Action) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "remove_OnPreSceneChange", new Type[] { typeof(global::System.Action) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "remove_OnSaveComplete", new Type[] { typeof(global::System.Action) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "remove_OnSaveStart", new Type[] { typeof(global::System.Action) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppFishNet.InstanceFinder), "ClientManager", typeof(global::Il2CppFishNet.Managing.Client.ClientManager), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppFishNet.InstanceFinder), "ServerManager", typeof(global::Il2CppFishNet.Managing.Server.ServerManager), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppFishNet.Managing.Client.ClientManager), "Started", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppFishNet.Object.NetworkBehaviour), "IsServerInitialized", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.NetworkSingleton<global::Il2CppScheduleOne.GameTime.TimeManager>), "Instance", typeof(global::Il2CppScheduleOne.GameTime.TimeManager), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.Singleton<global::Il2CppScheduleOne.Persistence.LoadManager>), "Instance", typeof(global::Il2CppScheduleOne.Persistence.LoadManager), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.GameTime.TimeManager), "onHourPass", typeof(global::Il2CppSystem.Action), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Persistence.LoadManager), "LoadedGameFolderPath", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.Player), "Connection", typeof(global::Il2CppFishNet.Connection.NetworkConnection), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.Player), "IsLocalPlayer", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.Player), "PlayerCode", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.Player), "PlayerList", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.PlayerScripts.Player>), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.GameTime.TimeManager), "SleepInProgress", typeof(bool), true, false, true) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> MultiplayerQaConsoleCommand()
    {
        const string c = "MultiplayerQaConsoleCommand";
        return new NativeContract[]
        {
            new NativeMethodContract(c, typeof(global::S1API.Console.BaseConsoleCommand), "ExecuteCommand", new Type[] { typeof(global::System.Collections.Generic.List<string>) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppFishNet.InstanceFinder), "ClientManager", typeof(global::Il2CppFishNet.Managing.Client.ClientManager), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppFishNet.InstanceFinder), "ServerManager", typeof(global::Il2CppFishNet.Managing.Server.ServerManager), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppFishNet.Managing.Client.ClientManager), "Started", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.Player), "PlayerList", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.PlayerScripts.Player>), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Console.BaseConsoleCommand), "CommandDescription", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Console.BaseConsoleCommand), "CommandWord", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Console.BaseConsoleCommand), "ExampleUsage", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> OcRelease1PhoneCallDefinition()
    {
        const string c = "OcRelease1PhoneCallDefinition";
        return new NativeContract[]
        {
            new NativeConstructorContract(c, typeof(global::S1API.PhoneCalls.PhoneCallDefinition), new Type[] { typeof(string), typeof(global::UnityEngine.Sprite) }) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance },
            new NativeFieldContract(c, typeof(global::S1API.PhoneCalls.PhoneCallDefinition), "S1PhoneCallData", typeof(global::Il2CppScheduleOne.ScriptableObjects.PhoneCallData), false) { LookupFlags = NativeContract.AllMembers },
            new NativeMethodContract(c, typeof(global::S1API.PhoneCalls.PhoneCallDefinition), "AddStage", new Type[] { typeof(string) }, typeof(global::S1API.PhoneCalls.CallStageEntry), false, false) { LookupFlags = NativeContract.AllMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ScriptableObjects.CallerID), "Name", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ScriptableObjects.PhoneCallData), "CallerID", typeof(global::Il2CppScheduleOne.ScriptableObjects.CallerID), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ScriptableObjects.PhoneCallData), "Stages", typeof(global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<global::Il2CppScheduleOne.ScriptableObjects.PhoneCallData.Stage>), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ScriptableObjects.PhoneCallData.Stage), "_text", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        }.Concat(SupplementOcRelease1PhoneCallDefinition(c)).ToArray();
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Release1ChiefCampbellNpc()
    {
        const string c = "Release1ChiefCampbellNpc";
        return new NativeContract[]
        {
            new NativeConstructorContract(c, typeof(global::S1API.Entities.NPC), new Type[] { typeof(string), typeof(string), typeof(string), typeof(global::UnityEngine.Sprite) }) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPC), "Get", new Type[] { typeof(string) }, typeof(global::S1API.Entities.NPC), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPC), "OnResponseLoaded", new Type[] { typeof(global::S1API.Messaging.Response) }, typeof(void), false, false) { LookupFlags = NativeContract.AllMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPC), "RefreshMessagingIcons", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPC), "Icon", typeof(global::UnityEngine.Sprite), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Messaging.Response), "Label", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Release1DecisionPromptHost()
    {
        const string c = "Release1DecisionPromptHost";
        return new NativeContract[]
        {
            new NativeConstructorContract(c, typeof(global::UnityEngine.GUIStyle), new Type[] { typeof(global::UnityEngine.GUIStyle) }) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstructorContract(c, typeof(global::UnityEngine.Rect), new Type[] { typeof(float), typeof(float), typeof(float), typeof(float) }) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstructorContract(c, typeof(global::UnityEngine.RectOffset), new Type[] { typeof(int), typeof(int), typeof(int), typeof(int) }) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.GUI), "Box", new Type[] { typeof(global::UnityEngine.Rect), typeof(string), typeof(global::UnityEngine.GUIStyle) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.GUI), "Button", new Type[] { typeof(global::UnityEngine.Rect), typeof(string), typeof(global::UnityEngine.GUIStyle) }, typeof(bool), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Mathf), "Max", new Type[] { typeof(float), typeof(float) }, typeof(float), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Mathf), "Min", new Type[] { typeof(float), typeof(float) }, typeof(float), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Color), "white", typeof(global::UnityEngine.Color), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GUI), "skin", typeof(global::UnityEngine.GUISkin), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GUISkin), "box", typeof(global::UnityEngine.GUIStyle), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GUISkin), "button", typeof(global::UnityEngine.GUIStyle), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GUIStyle), "fontSize", typeof(int), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GUIStyle), "normal", typeof(global::UnityEngine.GUIStyleState), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GUIStyle), "padding", typeof(global::UnityEngine.RectOffset), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GUIStyle), "wordWrap", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GUIStyleState), "textColor", typeof(global::UnityEngine.Color), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Rect), "width", typeof(float), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Rect), "x", typeof(float), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Rect), "yMax", typeof(float), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Screen), "height", typeof(int), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Screen), "width", typeof(int), true, false, true) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Chapter4Board()
    {
        const string c = "Chapter4Board";
        return new NativeContract[]
        {
            new NativeConstructorContract(c, typeof(global::UnityEngine.Color), new Type[] { typeof(float), typeof(float), typeof(float), typeof(float) }) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance },
            new NativePropertyContract(c, typeof(global::UnityEngine.GUIStyleState), "background", typeof(global::UnityEngine.Texture2D), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GUI), "color", typeof(global::UnityEngine.Color), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Texture2D), "whiteTexture", typeof(global::UnityEngine.Texture2D), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GUISkin), "label", typeof(global::UnityEngine.GUIStyle), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GUIStyle), "alignment", typeof(global::UnityEngine.TextAnchor), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.TextAnchor), "MiddleCenter", typeof(global::UnityEngine.TextAnchor), (int)4) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Release1DecisionPromptUnityPlatform()
    {
        const string c = "Release1DecisionPromptUnityPlatform";
        return new NativeContract[]
        {
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.PlayerSingleton<global::Il2CppScheduleOne.PlayerScripts.PlayerCamera>), typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerCamera), true),
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.PlayerSingleton<global::Il2CppScheduleOne.UI.Phone.Phone>), typeof(global::Il2CppScheduleOne.UI.Phone.Phone), true),
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.Singleton<global::Il2CppScheduleOne.UI.PauseMenu>), typeof(global::Il2CppScheduleOne.UI.PauseMenu), true),
            new NativeConstantContract(c, typeof(global::UnityEngine.CursorLockMode), "Confined", typeof(global::UnityEngine.CursorLockMode), (int)2) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.CursorLockMode), "Locked", typeof(global::UnityEngine.CursorLockMode), (int)1) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.CursorLockMode), "None", typeof(global::UnityEngine.CursorLockMode), (int)0) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "Escape", typeof(global::UnityEngine.KeyCode), (int)27) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "F7", typeof(global::UnityEngine.KeyCode), (int)288) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "KeypadEnter", typeof(global::UnityEngine.KeyCode), (int)271) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "N", typeof(global::UnityEngine.KeyCode), (int)110) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "Return", typeof(global::UnityEngine.KeyCode), (int)13) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerCamera), "AddActiveUIElement", new Type[] { typeof(string) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerCamera), "FreeMouse", new Type[] { typeof(bool) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerCamera), "LockMouse", new Type[] { typeof(bool) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerCamera), "RemoveActiveUIElement", new Type[] { typeof(string) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerCamera), "SetCanLook", new Type[] { typeof(bool) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerCamera), "FreeCamEnabled", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.UI.HUD), "canvas", typeof(global::UnityEngine.Canvas), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerCamera), "transformOverriden", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Camera), "fieldOfView", typeof(float), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Camera), "nearClipPlane", typeof(float), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Transform), "right", typeof(global::UnityEngine.Vector3), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerCamera), "OverrideTransform", new Type[] { typeof(global::UnityEngine.Vector3), typeof(global::UnityEngine.Quaternion), typeof(float), typeof(bool) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerCamera), "StopTransformOverride", new Type[] { typeof(float), typeof(bool), typeof(bool) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Input), "GetKeyDown", new Type[] { typeof(global::UnityEngine.KeyCode) }, typeof(bool), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.PlayerSingleton<global::Il2CppScheduleOne.PlayerScripts.PlayerCamera>), "Instance", typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerCamera), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.PlayerSingleton<global::Il2CppScheduleOne.PlayerScripts.PlayerCamera>), "InstanceExists", typeof(bool), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.PlayerSingleton<global::Il2CppScheduleOne.UI.Phone.Phone>), "Instance", typeof(global::Il2CppScheduleOne.UI.Phone.Phone), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.PlayerSingleton<global::Il2CppScheduleOne.UI.Phone.Phone>), "InstanceExists", typeof(bool), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.Singleton<global::Il2CppScheduleOne.UI.PauseMenu>), "Instance", typeof(global::Il2CppScheduleOne.UI.PauseMenu), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.Singleton<global::Il2CppScheduleOne.UI.PauseMenu>), "InstanceExists", typeof(bool), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.UI.PauseMenu), "IsPaused", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.UI.Phone.Phone), "IsOpen", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Cursor), "lockState", typeof(global::UnityEngine.CursorLockMode), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Cursor), "visible", typeof(bool), true, true, true) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Release1PayphoneBanner()
    {
        const string c = "Release1PayphoneBanner";
        return new NativeContract[]
        {
            new NativeConstructorContract(c, typeof(global::UnityEngine.GUIStyle), new Type[] { typeof(global::UnityEngine.GUIStyle) }) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance },
            new NativeConstructorContract(c, typeof(global::UnityEngine.Rect), new Type[] { typeof(float), typeof(float), typeof(float), typeof(float) }) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance },
            new NativeConstructorContract(c, typeof(global::UnityEngine.RectOffset), new Type[] { typeof(int), typeof(int), typeof(int), typeof(int) }) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance },
            new NativeMethodContract(c, typeof(global::UnityEngine.GUI), "Box", new Type[] { typeof(global::UnityEngine.Rect), typeof(string), typeof(global::UnityEngine.GUIStyle) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Mathf), "Max", new Type[] { typeof(float), typeof(float) }, typeof(float), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Mathf), "Min", new Type[] { typeof(float), typeof(float) }, typeof(float), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Color), "white", typeof(global::UnityEngine.Color), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GUI), "skin", typeof(global::UnityEngine.GUISkin), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GUISkin), "box", typeof(global::UnityEngine.GUIStyle), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GUIStyle), "fontSize", typeof(int), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GUIStyle), "normal", typeof(global::UnityEngine.GUIStyleState), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GUIStyle), "padding", typeof(global::UnityEngine.RectOffset), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GUIStyle), "wordWrap", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GUIStyleState), "textColor", typeof(global::UnityEngine.Color), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Screen), "width", typeof(int), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Time), "unscaledTime", typeof(float), true, false, true) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Release1KeepTheLightsOffQuest()
    {
        const string c = "Release1KeepTheLightsOffQuest";
        return new NativeContract[]
        {
            new NativeConstantContract(c, typeof(global::S1API.Quests.Constants.QuestState), "Active", typeof(global::S1API.Quests.Constants.QuestState), (int)1) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::S1API.Quests.Constants.QuestState), "Completed", typeof(global::S1API.Quests.Constants.QuestState), (int)2) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::S1API.Quests.Constants.QuestState), "Inactive", typeof(global::S1API.Quests.Constants.QuestState), (int)0) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstructorContract(c, typeof(global::UnityEngine.Vector3), new Type[] { typeof(float), typeof(float), typeof(float) }) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance },
            new NativeMethodContract(c, typeof(global::S1API.Quests.Quest), "AddEntry", new Type[] { typeof(string), typeof(global::UnityEngine.Vector3?) }, typeof(global::S1API.Quests.QuestEntry), false, false) { LookupFlags = NativeContract.AllMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "Begin", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "ClearPOI", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "Complete", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "SetState", new Type[] { typeof(global::S1API.Quests.Constants.QuestState) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.Quest), "Description", typeof(string), true, false, false) { LookupFlags = NativeContract.AllMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.Quest), "Title", typeof(string), true, false, false) { LookupFlags = NativeContract.AllMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.QuestEntry), "POIPosition", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.QuestEntry), "State", typeof(global::S1API.Quests.Constants.QuestState), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.QuestEntry), "Title", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        }.Concat(SupplementRelease1KeepTheLightsOffQuest(c)).ToArray();
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Release1LockdownGatePatch()
    {
        const string c = "Release1LockdownGatePatch";
        return new NativeContract[]
        {
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.NetworkSingleton<global::Il2CppScheduleOne.GameTime.TimeManager>), typeof(global::Il2CppScheduleOne.GameTime.TimeManager), true),
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.NetworkSingleton<global::Il2CppScheduleOne.Law.CurfewManager>), typeof(global::Il2CppScheduleOne.Law.CurfewManager), true),
            new NativeConstructorContract(c, typeof(global::HarmonyLib.HarmonyMethod), new Type[] { typeof(global::System.Reflection.MethodInfo) }) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance },
            new NativeMethodContract(c, typeof(global::HarmonyLib.AccessTools), "Method", new Type[] { typeof(global::System.Type), typeof(string), typeof(global::System.Type[]), typeof(global::System.Type[]) }, typeof(global::System.Reflection.MethodInfo), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::HarmonyLib.AccessTools), "PropertySetter", new Type[] { typeof(global::System.Type), typeof(string) }, typeof(global::System.Reflection.MethodInfo), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::HarmonyLib.Harmony), "Patch", new Type[] { typeof(global::System.Reflection.MethodBase), typeof(global::HarmonyLib.HarmonyMethod), typeof(global::HarmonyLib.HarmonyMethod), typeof(global::HarmonyLib.HarmonyMethod), typeof(global::HarmonyLib.HarmonyMethod), typeof(global::HarmonyLib.HarmonyMethod) }, typeof(global::System.Reflection.MethodInfo), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.Law.CurfewManager), "Disable", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.Law.CurfewManager), "Enable", new Type[] { typeof(global::Il2CppFishNet.Connection.NetworkConnection) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.NetworkSingleton<global::Il2CppScheduleOne.GameTime.TimeManager>), "Instance", typeof(global::Il2CppScheduleOne.GameTime.TimeManager), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.NetworkSingleton<global::Il2CppScheduleOne.Law.CurfewManager>), "Instance", typeof(global::Il2CppScheduleOne.Law.CurfewManager), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.GameTime.TimeManager), "CurrentTime", typeof(int), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Law.CurfewManager), "IsCurrentlyActive", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Law.CurfewManager), "IsEnabled", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Law.CurfewManager), "IsHardCurfewActive", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.Player), "Connection", typeof(global::Il2CppFishNet.Connection.NetworkConnection), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.Player), "Local", typeof(global::Il2CppScheduleOne.PlayerScripts.Player), true, true, true) { LookupFlags = NativeContract.PublicMembers },
        }.Concat(SupplementRelease1LockdownGatePatch(c)).ToArray();
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Release1NellNpc()
    {
        const string c = "Release1NellNpc";
        return new NativeContract[]
        {
            new NativeConstructorContract(c, typeof(global::S1API.Entities.NPC), new Type[] { typeof(string), typeof(string), typeof(string), typeof(global::UnityEngine.Sprite) }) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPC), "Get", new Type[] { typeof(string) }, typeof(global::S1API.Entities.NPC), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPC), "OnResponseLoaded", new Type[] { typeof(global::S1API.Messaging.Response) }, typeof(void), false, false) { LookupFlags = NativeContract.AllMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPC), "RefreshMessagingIcons", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPC), "Icon", typeof(global::UnityEngine.Sprite), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Messaging.Response), "Label", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Release1NellPortraitNpcIdPreference()
    {
        const string c = "Release1NellPortraitNpcIdPreference";
        return new NativeContract[]
        {
            new NativeMethodContract(c, typeof(global::MelonLoader.MelonPreferences), "CreateCategory", new Type[] { typeof(string) }, typeof(global::MelonLoader.MelonPreferences_Category), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::MelonLoader.MelonPreferences), "GetCategory", new Type[] { typeof(string) }, typeof(global::MelonLoader.MelonPreferences_Category), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::MelonLoader.MelonPreferences_Category), "CreateEntry", new Type[] { typeof(string), typeof(string), typeof(string), typeof(string), typeof(bool), typeof(bool), typeof(global::MelonLoader.Preferences.ValueValidator), typeof(string) }, typeof(global::MelonLoader.MelonPreferences_Entry<string>), false, false) { GenericArguments = new Type[] { typeof(string) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::MelonLoader.MelonPreferences_Category), "GetEntry", new Type[] { typeof(string) }, typeof(global::MelonLoader.MelonPreferences_Entry<string>), false, false) { GenericArguments = new Type[] { typeof(string) }, LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::MelonLoader.MelonPreferences_Entry<string>), "Value", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Release1PresentationModePreference()
    {
        const string c = "Release1PresentationModePreference";
        return new NativeContract[]
        {
            new NativeMethodContract(c, typeof(global::MelonLoader.MelonPreferences), "CreateCategory", new Type[] { typeof(string) }, typeof(global::MelonLoader.MelonPreferences_Category), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::MelonLoader.MelonPreferences), "GetCategory", new Type[] { typeof(string) }, typeof(global::MelonLoader.MelonPreferences_Category), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::MelonLoader.MelonPreferences_Category), "CreateEntry", new Type[] { typeof(string), typeof(string), typeof(string), typeof(string), typeof(bool), typeof(bool), typeof(global::MelonLoader.Preferences.ValueValidator), typeof(string) }, typeof(global::MelonLoader.MelonPreferences_Entry<string>), false, false) { GenericArguments = new Type[] { typeof(string) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::MelonLoader.MelonPreferences_Category), "GetEntry", new Type[] { typeof(string) }, typeof(global::MelonLoader.MelonPreferences_Entry<string>), false, false) { GenericArguments = new Type[] { typeof(string) }, LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::MelonLoader.MelonPreferences_Entry<string>), "Value", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Release1QuestPersistencePolicyPreference()
    {
        const string c = "Release1QuestPersistencePolicyPreference";
        return new NativeContract[]
        {
            new NativeMethodContract(c, typeof(global::MelonLoader.MelonPreferences), "CreateCategory", new Type[] { typeof(string) }, typeof(global::MelonLoader.MelonPreferences_Category), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::MelonLoader.MelonPreferences), "GetCategory", new Type[] { typeof(string) }, typeof(global::MelonLoader.MelonPreferences_Category), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::MelonLoader.MelonPreferences_Category), "CreateEntry", new Type[] { typeof(string), typeof(string), typeof(string), typeof(string), typeof(bool), typeof(bool), typeof(global::MelonLoader.Preferences.ValueValidator), typeof(string) }, typeof(global::MelonLoader.MelonPreferences_Entry<string>), false, false) { GenericArguments = new Type[] { typeof(string) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::MelonLoader.MelonPreferences_Category), "GetEntry", new Type[] { typeof(string) }, typeof(global::MelonLoader.MelonPreferences_Entry<string>), false, false) { GenericArguments = new Type[] { typeof(string) }, LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::MelonLoader.MelonPreferences_Entry<string>), "Value", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Release1ChiefPortraitNpcIdPreference()
    {
        const string c = "Release1ChiefPortraitNpcIdPreference";
        return new NativeContract[]
        {
            new NativeMethodContract(c, typeof(global::MelonLoader.MelonPreferences), "CreateCategory", new Type[] { typeof(string) }, typeof(global::MelonLoader.MelonPreferences_Category), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::MelonLoader.MelonPreferences), "GetCategory", new Type[] { typeof(string) }, typeof(global::MelonLoader.MelonPreferences_Category), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::MelonLoader.MelonPreferences_Category), "CreateEntry", new Type[] { typeof(string), typeof(string), typeof(string), typeof(string), typeof(bool), typeof(bool), typeof(global::MelonLoader.Preferences.ValueValidator), typeof(string) }, typeof(global::MelonLoader.MelonPreferences_Entry<string>), false, false) { GenericArguments = new Type[] { typeof(string) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::MelonLoader.MelonPreferences_Category), "GetEntry", new Type[] { typeof(string) }, typeof(global::MelonLoader.MelonPreferences_Entry<string>), false, false) { GenericArguments = new Type[] { typeof(string) }, LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::MelonLoader.MelonPreferences_Entry<string>), "Value", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Release1ProtectionGatePatch()
    {
        const string c = "Release1ProtectionGatePatch";
        return new NativeContract[]
        {
            new NativeAssignableContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), typeof(global::Il2CppScheduleOne.PlayerScripts.Player), true),
            new NativeConstructorContract(c, typeof(global::HarmonyLib.HarmonyMethod), new Type[] { typeof(global::System.Reflection.MethodInfo) }) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance },
            new NativeMethodContract(c, typeof(global::HarmonyLib.AccessTools), "Method", new Type[] { typeof(global::System.Type), typeof(string), typeof(global::System.Type[]), typeof(global::System.Type[]) }, typeof(global::System.Reflection.MethodInfo), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::HarmonyLib.Harmony), "Patch", new Type[] { typeof(global::System.Reflection.MethodBase), typeof(global::HarmonyLib.HarmonyMethod), typeof(global::HarmonyLib.HarmonyMethod), typeof(global::HarmonyLib.HarmonyMethod), typeof(global::HarmonyLib.HarmonyMethod), typeof(global::HarmonyLib.HarmonyMethod) }, typeof(global::System.Reflection.MethodInfo), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "Pointer", typeof(nint), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Law.PatrolInstance), "Route", typeof(global::Il2CppScheduleOne.NPCs.Behaviour.FootPatrolRoute), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Law.VehiclePatrolInstance), "Route", typeof(global::Il2CppScheduleOne.NPCs.Behaviour.VehiclePatrolRoute), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.Behaviour.CallPoliceBehaviour), "Target", typeof(global::Il2CppScheduleOne.PlayerScripts.Player), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.Behaviour.FootPatrolRoute), "RouteName", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.Behaviour.VehiclePatrolRoute), "RouteName", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.Player), "Local", typeof(global::Il2CppScheduleOne.PlayerScripts.Player), true, true, true) { LookupFlags = NativeContract.PublicMembers },
        }.Concat(SupplementRelease1ProtectionGatePatch(c)).ToArray();
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Release1RoomWithNoNameQuest()
    {
        const string c = "Release1RoomWithNoNameQuest";
        return new NativeContract[]
        {
            new NativeConstantContract(c, typeof(global::S1API.Quests.Constants.QuestState), "Active", typeof(global::S1API.Quests.Constants.QuestState), (int)1) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::S1API.Quests.Constants.QuestState), "Completed", typeof(global::S1API.Quests.Constants.QuestState), (int)2) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::S1API.Quests.Constants.QuestState), "Inactive", typeof(global::S1API.Quests.Constants.QuestState), (int)0) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstructorContract(c, typeof(global::UnityEngine.Vector3), new Type[] { typeof(float), typeof(float), typeof(float) }) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance },
            new NativeMethodContract(c, typeof(global::S1API.Quests.Quest), "AddEntry", new Type[] { typeof(string), typeof(global::UnityEngine.Vector3?) }, typeof(global::S1API.Quests.QuestEntry), false, false) { LookupFlags = NativeContract.AllMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "Begin", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "ClearPOI", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "Complete", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "SetState", new Type[] { typeof(global::S1API.Quests.Constants.QuestState) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.Quest), "Description", typeof(string), true, false, false) { LookupFlags = NativeContract.AllMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.Quest), "Title", typeof(string), true, false, false) { LookupFlags = NativeContract.AllMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.QuestEntry), "POIPosition", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.QuestEntry), "State", typeof(global::S1API.Quests.Constants.QuestState), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.QuestEntry), "Title", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        }.Concat(SupplementRelease1RoomWithNoNameQuest(c)).ToArray();
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Release1ShortNoticeQuest()
    {
        const string c = "Release1ShortNoticeQuest";
        return new NativeContract[]
        {
            new NativeConstantContract(c, typeof(global::S1API.Quests.Constants.QuestState), "Active", typeof(global::S1API.Quests.Constants.QuestState), (int)1) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::S1API.Quests.Constants.QuestState), "Completed", typeof(global::S1API.Quests.Constants.QuestState), (int)2) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::S1API.Quests.Constants.QuestState), "Inactive", typeof(global::S1API.Quests.Constants.QuestState), (int)0) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstructorContract(c, typeof(global::UnityEngine.Vector3), new Type[] { typeof(float), typeof(float), typeof(float) }) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance },
            new NativeMethodContract(c, typeof(global::S1API.Quests.Quest), "AddEntry", new Type[] { typeof(string), typeof(global::UnityEngine.Vector3?) }, typeof(global::S1API.Quests.QuestEntry), false, false) { LookupFlags = NativeContract.AllMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "Begin", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "ClearPOI", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "Complete", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "SetState", new Type[] { typeof(global::S1API.Quests.Constants.QuestState) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.Quest), "Description", typeof(string), true, false, false) { LookupFlags = NativeContract.AllMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.Quest), "Title", typeof(string), true, false, false) { LookupFlags = NativeContract.AllMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.QuestEntry), "POIPosition", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.QuestEntry), "State", typeof(global::S1API.Quests.Constants.QuestState), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.QuestEntry), "Title", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        }.Concat(SupplementRelease1ShortNoticeQuest(c)).ToArray();
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Release1SmallCourtesyQuest()
    {
        const string c = "Release1SmallCourtesyQuest";
        return new NativeContract[]
        {
            new NativeConstantContract(c, typeof(global::S1API.Quests.Constants.QuestState), "Active", typeof(global::S1API.Quests.Constants.QuestState), (int)1) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::S1API.Quests.Constants.QuestState), "Completed", typeof(global::S1API.Quests.Constants.QuestState), (int)2) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::S1API.Quests.Constants.QuestState), "Inactive", typeof(global::S1API.Quests.Constants.QuestState), (int)0) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstructorContract(c, typeof(global::UnityEngine.Vector3), new Type[] { typeof(float), typeof(float), typeof(float) }) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance },
            new NativeMethodContract(c, typeof(global::S1API.Quests.Quest), "AddEntry", new Type[] { typeof(string), typeof(global::UnityEngine.Vector3?) }, typeof(global::S1API.Quests.QuestEntry), false, false) { LookupFlags = NativeContract.AllMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "Begin", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "ClearPOI", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "Complete", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "SetState", new Type[] { typeof(global::S1API.Quests.Constants.QuestState) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.Quest), "Description", typeof(string), true, false, false) { LookupFlags = NativeContract.AllMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.Quest), "Title", typeof(string), true, false, false) { LookupFlags = NativeContract.AllMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.QuestEntry), "POIPosition", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.QuestEntry), "State", typeof(global::S1API.Quests.Constants.QuestState), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.QuestEntry), "Title", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        }.Concat(SupplementRelease1SmallCourtesyQuest(c)).ToArray();
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Release1TheEnvelopeQuest()
    {
        const string c = "Release1TheEnvelopeQuest";
        return new NativeContract[]
        {
            new NativeConstantContract(c, typeof(global::S1API.Quests.Constants.QuestState), "Active", typeof(global::S1API.Quests.Constants.QuestState), (int)1) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::S1API.Quests.Constants.QuestState), "Completed", typeof(global::S1API.Quests.Constants.QuestState), (int)2) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::S1API.Quests.Constants.QuestState), "Inactive", typeof(global::S1API.Quests.Constants.QuestState), (int)0) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstructorContract(c, typeof(global::UnityEngine.Vector3), new Type[] { typeof(float), typeof(float), typeof(float) }) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance },
            new NativeMethodContract(c, typeof(global::S1API.Quests.Quest), "AddEntry", new Type[] { typeof(string), typeof(global::UnityEngine.Vector3?) }, typeof(global::S1API.Quests.QuestEntry), false, false) { LookupFlags = NativeContract.AllMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "Begin", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "ClearPOI", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "Complete", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "SetState", new Type[] { typeof(global::S1API.Quests.Constants.QuestState) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.Quest), "Description", typeof(string), true, false, false) { LookupFlags = NativeContract.AllMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.Quest), "Title", typeof(string), true, false, false) { LookupFlags = NativeContract.AllMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.QuestEntry), "POIPosition", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.QuestEntry), "State", typeof(global::S1API.Quests.Constants.QuestState), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.QuestEntry), "Title", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        }.Concat(SupplementRelease1TheEnvelopeQuest(c)).ToArray();
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Release1WrongAddressQuest()
    {
        const string c = "Release1WrongAddressQuest";
        return new NativeContract[]
        {
            new NativeConstantContract(c, typeof(global::S1API.Quests.Constants.QuestState), "Active", typeof(global::S1API.Quests.Constants.QuestState), (int)1) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::S1API.Quests.Constants.QuestState), "Completed", typeof(global::S1API.Quests.Constants.QuestState), (int)2) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::S1API.Quests.Constants.QuestState), "Inactive", typeof(global::S1API.Quests.Constants.QuestState), (int)0) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstructorContract(c, typeof(global::UnityEngine.Vector3), new Type[] { typeof(float), typeof(float), typeof(float) }) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance },
            new NativeMethodContract(c, typeof(global::S1API.Quests.Quest), "AddEntry", new Type[] { typeof(string), typeof(global::UnityEngine.Vector3?) }, typeof(global::S1API.Quests.QuestEntry), false, false) { LookupFlags = NativeContract.AllMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "Begin", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "ClearPOI", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "Complete", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestEntry), "SetState", new Type[] { typeof(global::S1API.Quests.Constants.QuestState) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.Quest), "Description", typeof(string), true, false, false) { LookupFlags = NativeContract.AllMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.Quest), "Title", typeof(string), true, false, false) { LookupFlags = NativeContract.AllMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.QuestEntry), "POIPosition", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.QuestEntry), "State", typeof(global::S1API.Quests.Constants.QuestState), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Quests.QuestEntry), "Title", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        }.Concat(SupplementRelease1WrongAddressQuest(c)).ToArray();
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> S1ApiChapter3ArthurPhone()
    {
        const string c = "S1ApiChapter3ArthurPhone";
        return new NativeContract[]
        {
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.Singleton<global::Il2CppScheduleOne.Calling.CallManager>), typeof(global::Il2CppScheduleOne.Calling.CallManager), true),
            new NativeMethodContract(c, typeof(global::S1API.PhoneCalls.CallManager), "QueueCall", new Type[] { typeof(global::S1API.PhoneCalls.PhoneCallDefinition) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Object), "op_Inequality", new Type[] { typeof(global::UnityEngine.Object), typeof(global::UnityEngine.Object) }, typeof(bool), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.Singleton<global::Il2CppScheduleOne.Calling.CallManager>), "Instance", typeof(global::Il2CppScheduleOne.Calling.CallManager), true, true, true) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> S1ApiChapter3ArthurRuntime()
    {
        const string c = "S1ApiChapter3ArthurRuntime";
        return new NativeContract[]
        {
            new NativeAssignableContract(c, typeof(global::UnityEngine.Behaviour), typeof(global::UnityEngine.AI.NavMeshAgent), true),
            new NativeConstructorContract(c, typeof(global::UnityEngine.Vector3), new Type[] { typeof(float), typeof(float), typeof(float) }) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance },
            new NativeFieldContract(c, typeof(global::S1API.Entities.NPC), "All", typeof(global::System.Collections.Generic.List<global::S1API.Entities.NPC>), true) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::UnityEngine.AI.NavMesh), "AllAreas", typeof(int), true) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::UnityEngine.Mathf), "PI", typeof(float), true) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::UnityEngine.Vector3), "x", typeof(float), false) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::UnityEngine.Vector3), "y", typeof(float), false) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::UnityEngine.Vector3), "z", typeof(float), false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.Avatar.AvatarObjectLibrary), "TryGetAvatarObjectById", new Type[] { typeof(string), typeof(global::Il2CppScheduleOne.Core.Avatar.AvatarObject).MakeByRefType() }, typeof(bool), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPC), "SetAnimationTrigger", new Type[] { typeof(string) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPC), "SetVisible", new Type[] { typeof(bool), typeof(bool) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPCMovement), "SetAgentEnabled", new Type[] { typeof(bool) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPCMovement), "SetGravityMultiplier", new Type[] { typeof(float) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPC), "Get", new Type[] { typeof(string) }, typeof(global::S1API.Entities.NPC), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPC), "Goto", new Type[] { typeof(global::UnityEngine.Vector3) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPCDialogue), "ShowWorldText", new Type[] { typeof(string), typeof(float) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPCMovement), "CanGetTo", new Type[] { typeof(global::UnityEngine.Vector3) }, typeof(bool), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPCMovement), "CanGetTo", new Type[] { typeof(global::UnityEngine.Vector3), typeof(float) }, typeof(bool), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPCMovement), "FacePoint", new Type[] { typeof(global::UnityEngine.Vector3) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPCMovement), "Stop", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.AI.NavMesh), "SamplePosition", new Type[] { typeof(global::UnityEngine.Vector3), typeof(global::UnityEngine.AI.NavMeshHit).MakeByRefType(), typeof(float), typeof(int) }, typeof(bool), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "Find", new Type[] { typeof(string) }, typeof(global::UnityEngine.GameObject), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "GetComponent", new Type[] {  }, typeof(global::Il2CppFishNet.Object.NetworkObject), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppFishNet.Object.NetworkObject) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "GetComponent", new Type[] {  }, typeof(global::Il2CppScheduleOne.AvatarFramework.Accessory), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.AvatarFramework.Accessory) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "GetComponent", new Type[] {  }, typeof(global::Il2CppScheduleOne.NPCs.NPC), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.NPCs.NPC) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "GetComponentsInChildren", new Type[] { typeof(bool) }, typeof(global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppArrayBase<global::UnityEngine.AI.NavMeshAgent>), false, false) { GenericArguments = new Type[] { typeof(global::UnityEngine.AI.NavMeshAgent) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "SetActive", new Type[] { typeof(bool) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Mathf), "Cos", new Type[] { typeof(float) }, typeof(float), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Mathf), "Sin", new Type[] { typeof(float) }, typeof(float), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Object), "Destroy", new Type[] { typeof(global::UnityEngine.Object) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Object), "op_Equality", new Type[] { typeof(global::UnityEngine.Object), typeof(global::UnityEngine.Object) }, typeof(bool), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Object), "op_Inequality", new Type[] { typeof(global::UnityEngine.Object), typeof(global::UnityEngine.Object) }, typeof(bool), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Quaternion), "Euler", new Type[] { typeof(float), typeof(float), typeof(float) }, typeof(global::UnityEngine.Quaternion), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Resources), "Load", new Type[] { typeof(string) }, typeof(global::Il2CppScheduleOne.AvatarFramework.AvatarLayer), true, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.AvatarFramework.AvatarLayer) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Resources), "Load", new Type[] { typeof(string) }, typeof(global::UnityEngine.GameObject), true, false) { GenericArguments = new Type[] { typeof(global::UnityEngine.GameObject) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Vector3), "Angle", new Type[] { typeof(global::UnityEngine.Vector3), typeof(global::UnityEngine.Vector3) }, typeof(float), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Vector3), "Distance", new Type[] { typeof(global::UnityEngine.Vector3), typeof(global::UnityEngine.Vector3) }, typeof(float), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Vector3), "Dot", new Type[] { typeof(global::UnityEngine.Vector3), typeof(global::UnityEngine.Vector3) }, typeof(float), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Vector3), "Normalize", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Vector3), "op_Addition", new Type[] { typeof(global::UnityEngine.Vector3), typeof(global::UnityEngine.Vector3) }, typeof(global::UnityEngine.Vector3), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Vector3), "op_Subtraction", new Type[] { typeof(global::UnityEngine.Vector3), typeof(global::UnityEngine.Vector3) }, typeof(global::UnityEngine.Vector3), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppFishNet.Object.NetworkObject), "IsSpawned", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.AvatarFramework.Accessory), "AvatarObjectEquivalent", typeof(global::Il2CppScheduleOne.Core.Avatar.AvatarObject), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.AvatarFramework.AvatarLayer), "AvatarObjectEquivalent", typeof(global::Il2CppScheduleOne.Core.Avatar.AvatarObject), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPC), "Movement", typeof(global::Il2CppScheduleOne.NPCs.NPCMovement), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPCMovement), "_agent", typeof(global::UnityEngine.AI.NavMeshAgent), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPC), "CurrentHealth", typeof(float), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPC), "Dialogue", typeof(global::S1API.Entities.NPCDialogue), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPC), "gameObject", typeof(global::UnityEngine.GameObject), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPC), "ID", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPC), "IsConscious", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPC), "IsVisible", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPC), "Movement", typeof(global::S1API.Entities.NPCMovement), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPC), "Position", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPCMovement), "IsMoving", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.Player), "Local", typeof(global::S1API.Entities.Player), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.Player), "Position", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.Player), "Transform", typeof(global::UnityEngine.Transform), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshHit), "position", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Behaviour), "enabled", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GameObject), "activeInHierarchy", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GameObject), "transform", typeof(global::UnityEngine.Transform), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Quaternion), "eulerAngles", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Time), "realtimeSinceStartup", typeof(float), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Transform), "forward", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Transform), "position", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Transform), "rotation", typeof(global::UnityEngine.Quaternion), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Vector3), "forward", typeof(global::UnityEngine.Vector3), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Vector3), "magnitude", typeof(float), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Vector3), "sqrMagnitude", typeof(float), true, false, false) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> S1ApiChapter3ArthurSpeedControl()
    {
        const string c = "S1ApiChapter3ArthurSpeedControl";
        return new NativeContract[]
        {
            new NativeConstantContract(c, typeof(global::Il2CppScheduleOne.NPCs.SpeedControl.EType), "Absolute", typeof(global::Il2CppScheduleOne.NPCs.SpeedControl.EType), (int)1) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPCSpeedController), "AddSpeedControl", new Type[] { typeof(string), typeof(float), typeof(int), typeof(global::Il2CppScheduleOne.NPCs.SpeedControl.EType) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPCSpeedController), "RemoveSpeedControl", new Type[] { typeof(string) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "GetComponent", new Type[] {  }, typeof(global::Il2CppScheduleOne.NPCs.NPC), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.NPCs.NPC) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Object), "op_Equality", new Type[] { typeof(global::UnityEngine.Object), typeof(global::UnityEngine.Object) }, typeof(bool), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Object), "op_Inequality", new Type[] { typeof(global::UnityEngine.Object), typeof(global::UnityEngine.Object) }, typeof(bool), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPC), "Movement", typeof(global::Il2CppScheduleOne.NPCs.NPCMovement), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPCMovement), "_agent", typeof(global::UnityEngine.AI.NavMeshAgent), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPCMovement), "SpeedController", typeof(global::Il2CppScheduleOne.NPCs.NPCSpeedController), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPCSpeedController), "MoveSpeed", typeof(float), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.AI.NavMeshAgent), "speed", typeof(float), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> S1ApiChapter3ArthurVisitConditions()
    {
        const string c = "S1ApiChapter3ArthurVisitConditions";
        return new NativeContract[]
        {
            new NativeConstantContract(c, typeof(global::S1API.Law.PursuitLevel), "None", typeof(global::S1API.Law.PursuitLevel), (int)0) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> S1ApiChapter3BeatingWorld()
    {
        const string c = "S1ApiChapter3BeatingWorld";
        return new NativeContract[]
        {
            new NativeAssignableContract(c, typeof(global::Il2CppFishNet.Object.NetworkBehaviour), typeof(global::Il2CppScheduleOne.PlayerScripts.Player), true),
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.PlayerSingleton<global::Il2CppScheduleOne.PlayerScripts.PlayerCamera>), typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerCamera), true),
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.PlayerSingleton<global::Il2CppScheduleOne.PlayerScripts.PlayerInventory>), typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerInventory), true),
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.Singleton<global::Il2CppScheduleOne.UI.BlackOverlay>), typeof(global::Il2CppScheduleOne.UI.BlackOverlay), true),
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.Singleton<global::Il2CppScheduleOne.UI.HospitalBillScreen>), typeof(global::Il2CppScheduleOne.UI.HospitalBillScreen), true),
            new NativeFieldContract(c, typeof(global::UnityEngine.Vector3), "x", typeof(float), false) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::UnityEngine.Vector3), "y", typeof(float), false) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::UnityEngine.Vector3), "z", typeof(float), false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.Health.PlayerHealth), "SetHealth", new Type[] { typeof(float) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerCamera), "JoltCamera", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerCamera), "ResetRotation", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerInventory), "SetEquippingEnabled", new Type[] { typeof(bool) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerInventory), "SetInventoryEnabled", new Type[] { typeof(bool) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerMovement), "Teleport", new Type[] { typeof(global::UnityEngine.Vector3), typeof(bool) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.UI.BlackOverlay), "Close", new Type[] { typeof(float), typeof(global::Il2CppSystem.Action) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.UI.BlackOverlay), "Open", new Type[] { typeof(float), typeof(global::Il2CppSystem.Action) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.UI.HospitalBillScreen), "Open", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Property.PropertyManager), "GetOwnedProperties", new Type[] {  }, typeof(global::System.Collections.Generic.List<global::S1API.Property.PropertyWrapper>), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Quaternion), "Euler", new Type[] { typeof(float), typeof(float), typeof(float) }, typeof(global::UnityEngine.Quaternion), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Vector3), "op_Addition", new Type[] { typeof(global::UnityEngine.Vector3), typeof(global::UnityEngine.Vector3) }, typeof(global::UnityEngine.Vector3), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppFishNet.Object.NetworkBehaviour), "IsSpawned", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.PlayerSingleton<global::Il2CppScheduleOne.PlayerScripts.PlayerCamera>), "Instance", typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerCamera), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.PlayerSingleton<global::Il2CppScheduleOne.PlayerScripts.PlayerCamera>), "InstanceExists", typeof(bool), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.PlayerSingleton<global::Il2CppScheduleOne.PlayerScripts.PlayerInventory>), "Instance", typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerInventory), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.PlayerSingleton<global::Il2CppScheduleOne.PlayerScripts.PlayerInventory>), "InstanceExists", typeof(bool), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.PlayerSingleton<global::Il2CppScheduleOne.PlayerScripts.PlayerMovement>), "Instance", typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerMovement), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.PlayerSingleton<global::Il2CppScheduleOne.PlayerScripts.PlayerMovement>), "InstanceExists", typeof(bool), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.Singleton<global::Il2CppScheduleOne.UI.BlackOverlay>), "Instance", typeof(global::Il2CppScheduleOne.UI.BlackOverlay), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.Singleton<global::Il2CppScheduleOne.UI.BlackOverlay>), "InstanceExists", typeof(bool), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.Singleton<global::Il2CppScheduleOne.UI.HospitalBillScreen>), "Instance", typeof(global::Il2CppScheduleOne.UI.HospitalBillScreen), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.Singleton<global::Il2CppScheduleOne.UI.HospitalBillScreen>), "InstanceExists", typeof(bool), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.Health.PlayerHealth), "IsAlive", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.Player), "Health", typeof(global::Il2CppScheduleOne.PlayerScripts.Health.PlayerHealth), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.Player), "Local", typeof(global::Il2CppScheduleOne.PlayerScripts.Player), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerInventory), "EquippingEnabled", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerMovement), "CanMove", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.UI.BlackOverlay), "isShown", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.UI.HospitalBillScreen), "arrested", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.Player), "CurrentHealth", typeof(float), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.Player), "IsInvincible", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.Player), "LastVisitedProperty", typeof(global::S1API.Property.PropertyWrapper), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.Player), "Local", typeof(global::S1API.Entities.Player), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.Player), "MaxHealth", typeof(float), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Property.PropertyWrapper), "DefaultRotation", typeof(float), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Property.PropertyWrapper), "ExteriorSpawnPosition", typeof(global::UnityEngine.Vector3), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Property.PropertyWrapper), "PropertyCode", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Property.PropertyWrapper), "IsOwned", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Property.PropertyWrapper), "PropertyName", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Component), "gameObject", typeof(global::UnityEngine.GameObject), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GameObject), "transform", typeof(global::UnityEngine.Transform), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Transform), "rotation", typeof(global::UnityEngine.Quaternion), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Vector3), "up", typeof(global::UnityEngine.Vector3), true, false, true) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> S1ApiChapter3ProductionDemandWorld()
    {
        const string c = "S1ApiChapter3ProductionDemandWorld";
        return new NativeContract[]
        {
            new NativeAssignableContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), typeof(global::Il2CppScheduleOne.EntityFramework.BuildableItem), true),
            new NativeAssignableContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), typeof(global::Il2CppScheduleOne.ItemFramework.ItemDefinition), true),
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.Core.Items.Framework.BaseItemDefinition), typeof(global::Il2CppScheduleOne.ItemFramework.ItemDefinition), true),
            new NativeAssignableContract(c, typeof(global::S1API.Items.ItemDefinition), typeof(global::S1API.Products.ProductDefinition), true),
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.ObjectScripts.Cauldron), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.ObjectScripts.Cauldron) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.ObjectScripts.ChemistryStation), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.ObjectScripts.ChemistryStation) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.ObjectScripts.DryingRack), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.ObjectScripts.DryingRack) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.ObjectScripts.LabOven), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.ObjectScripts.LabOven) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.ObjectScripts.MixingStation), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.ObjectScripts.MixingStation) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.Product.Packaging.PackagingDefinition), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.Product.Packaging.PackagingDefinition) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.ChemistryCookOperation), "IsComplete", new Type[] {  }, typeof(bool), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.OvenCookOperation), "IsComplete", new Type[] {  }, typeof(bool), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.Registry), "GetItem", new Type[] { typeof(string) }, typeof(global::Il2CppScheduleOne.ItemFramework.ItemDefinition), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppSystem.Guid), "ToString", new Type[] {  }, typeof(string), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Object), "op_Equality", new Type[] { typeof(global::UnityEngine.Object), typeof(global::UnityEngine.Object) }, typeof(bool), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Object), "op_Inequality", new Type[] { typeof(global::UnityEngine.Object), typeof(global::UnityEngine.Object) }, typeof(bool), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Core.Items.Framework.BaseItemDefinition), "ID", typeof(string), true, false, false) { ForbidsSet = true, LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.EntityFramework.BuildableItem), "GUID", typeof(global::Il2CppSystem.Guid), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.EntityFramework.BuildableItem), "IsDestroyed", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemInstance), "Definition", typeof(global::Il2CppScheduleOne.ItemFramework.ItemDefinition), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "ItemInstance", typeof(global::Il2CppScheduleOne.ItemFramework.ItemInstance), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "Quantity", typeof(int), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.Cauldron), "CookTime", typeof(int), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.Cauldron), "isCooking", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.Cauldron), "OutputSlots", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.ItemFramework.ItemSlot>), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.Cauldron), "RemainingCookTime", typeof(int), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.ChemistryCookOperation), "CurrentTime", typeof(int), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.ChemistryCookOperation), "RecipeID", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.ChemistryStation), "CurrentCookOperation", typeof(global::Il2CppScheduleOne.ObjectScripts.ChemistryCookOperation), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.ChemistryStation), "OutputSlots", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.ItemFramework.ItemSlot>), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.DryingOperation), "ItemID", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.DryingRack), "DryingOperations", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.ObjectScripts.DryingOperation>), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.DryingRack), "OutputSlots", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.ItemFramework.ItemSlot>), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.LabOven), "CurrentOperation", typeof(global::Il2CppScheduleOne.ObjectScripts.OvenCookOperation), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.LabOven), "OutputSlots", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.ItemFramework.ItemSlot>), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.MixingStation), "CurrentMixOperation", typeof(global::Il2CppScheduleOne.ObjectScripts.MixOperation), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.MixingStation), "CurrentMixTime", typeof(int), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.MixingStation), "IsMixingDone", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.MixingStation), "OutputSlots", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.ItemFramework.ItemSlot>), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.MixOperation), "ProductID", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.OvenCookOperation), "CookProgress", typeof(int), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.OvenCookOperation), "ProductID", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Product.Packaging.PackagingDefinition), "Quantity", typeof(int), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Business), "OwnedBusinesses", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.Property.Business>), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "BuildableItems", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.EntityFramework.BuildableItem>), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "OwnedProperties", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.Property.Property>), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "PropertyCode", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.ItemFramework.ItemSlot>), "Count", typeof(int), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.ItemFramework.ItemSlot>), "Item", typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), true, true, false) { IndexParameters = new Type[] { typeof(int) }, LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.ObjectScripts.DryingOperation>), "Count", typeof(int), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Items.ItemDefinition), "ID", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Items.ItemDefinition), "Name", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Products.ProductDefinition), "Price", typeof(float), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Products.ProductDefinition), "PrimaryDrugType", typeof(global::S1API.Products.DrugType), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Products.ProductManager), "DiscoveredProducts", typeof(global::S1API.Products.ProductDefinition[]), true, false, true) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> S1ApiRelease1NativePresentation()
    {
        const string c = "S1ApiRelease1NativePresentation";
        return new NativeContract[]
        {
            new NativeConstantContract(c, typeof(global::Il2CppScheduleOne.Messaging.Message.ESenderType), "Other", typeof(global::Il2CppScheduleOne.Messaging.Message.ESenderType), (int)1) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstructorContract(c, typeof(global::S1API.Messaging.Response), new Type[] {  }) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance },
            new NativeFieldContract(c, typeof(global::S1API.Entities.NPC), "All", typeof(global::System.Collections.Generic.List<global::S1API.Entities.NPC>), true) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.Messaging.MSGConversation), "ClearResponses", new Type[] { typeof(bool) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Entities.NPC), "SendTextMessage", new Type[] { typeof(string), typeof(global::S1API.Messaging.Response[]), typeof(float), typeof(bool) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.Quest), "End", new Type[] {  }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestManager), "CreateQuest", new Type[] { typeof(global::System.Type), typeof(string) }, typeof(global::S1API.Quests.Quest), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Quests.QuestManager), "GetQuestByName", new Type[] { typeof(string) }, typeof(global::S1API.Quests.Quest), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "GetComponent", new Type[] {  }, typeof(global::Il2CppScheduleOne.NPCs.NPC), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.NPCs.NPC) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Object), "op_Equality", new Type[] { typeof(global::UnityEngine.Object), typeof(global::UnityEngine.Object) }, typeof(bool), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Messaging.Message), "Sender", typeof(global::Il2CppScheduleOne.Messaging.Message.ESenderType), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.Messaging.Message), "GetText", new Type[] { typeof(global::Il2CppScheduleOne.Messaging.ResolverContext) }, typeof(string), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Messaging.MSGConversation), "ResolverContext", typeof(global::Il2CppScheduleOne.Messaging.ResolverContext), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Messaging.MSGConversation), "_messageHistory", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.Messaging.Message>), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Messaging.MSGConversation), "currentResponses", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.Messaging.Response>), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Messaging.Response), "Label", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPC), "MSGConversation", typeof(global::Il2CppScheduleOne.Messaging.MSGConversation), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPC), "gameObject", typeof(global::UnityEngine.GameObject), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.NPC), "ID", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Messaging.Response), "Label", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Messaging.Response), "OnTriggered", typeof(global::System.Action), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Messaging.Response), "Text", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> S1ApiRelease1PhoneCallQueue()
    {
        const string c = "S1ApiRelease1PhoneCallQueue";
        return new NativeContract[]
        {
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.Singleton<global::Il2CppScheduleOne.Calling.CallManager>), typeof(global::Il2CppScheduleOne.Calling.CallManager), true),
            new NativeMethodContract(c, typeof(global::S1API.PhoneCalls.CallManager), "QueueCall", new Type[] { typeof(global::S1API.PhoneCalls.PhoneCallDefinition) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Object), "op_Inequality", new Type[] { typeof(global::UnityEngine.Object), typeof(global::UnityEngine.Object) }, typeof(bool), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.Singleton<global::Il2CppScheduleOne.Calling.CallManager>), "Instance", typeof(global::Il2CppScheduleOne.Calling.CallManager), true, true, true) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> S1ApiRelease1SmallCourtesyWorldAccess()
    {
        const string c = "S1ApiRelease1SmallCourtesyWorldAccess";
        return new NativeContract[]
        {
            new NativeAssignableContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), typeof(global::Il2CppScheduleOne.EntityFramework.BuildableItem), true),
            new NativeAssignableContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), typeof(global::Il2CppScheduleOne.ItemFramework.ItemDefinition), true),
            new NativeAssignableContract(c, typeof(global::S1API.Items.ItemDefinition), typeof(global::S1API.Products.ProductDefinition), true),
            new NativeAssignableContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), typeof(global::Il2CppScheduleOne.ItemFramework.ItemInstance), true),
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPC), typeof(global::Il2CppScheduleOne.Employees.Employee), true),
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.Storage.StorageEntity), typeof(global::Il2CppScheduleOne.Storage.WorldStorageEntity), true),
            new NativeAssignableContract(c, typeof(global::Il2CppSystem.Object), typeof(global::Il2CppScheduleOne.NPCs.Behaviour.Behaviour), true),
            new NativeAssignableContract(c, typeof(global::Il2CppSystem.Reflection.MemberInfo), typeof(global::Il2CppSystem.Type), true),
            new NativeAssignableContract(c, typeof(global::S1API.Items.ItemDefinition), typeof(global::S1API.Products.PackagingDefinition), true),
            new NativeAssignableContract(c, typeof(global::UnityEngine.Component), typeof(global::Il2CppScheduleOne.Economy.DeadDrop), true),
            new NativeFieldContract(c, typeof(global::UnityEngine.Vector3), "x", typeof(float), false) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::UnityEngine.Vector3), "y", typeof(float), false) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::UnityEngine.Vector3), "z", typeof(float), false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.ItemFramework.CashInstance), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.ItemFramework.CashInstance) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.ObjectScripts.Cauldron), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.ObjectScripts.Cauldron) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.ObjectScripts.ChemistryStation), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.ObjectScripts.ChemistryStation) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.ObjectScripts.DryingRack), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.ObjectScripts.DryingRack) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.ObjectScripts.LabOven), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.ObjectScripts.LabOven) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.ObjectScripts.MixingStation), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.ObjectScripts.MixingStation) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.Product.Packaging.PackagingDefinition), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.Product.Packaging.PackagingDefinition) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.Product.ProductDefinition), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.Product.ProductDefinition) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.Product.ProductItemInstance), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.Product.ProductItemInstance) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.Employees.Employee), "IsAnyWorkInProgress", new Type[] {  }, typeof(bool), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.CashInstance), "ChangeBalance", new Type[] { typeof(float) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "ChangeQuantity", new Type[] { typeof(int), typeof(bool) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "SetIsAddLocked", new Type[] { typeof(bool) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "SetIsRemovalLocked", new Type[] { typeof(bool) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.Product.ProductDefinition), "GetDefaultInstance", new Type[] { typeof(int) }, typeof(global::Il2CppScheduleOne.ItemFramework.ItemInstance), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.Product.ProductItemInstance), "GetMonetaryValue", new Type[] {  }, typeof(float), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.Product.ProductItemInstance), "SetPackaging", new Type[] { typeof(global::Il2CppScheduleOne.Product.Packaging.PackagingDefinition) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.Registry), "GetItem", new Type[] { typeof(string) }, typeof(global::Il2CppScheduleOne.ItemFramework.ItemDefinition), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.Storage.StorageEntity), "CanItemFit", new Type[] { typeof(global::Il2CppScheduleOne.ItemFramework.ItemInstance), typeof(int) }, typeof(bool), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.Storage.StorageEntity), "InsertItem", new Type[] { typeof(global::Il2CppScheduleOne.ItemFramework.ItemInstance), typeof(bool) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppSystem.Guid), "ToString", new Type[] {  }, typeof(string), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppSystem.Object), "GetIl2CppType", new Type[] {  }, typeof(global::Il2CppSystem.Type), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.GameTime.TimeManager), "GetMinutesFrom24HourTime", new Type[] { typeof(int) }, typeof(int), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Items.ItemManager), "GetItemDefinition", new Type[] { typeof(string) }, typeof(global::S1API.Items.ItemDefinition), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Money.Money), "ChangeCashBalance", new Type[] { typeof(float), typeof(bool), typeof(bool) }, typeof(void), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Money.Money), "GetCashBalance", new Type[] {  }, typeof(float), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Storages.StorageInstance), "add_OnClosed", new Type[] { typeof(global::System.Action) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Storages.StorageInstance), "remove_OnClosed", new Type[] { typeof(global::System.Action) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Object), "op_Equality", new Type[] { typeof(global::UnityEngine.Object), typeof(global::UnityEngine.Object) }, typeof(bool), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Object), "op_Inequality", new Type[] { typeof(global::UnityEngine.Object), typeof(global::UnityEngine.Object) }, typeof(bool), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.SceneManagement.Scene), "IsValid", new Type[] {  }, typeof(bool), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Economy.DeadDrop), "DeadDropDescription", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Economy.DeadDrop), "DeadDropName", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Economy.DeadDrop), "DeadDrops", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.Economy.DeadDrop>), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Economy.DeadDrop), "GUID", typeof(global::Il2CppSystem.Guid), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Economy.DeadDrop), "Storage", typeof(global::Il2CppScheduleOne.Storage.WorldStorageEntity), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Employees.Employee), "EmployeeType", typeof(global::Il2CppScheduleOne.Employees.EEmployeeType), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Employees.Employee), "Fired", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Employees.Employee), "IsWaitingOutside", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Employees.Employee), "PaidForToday", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Employees.Employee), "TicksSinceLastWork", typeof(int), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.EntityFramework.BuildableItem), "GUID", typeof(global::Il2CppSystem.Guid), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.EntityFramework.BuildableItem), "IsDestroyed", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.CashInstance), "Balance", typeof(float), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "IsAddLocked", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "IsRemovalLocked", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "ItemInstance", typeof(global::Il2CppScheduleOne.ItemFramework.ItemInstance), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "Quantity", typeof(int), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.Behaviour.Behaviour), "Active", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.Behaviour.Behaviour), "Name", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.Behaviour.NPCBehaviour), "activeBehaviour", typeof(global::Il2CppScheduleOne.NPCs.Behaviour.Behaviour), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPC), "Behaviour", typeof(global::Il2CppScheduleOne.NPCs.Behaviour.NPCBehaviour), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPC), "FirstName", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPC), "ID", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPC), "LastName", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.Cauldron), "CookTime", typeof(int), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.Cauldron), "isCooking", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.Cauldron), "RemainingCookTime", typeof(int), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.ChemistryCookOperation), "CurrentTime", typeof(int), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.ChemistryCookOperation), "RecipeID", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.ChemistryStation), "CurrentCookOperation", typeof(global::Il2CppScheduleOne.ObjectScripts.ChemistryCookOperation), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.DryingOperation), "ItemID", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.DryingRack), "DryingOperations", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.ObjectScripts.DryingOperation>), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.LabOven), "CurrentOperation", typeof(global::Il2CppScheduleOne.ObjectScripts.OvenCookOperation), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.MixingStation), "CurrentMixOperation", typeof(global::Il2CppScheduleOne.ObjectScripts.MixOperation), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.MixingStation), "CurrentMixTime", typeof(int), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.MixOperation), "ProductID", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.OvenCookOperation), "CookProgress", typeof(int), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.OvenCookOperation), "ProductID", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Business), "OwnedBusinesses", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.Property.Business>), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "BuildableItems", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.EntityFramework.BuildableItem>), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "Employees", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.Employees.Employee>), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "OwnedProperties", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.Property.Property>), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "PropertyCode", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "PropertyName", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Storage.StorageEntity), "ItemSlots", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.ItemFramework.ItemSlot>), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.ItemFramework.ItemSlot>), "Count", typeof(int), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.ItemFramework.ItemSlot>), "Item", typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), true, true, false) { IndexParameters = new Type[] { typeof(int) }, LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.ObjectScripts.DryingOperation>), "Count", typeof(int), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppSystem.Reflection.MemberInfo), "Name", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.DeadDrops.DeadDropInstance), "GUID", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.DeadDrops.DeadDropInstance), "Position", typeof(global::UnityEngine.Vector3), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.DeadDrops.DeadDropInstance), "Storage", typeof(global::S1API.Storages.StorageInstance), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.DeadDrops.DeadDropManager), "All", typeof(global::S1API.DeadDrops.DeadDropInstance[]), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.GameTime.TimeManager), "CurrentTime", typeof(int), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.GameTime.TimeManager), "ElapsedDays", typeof(int), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Items.ItemDefinition), "ID", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Items.ItemDefinition), "Name", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Items.ItemInstance), "Definition", typeof(global::S1API.Items.ItemDefinition), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Items.ItemSlotInstance), "ItemInstance", typeof(global::S1API.Items.ItemInstance), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Items.ItemSlotInstance), "Quantity", typeof(int), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Products.ProductDefinition), "Price", typeof(float), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Products.ProductInstance), "AppliedPackaging", typeof(global::S1API.Products.PackagingDefinition), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Products.ProductInstance), "IsPackaged", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Products.ProductManager), "DiscoveredProducts", typeof(global::S1API.Products.ProductDefinition[]), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Storages.StorageInstance), "Slots", typeof(global::S1API.Items.ItemSlotInstance[]), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Component), "gameObject", typeof(global::UnityEngine.GameObject), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.GameObject), "scene", typeof(global::UnityEngine.SceneManagement.Scene), true, false, false) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> S1CartelStatusSource()
    {
        const string c = "S1CartelStatusSource";
        return new NativeContract[]
        {
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.NetworkSingleton<global::Il2CppScheduleOne.Cartel.Cartel>), typeof(global::Il2CppScheduleOne.Cartel.Cartel), true),
            new NativeConstantContract(c, typeof(global::Il2Cpp.ECartelStatus), "Defeated", typeof(global::Il2Cpp.ECartelStatus), (int)3) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::Il2Cpp.ECartelStatus), "Hostile", typeof(global::Il2Cpp.ECartelStatus), (int)2) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::Il2Cpp.ECartelStatus), "Truced", typeof(global::Il2Cpp.ECartelStatus), (int)1) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::Il2Cpp.ECartelStatus), "Unknown", typeof(global::Il2Cpp.ECartelStatus), (int)0) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Object), "op_Equality", new Type[] { typeof(global::UnityEngine.Object), typeof(global::UnityEngine.Object) }, typeof(bool), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Cartel.Cartel), "Status", typeof(global::Il2Cpp.ECartelStatus), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.NetworkSingleton<global::Il2CppScheduleOne.Cartel.Cartel>), "Instance", typeof(global::Il2CppScheduleOne.Cartel.Cartel), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.NetworkSingleton<global::Il2CppScheduleOne.Cartel.Cartel>), "InstanceExists", typeof(bool), true, false, true) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Il2CppChapter3RaidWorld()
    {
        const string c = "Il2CppChapter3RaidWorld";
        return new NativeContract[]
        {
            new NativeAssignableContract(c, typeof(global::Il2CppFishNet.Object.NetworkBehaviour), typeof(global::Il2CppScheduleOne.PlayerScripts.Player), true),
            new NativeAssignableContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), typeof(global::Il2CppScheduleOne.EntityFramework.BuildableItem), true),
            new NativeAssignableContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), typeof(global::Il2CppScheduleOne.ItemFramework.ItemDefinition), true),
            new NativeAssignableContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), typeof(global::Il2CppScheduleOne.ItemFramework.ItemInstance), true),
            new NativeAssignableContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), typeof(global::Il2CppScheduleOne.PlayerScripts.Player), true),
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.Core.Items.Framework.BaseItemDefinition), typeof(global::Il2CppScheduleOne.ItemFramework.ItemDefinition), true),
            new NativeAssignableContract(c, typeof(global::S1API.Items.ItemDefinition), typeof(global::S1API.Products.PackagingDefinition), true),
            new NativeAssignableContract(c, typeof(global::S1API.Items.ItemDefinition), typeof(global::S1API.Products.ProductDefinition), true),
            new NativeAssignableContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), true),
            new NativeAssignableContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), typeof(global::Il2CppScheduleOne.Property.Property), true),
            new NativeAssignableContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), typeof(global::Il2CppScheduleOne.Storage.StorageEntity), true),
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.Core.Items.Framework.BaseItemDefinition), typeof(global::Il2CppScheduleOne.Product.Packaging.PackagingDefinition), true),
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.Singleton<global::Il2CppScheduleOne.Networking.Lobby>), typeof(global::Il2CppScheduleOne.Networking.Lobby), true),
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.Doors.DoorController), typeof(global::Il2CppScheduleOne.Building.Doors.PropertyDoorController), true),
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemInstance), typeof(global::Il2CppScheduleOne.Product.ProductItemInstance), true),
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.QualityItemInstance), typeof(global::Il2CppScheduleOne.Product.ProductItemInstance), true),
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.Property.Property), typeof(global::Il2CppScheduleOne.Property.Business), true),
            new NativeAssignableContract(c, typeof(global::UnityEngine.Collider), typeof(global::UnityEngine.BoxCollider), true),
            new NativeAssignableContract(c, typeof(global::UnityEngine.Component), typeof(global::Il2CppScheduleOne.PlayerScripts.Player), true),
            new NativeAssignableContract(c, typeof(global::UnityEngine.Component), typeof(global::Il2CppScheduleOne.Property.Property), true),
            new NativeAssignableContract(c, typeof(global::UnityEngine.Component), typeof(global::Il2CppScheduleOne.Storage.StorageEntity), true),
            new NativeAssignableContract(c, typeof(global::UnityEngine.Component), typeof(global::UnityEngine.BoxCollider), true),
            new NativeConstructorContract(c, typeof(global::UnityEngine.Vector3), new Type[] { typeof(float), typeof(float), typeof(float) }) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance },
            new NativeFieldContract(c, typeof(global::UnityEngine.Vector3), "x", typeof(float), false) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::UnityEngine.Vector3), "y", typeof(float), false) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::UnityEngine.Vector3), "z", typeof(float), false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "GetComponentInChildren", new Type[] { typeof(bool) }, typeof(global::Il2CppScheduleOne.ObjectScripts.Bed), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.ObjectScripts.Bed) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.ObjectScripts.PlaceableStorageEntity), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.ObjectScripts.PlaceableStorageEntity) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.ObjectScripts.SurfaceStorageEntity), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.ObjectScripts.SurfaceStorageEntity) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.PlayerScripts.Player), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.PlayerScripts.Player) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.Product.Packaging.PackagingDefinition), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.Product.Packaging.PackagingDefinition) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.Product.ProductDefinition), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.Product.ProductDefinition) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.Product.ProductItemInstance), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.Product.ProductItemInstance) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", new Type[] {  }, typeof(global::Il2CppScheduleOne.Property.Property), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.Property.Property) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "ChangeQuantity", new Type[] { typeof(int), typeof(bool) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "SetIsRemovalLocked", new Type[] { typeof(bool) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "DoBoundsContainPoint", new Type[] { typeof(global::UnityEngine.Vector3) }, typeof(bool), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.Registry), "GetItem", new Type[] { typeof(string) }, typeof(global::Il2CppScheduleOne.ItemFramework.ItemDefinition), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.Storage.StorageEntity), "SetItemSlotQuantity", new Type[] { typeof(int), typeof(int) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppSystem.Guid), "ToString", new Type[] {  }, typeof(string), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.GameTime.TimeManager), "GetMinutesFrom24HourTime", new Type[] { typeof(int) }, typeof(int), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Storages.StorageInstance), "FromGameObject", new Type[] { typeof(global::UnityEngine.GameObject) }, typeof(global::S1API.Storages.StorageInstance), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "GetComponentsInChildren", new Type[] { typeof(bool) }, typeof(global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppArrayBase<global::UnityEngine.BoxCollider>), false, false) { GenericArguments = new Type[] { typeof(global::UnityEngine.BoxCollider) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Object), "op_Equality", new Type[] { typeof(global::UnityEngine.Object), typeof(global::UnityEngine.Object) }, typeof(bool), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Object), "op_Inequality", new Type[] { typeof(global::UnityEngine.Object), typeof(global::UnityEngine.Object) }, typeof(bool), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Resources), "FindObjectsOfTypeAll", new Type[] {  }, typeof(global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppArrayBase<global::Il2CppScheduleOne.Building.Doors.PropertyDoorController>), true, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.Building.Doors.PropertyDoorController) }, LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Transform), "InverseTransformPoint", new Type[] { typeof(global::UnityEngine.Vector3) }, typeof(global::UnityEngine.Vector3), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Transform), "TransformPoint", new Type[] { typeof(global::UnityEngine.Vector3) }, typeof(global::UnityEngine.Vector3), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Vector3), "Distance", new Type[] { typeof(global::UnityEngine.Vector3), typeof(global::UnityEngine.Vector3) }, typeof(float), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Vector3), "op_Addition", new Type[] { typeof(global::UnityEngine.Vector3), typeof(global::UnityEngine.Vector3) }, typeof(global::UnityEngine.Vector3), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Vector3), "op_Multiply", new Type[] { typeof(global::UnityEngine.Vector3), typeof(float) }, typeof(global::UnityEngine.Vector3), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppFishNet.InstanceFinder), "ServerManager", typeof(global::Il2CppFishNet.Managing.Server.ServerManager), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppFishNet.Managing.Server.ServerManager), "Clients", typeof(global::Il2CppSystem.Collections.Generic.Dictionary<int, global::Il2CppFishNet.Connection.NetworkConnection>), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppFishNet.Object.NetworkBehaviour), "IsServerInitialized", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "Pointer", typeof(nint), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Building.Doors.PropertyDoorController), "Property", typeof(global::Il2CppScheduleOne.Property.Property), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Core.Items.Framework.BaseItemDefinition), "ID", typeof(string), true, false, false) { ForbidsSet = true, LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.Singleton<global::Il2CppScheduleOne.Networking.Lobby>), "Instance", typeof(global::Il2CppScheduleOne.Networking.Lobby), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Doors.DoorController), "PlayerBlocker", typeof(global::UnityEngine.BoxCollider), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.EntityFramework.BuildableItem), "GUID", typeof(global::Il2CppSystem.Guid), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.EntityFramework.BuildableItem), "HasChanged", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemInstance), "Definition", typeof(global::Il2CppScheduleOne.ItemFramework.ItemDefinition), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "IsRemovalLocked", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "ItemInstance", typeof(global::Il2CppScheduleOne.ItemFramework.ItemInstance), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "Quantity", typeof(int), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.QualityItemInstance), "Quality", typeof(global::Il2CppScheduleOne.ItemFramework.EQuality), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Networking.Lobby), "PlayerCount", typeof(int), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.PlaceableStorageEntity), "StorageEntity", typeof(global::Il2CppScheduleOne.Storage.StorageEntity), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ObjectScripts.SurfaceStorageEntity), "StorageEntity", typeof(global::Il2CppScheduleOne.Storage.StorageEntity), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.Player), "Connection", typeof(global::Il2CppFishNet.Connection.NetworkConnection), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.Player), "CurrentProperty", typeof(global::Il2CppScheduleOne.Property.Property), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.Player), "IsLocalPlayer", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.Player), "PlayerList", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.PlayerScripts.Player>), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Product.Packaging.PackagingDefinition), "Quantity", typeof(int), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Product.ProductItemInstance), "AppliedPackaging", typeof(global::Il2CppScheduleOne.Product.Packaging.PackagingDefinition), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Product.ProductItemInstance), "PackagingID", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Business), "OwnedBusinesses", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.Property.Business>), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "BoundingBox", typeof(global::UnityEngine.GameObject), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "BuildableItems", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.EntityFramework.BuildableItem>), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "IsOwned", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "OwnedProperties", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.Property.Property>), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "propertyBoundsColliders", typeof(global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<global::UnityEngine.BoxCollider>), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "PropertyCode", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "PropertyName", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "SpawnPoint", typeof(global::UnityEngine.Transform), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Storage.StorageEntity), "ItemSlots", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.ItemFramework.ItemSlot>), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppSystem.Collections.Generic.Dictionary<int, global::Il2CppFishNet.Connection.NetworkConnection>), "Count", typeof(int), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.ItemFramework.ItemSlot>), "Count", typeof(int), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.ItemFramework.ItemSlot>), "Item", typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), true, true, false) { IndexParameters = new Type[] { typeof(int) }, LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.PlayerScripts.Player>), "Count", typeof(int), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.PlayerScripts.Player>), "Item", typeof(global::Il2CppScheduleOne.PlayerScripts.Player), true, true, false) { IndexParameters = new Type[] { typeof(int) }, LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.GameTime.TimeManager), "CurrentTime", typeof(int), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.GameTime.TimeManager), "ElapsedDays", typeof(int), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Items.ItemDefinition), "ID", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Items.ItemSlotInstance), "ItemInstance", typeof(global::S1API.Items.ItemInstance), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Items.ItemSlotInstance), "Quantity", typeof(int), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Products.PackagingDefinition), "Quantity", typeof(int), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Products.ProductInstance), "AppliedPackaging", typeof(global::S1API.Products.PackagingDefinition), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Products.ProductInstance), "Definition", typeof(global::S1API.Products.ProductDefinition), true, false, false) { LookupFlags = NativeContract.PublicMembers | System.Reflection.BindingFlags.DeclaredOnly },
            new NativePropertyContract(c, typeof(global::S1API.Products.ProductInstance), "IsPackaged", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Products.ProductInstance), "Quality", typeof(global::S1API.Products.Quality), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Storages.StorageInstance), "Slots", typeof(global::S1API.Items.ItemSlotInstance[]), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Bounds), "center", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Bounds), "max", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Bounds), "min", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.BoxCollider), "center", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.BoxCollider), "size", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Collider), "bounds", typeof(global::UnityEngine.Bounds), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Component), "gameObject", typeof(global::UnityEngine.GameObject), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Component), "transform", typeof(global::UnityEngine.Transform), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Transform), "position", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        }.Concat(SupplementIl2CppChapter3RaidWorld(c)).ToArray();
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> FishWarehouseLampTuningQa()
    {
        const string c = "FishWarehouseLampTuningQa";
        return new NativeContract[]
        {
            new NativeAssignableContract(c, typeof(global::UnityEngine.Component), typeof(global::Il2CppScheduleOne.Property.Property), true),
            new NativeAssignableContract(c, typeof(global::UnityEngine.Component), typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerMovement), true),
            new NativeFieldContract(c, typeof(global::UnityEngine.Vector3), "x", typeof(float), false) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::UnityEngine.Vector3), "z", typeof(float), false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Transform), "InverseTransformPoint", new Type[] { typeof(global::UnityEngine.Vector3) }, typeof(global::UnityEngine.Vector3), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.PlayerSingleton<global::Il2CppScheduleOne.PlayerScripts.PlayerMovement>), "Instance", typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerMovement), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.PlayerSingleton<global::Il2CppScheduleOne.PlayerScripts.PlayerMovement>), "InstanceExists", typeof(bool), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Component), "transform", typeof(global::UnityEngine.Transform), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Transform), "position", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> OwnerQaKeys()
    {
        const string c = "OwnerQaKeys";
        return new NativeContract[]
        {
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.Storage.StorageEntity), typeof(global::Il2CppScheduleOne.Storage.WorldStorageEntity), true),
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.Core.Items.Framework.BaseItemInstance), typeof(global::Il2CppScheduleOne.ItemFramework.ItemInstance), true),
            new NativeAssignableContract(c, typeof(global::UnityEngine.Component), typeof(global::Il2CppScheduleOne.Storage.WorldStorageEntity), true),
            new NativeAssignableContract(c, typeof(global::UnityEngine.Object), typeof(global::UnityEngine.GameObject), true),
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "Backslash", typeof(global::UnityEngine.KeyCode), (int)92) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "Comma", typeof(global::UnityEngine.KeyCode), (int)44) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "End", typeof(global::UnityEngine.KeyCode), (int)279) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "Equals", typeof(global::UnityEngine.KeyCode), (int)61) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "F1", typeof(global::UnityEngine.KeyCode), (int)282) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "F10", typeof(global::UnityEngine.KeyCode), (int)291) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "F11", typeof(global::UnityEngine.KeyCode), (int)292) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "F2", typeof(global::UnityEngine.KeyCode), (int)283) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "F6", typeof(global::UnityEngine.KeyCode), (int)287) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "F8", typeof(global::UnityEngine.KeyCode), (int)289) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "F9", typeof(global::UnityEngine.KeyCode), (int)290) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "Home", typeof(global::UnityEngine.KeyCode), (int)278) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "Insert", typeof(global::UnityEngine.KeyCode), (int)277) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "LeftBracket", typeof(global::UnityEngine.KeyCode), (int)91) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "Minus", typeof(global::UnityEngine.KeyCode), (int)45) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "O", typeof(global::UnityEngine.KeyCode), (int)111) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "P", typeof(global::UnityEngine.KeyCode), (int)112) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "PageDown", typeof(global::UnityEngine.KeyCode), (int)281) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "PageUp", typeof(global::UnityEngine.KeyCode), (int)280) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "Quote", typeof(global::UnityEngine.KeyCode), (int)39) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "RightBracket", typeof(global::UnityEngine.KeyCode), (int)93) { LookupFlags = NativeContract.PublicMembers },
            new NativeConstantContract(c, typeof(global::UnityEngine.KeyCode), "Semicolon", typeof(global::UnityEngine.KeyCode), (int)59) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::UnityEngine.Object), "op_Equality", new Type[] { typeof(global::UnityEngine.Object), typeof(global::UnityEngine.Object) }, typeof(bool), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Core.Items.Framework.BaseItemInstance), "ID", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Economy.DeadDrop), "DeadDropName", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Economy.DeadDrop), "DeadDrops", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.Economy.DeadDrop>), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Economy.DeadDrop), "GUID", typeof(global::Il2CppSystem.Guid), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Economy.DeadDrop), "Storage", typeof(global::Il2CppScheduleOne.Storage.WorldStorageEntity), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "ItemInstance", typeof(global::Il2CppScheduleOne.ItemFramework.ItemInstance), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "Quantity", typeof(int), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Storage.StorageEntity), "ItemSlots", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.ItemFramework.ItemSlot>), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Storage.WorldStorageEntity), "All", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.Storage.WorldStorageEntity>), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Storage.WorldStorageEntity), "GUID", typeof(global::Il2CppSystem.Guid), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.Storage.WorldStorageEntity), "ShouldSave", Type.EmptyTypes, typeof(bool), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.Economy.DeadDrop>), "Count", typeof(int), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.ItemFramework.ItemSlot>), "Count", typeof(int), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.ItemFramework.ItemSlot>), "Item", typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), true, true, false) { IndexParameters = new Type[] { typeof(int) }, LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.Storage.WorldStorageEntity>), "Count", typeof(int), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Component), "gameObject", typeof(global::UnityEngine.GameObject), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::UnityEngine.Object), "name", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> Release1NpcRegistryDumpHarness()
    {
        const string c = "Release1NpcRegistryDumpHarness";
        return new NativeContract[]
        {
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.AvatarFramework.Avatar), "Appearance", typeof(global::Il2CppScheduleOne.Avatar.AvatarAppearance), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPC), "Avatar", typeof(global::Il2CppScheduleOne.AvatarFramework.Avatar), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPC), "FirstName", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPC), "ID", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPC), "LastName", typeof(string), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.NPCs.NPCManager), "NPCRegistry", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.NPCs.NPC>), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.NPCs.NPC>), "Count", typeof(int), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.NPCs.NPC>), "Item", typeof(global::Il2CppScheduleOne.NPCs.NPC), true, true, false) { IndexParameters = new Type[] { typeof(int) }, LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> S1ApiChapter3BeatProbeWorld()
    {
        const string c = "S1ApiChapter3BeatProbeWorld";
        return new NativeContract[]
        {
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.PlayerSingleton<global::Il2CppScheduleOne.PlayerScripts.PlayerInventory>), typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerInventory), true),
            new NativeAssignableContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), typeof(global::Il2CppScheduleOne.PlayerScripts.HotbarSlot), true),
            new NativeFieldContract(c, typeof(global::UnityEngine.Vector3), "x", typeof(float), false) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::UnityEngine.Vector3), "y", typeof(float), false) { LookupFlags = NativeContract.PublicMembers },
            new NativeFieldContract(c, typeof(global::UnityEngine.Vector3), "z", typeof(float), false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemInstance), "GetItemData", new Type[] {  }, typeof(global::Il2CppScheduleOne.Persistence.Datas.ItemData), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.GameTime.TimeManager), "GetFormatted12HourTime", new Type[] {  }, typeof(string), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Money.Money), "GetCashBalance", new Type[] {  }, typeof(float), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Money.Money), "GetOnlineBalance", new Type[] {  }, typeof(float), true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.PlayerSingleton<global::Il2CppScheduleOne.PlayerScripts.PlayerInventory>), "Instance", typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerInventory), true, true, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.PlayerSingleton<global::Il2CppScheduleOne.PlayerScripts.PlayerInventory>), "InstanceExists", typeof(bool), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "ItemInstance", typeof(global::Il2CppScheduleOne.ItemFramework.ItemInstance), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.ItemFramework.ItemSlot), "Quantity", typeof(int), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Persistence.Datas.ItemData), "ID", typeof(string), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.PlayerScripts.PlayerInventory), "hotbarSlots", typeof(global::Il2CppSystem.Collections.Generic.List<global::Il2CppScheduleOne.PlayerScripts.HotbarSlot>), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.Player), "CrimeData", typeof(global::S1API.Law.PlayerCrimeData), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.Player), "CurrentHealth", typeof(float), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.Player), "IsDead", typeof(bool), true, false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.Player), "IsInvincible", typeof(bool), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.Player), "Local", typeof(global::S1API.Entities.Player), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.Player), "MaxHealth", typeof(float), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Entities.Player), "Position", typeof(global::UnityEngine.Vector3), true, true, false) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.GameTime.TimeManager), "ElapsedDays", typeof(int), true, false, true) { LookupFlags = NativeContract.PublicMembers },
            new NativePropertyContract(c, typeof(global::S1API.Law.PlayerCrimeData), "CurrentPursuitLevel", typeof(global::S1API.Law.PursuitLevel), true, false, false) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> S1ApiCloseRegistration()
    {
        const string c = "S1ApiCloseRegistration";
        return new NativeContract[]
        {
            new NativeMethodContract(c, typeof(global::S1API.Storages.StorageInstance), "add_OnClosed", new Type[] { typeof(global::System.Action) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
            new NativeMethodContract(c, typeof(global::S1API.Storages.StorageInstance), "remove_OnClosed", new Type[] { typeof(global::System.Action) }, typeof(void), false, false) { LookupFlags = NativeContract.PublicMembers },
        };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static IReadOnlyList<NativeContract> IRelease1MessagingNpc() => new NativeContract[]
    {
        new NativeTypeNameContract("IRelease1MessagingNpc", "S1API.Messaging.Response"),
    };

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static IEnumerable<NativeContract> SupplementChapter3ArthurNpc(string c)
    {
        yield return new NativeConstructorContract(c, typeof(S1API.Entities.NPC), Type.EmptyTypes) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static IEnumerable<NativeContract> SupplementChapter3ArthurResponsePatch(string c)
    {
        yield return Method(c, typeof(Il2CppScheduleOne.NPCs.NPC), "ReceiveImpact", typeof(void), typeof(Il2CppScheduleOne.Combat.Impact));
            yield return Method(c, typeof(Il2CppScheduleOne.NPCs.Responses.NPCResponses), "ImpactReceived", typeof(void), typeof(Il2CppScheduleOne.Combat.Impact));
            yield return Method(c, typeof(Il2CppScheduleOne.NPCs.NPCHealth), "TakeDamage", typeof(void), typeof(float), typeof(bool));
            yield return Method(c, typeof(Il2CppScheduleOne.NPCs.NPCHealth), "KnockOut", typeof(void));
            yield return Method(c, typeof(Il2CppScheduleOne.NPCs.NPCHealth), "Die", typeof(void));
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static IEnumerable<NativeContract> SupplementChapter3JobQuest(string c)
    {
        yield return new NativeConstructorContract(c, typeof(S1API.Quests.Quest), Type.EmptyTypes) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static IEnumerable<NativeContract> SupplementChapter3QaConsoleCommand(string c)
    {
        yield return new NativeTypeNameContract(c, "S1API.Console.CustomConsoleRegistry");
            yield return new NativeMethodContract(c, typeof(S1API.Console.BaseConsoleCommand).Assembly.GetType("S1API.Console.CustomConsoleRegistry", true)!, "Register",
                new[] { typeof(S1API.Console.BaseConsoleCommand) }, typeof(void), true, false) { LookupFlags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static IEnumerable<NativeContract> SupplementIl2CppChapter3RaidWorld(string c)
    {
        var slots = typeof(S1API.Items.ItemSlotInstance);
        // The release and prerelease share the CLR version. Keep the forwarding
        // checks below for every supported build, including the release.
        yield return slots.Assembly.GetName().Version == new Version(3, 2, 1, 0)
            ? new NativeAssemblyVersionContract(c, slots, new Version(3, 2, 1, 0), "3.2.1+a4cbdd9e")
            : new NativeAssemblyVersionContract(c, slots, new Version(3, 3, 0, 0), "3.3.0+9575a18c")
                { AlternateInformationalVersionPrefix = "3.3.0-beta.3+74f61531" };
            yield return new NativeFirstCallContract(c,
                new NativeMethodContract(c, typeof(S1API.Items.ItemSlotInstance), "AddQuantity", new[] { typeof(int) }, typeof(void), false, false),
                new NativeMethodContract(c, typeof(Il2CppScheduleOne.ItemFramework.ItemSlot), "ChangeQuantity", new[] { typeof(int), typeof(bool) }, typeof(void), false, false), 0x16);
            yield return new NativeFirstCallContract(c,
                new NativeMethodContract(c, typeof(S1API.Items.ItemSlotInstance), "get_Quantity", Type.EmptyTypes, typeof(int), false, false),
                new NativeMethodContract(c, typeof(Il2CppScheduleOne.ItemFramework.ItemSlot), "get_Quantity", Type.EmptyTypes, typeof(int), false, false));
            yield return new NativeMethodContract(c, typeof(S1API.Items.ItemSlotInstance), "AddQuantity", new[] { typeof(int) }, typeof(void), false, false);
            yield return new NativePropertyContract(c, typeof(S1API.Entities.Player), "Local", typeof(S1API.Entities.Player), true, false, true);
            yield return new NativePropertyContract(c, typeof(S1API.Entities.Player), "IsInVehicle", typeof(bool), true, false, false);
            yield return new NativePropertyContract(c, typeof(S1API.Entities.Player), "CurrentProperty", typeof(S1API.Property.PropertyWrapper), true, false, false);
            yield return new NativePropertyContract(c, typeof(S1API.Entities.Player), "CrimeData", typeof(S1API.Law.PlayerCrimeData), true, false, false);
            yield return new NativePropertyContract(c, typeof(S1API.Entities.Player), "IsArrested", typeof(bool), true, false, false);
            yield return new NativePropertyContract(c, typeof(S1API.Law.PlayerCrimeData), "CurrentPursuitLevel", typeof(S1API.Law.PursuitLevel), true, false, false);
            yield return new NativeConstantContract(c, typeof(S1API.Law.PursuitLevel), "Arresting", typeof(S1API.Law.PursuitLevel), 2);
            var quality = new Dictionary<string, long> { ["Trash"] = 0, ["Poor"] = 1, ["Standard"] = 2, ["Premium"] = 3, ["Heavenly"] = 4 };
            yield return new NativeEnumContract(c, typeof(Il2CppScheduleOne.ItemFramework.EQuality), quality);
            yield return new NativeEnumContract(c, typeof(S1API.Products.Quality), quality);
            yield return new NativeAssignableContract(c, typeof(UnityEngine.Object), typeof(Il2CppFishNet.Managing.Server.ServerManager), true);
            yield return new NativeAssignableContract(c, typeof(UnityEngine.Object), typeof(Il2CppScheduleOne.Property.Property), true);
            yield return new NativeAssignableContract(c, typeof(UnityEngine.Object), typeof(Il2CppScheduleOne.Product.ProductItemInstance), false);
            yield return new NativeAssignableContract(c, typeof(UnityEngine.Object), typeof(S1API.Storages.StorageInstance), false);
            yield return new NativeAssignableContract(c, typeof(UnityEngine.Object), typeof(S1API.Items.ItemSlotInstance), false);
            yield return new NativeAssignableContract(c, typeof(UnityEngine.Object), typeof(S1API.Products.PackagingDefinition), false);
            yield return Method(c, typeof(Il2CppScheduleOne.ItemFramework.ItemSlot), "ChangeQuantity", typeof(void), typeof(int), typeof(bool));
            yield return Method(c, typeof(Il2CppScheduleOne.Storage.StorageEntity), "SetItemSlotQuantity", typeof(void), typeof(int), typeof(int));
            yield return Method(c, typeof(Il2CppScheduleOne.EntityFramework.BuildableItem), "GetSaveData", typeof(Il2CppScheduleOne.Persistence.Datas.DynamicSaveData));
            yield return Method(c, typeof(Il2CppScheduleOne.Persistence.ISaveable), "WriteData", typeof(Il2CppSystem.Collections.Generic.List<string>), typeof(string));
            yield return new NativePropertyContract(c, typeof(Il2CppScheduleOne.EntityFramework.BuildableItem), "HasChanged", typeof(bool), true, true, false);
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static IEnumerable<NativeContract> SupplementOcRelease1PhoneCallDefinition(string c)
    {
        yield return new NativeAssignableContract(c, typeof(S1API.PhoneCalls.PhoneCallDefinition), typeof(global::OrganizedCrime.Runtime.OcRelease1PhoneCallDefinition), true);
            yield return new NativeTypeShapeContract(c, typeof(S1API.PhoneCalls.PhoneCallDefinition), typeof(object), true, false, false);
            yield return new NativePropertyContract(c, typeof(global::OrganizedCrime.Runtime.OcRelease1PhoneCallDefinition), "Data", typeof(Il2CppScheduleOne.ScriptableObjects.PhoneCallData), true, false, false);
            yield return new NativeConstructorContract(c, typeof(global::OrganizedCrime.Runtime.OcRelease1PhoneCallDefinition), new[] { typeof(string), typeof(string[]) });
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static IEnumerable<NativeContract> SupplementRelease1KeepTheLightsOffQuest(string c)
    {
        yield return new NativeConstructorContract(c, typeof(S1API.Quests.Quest), Type.EmptyTypes) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static IEnumerable<NativeContract> SupplementRelease1LockdownGatePatch(string c)
    {
        yield return Method(c, typeof(Il2CppScheduleOne.Law.CurfewManager), "OnUncappedMinPass", typeof(void));
            yield return new NativePropertyContract(c, typeof(Il2CppScheduleOne.Law.CurfewManager), "IsCurrentlyActive", typeof(bool), true, true, false);
            yield return new NativePropertyContract(c, typeof(Il2CppScheduleOne.Law.CurfewManager), "IsHardCurfewActive", typeof(bool), true, true, false);
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static IEnumerable<NativeContract> SupplementRelease1ProtectionGatePatch(string c)
    {
        yield return Method(c, typeof(Il2CppScheduleOne.Law.LawManager), "PoliceCalled", typeof(void), typeof(Il2CppScheduleOne.PlayerScripts.Player), typeof(Il2CppScheduleOne.Law.Crime));
            yield return Method(c, typeof(Il2CppScheduleOne.Law.PatrolInstance), "StartPatrol", typeof(void));
            yield return Method(c, typeof(Il2CppScheduleOne.Law.LawManager), "StartFootpatrol", typeof(Il2CppScheduleOne.NPCs.Behaviour.PatrolGroup), typeof(Il2CppScheduleOne.NPCs.Behaviour.FootPatrolRoute), typeof(int));
            yield return Method(c, typeof(Il2CppScheduleOne.Law.VehiclePatrolInstance), "StartPatrol", typeof(void));
            yield return Method(c, typeof(Il2CppScheduleOne.Law.LawManager), "StartVehiclePatrol", typeof(Il2CppScheduleOne.Police.PoliceOfficer), typeof(Il2CppScheduleOne.NPCs.Behaviour.VehiclePatrolRoute));
            yield return Method(c, typeof(Il2CppScheduleOne.Law.SentryInstance), "StartEntry", typeof(void));
            yield return Method(c, typeof(Il2CppScheduleOne.Law.CheckpointInstance), "EnableCheckpoint", typeof(void));
            yield return Method(c, typeof(Il2CppScheduleOne.Law.CheckpointManager), "SetCheckpointEnabled", typeof(void), typeof(Il2CppScheduleOne.Law.CheckpointManager.ECheckpointLocation), typeof(bool), typeof(int));
            yield return Method(c, typeof(Il2CppScheduleOne.NPCs.Behaviour.CallPoliceBehaviour), "IsTargetValid", typeof(bool));
            yield return new NativePropertyContract(c, typeof(Il2CppScheduleOne.PlayerScripts.Player), "Pointer", typeof(IntPtr), true, false, false);
            yield return new NativeEnumContract(c, typeof(Il2CppScheduleOne.Law.CheckpointManager.ECheckpointLocation), new Dictionary<string, long>
            {
                ["Western"] = 0, ["Docks"] = 1, ["NorthResidential"] = 2, ["WestResidential"] = 3,
            });
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static IEnumerable<NativeContract> SupplementRelease1RoomWithNoNameQuest(string c)
    {
        yield return new NativeConstructorContract(c, typeof(S1API.Quests.Quest), Type.EmptyTypes) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static IEnumerable<NativeContract> SupplementRelease1ShortNoticeQuest(string c)
    {
        yield return new NativeConstructorContract(c, typeof(S1API.Quests.Quest), Type.EmptyTypes) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static IEnumerable<NativeContract> SupplementRelease1SmallCourtesyQuest(string c)
    {
        yield return new NativeConstructorContract(c, typeof(S1API.Quests.Quest), Type.EmptyTypes) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static IEnumerable<NativeContract> SupplementRelease1TheEnvelopeQuest(string c)
    {
        yield return new NativeConstructorContract(c, typeof(S1API.Quests.Quest), Type.EmptyTypes) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance };
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static IEnumerable<NativeContract> SupplementRelease1WrongAddressQuest(string c)
    {
        yield return new NativeConstructorContract(c, typeof(S1API.Quests.Quest), Type.EmptyTypes) { LookupFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance };
    }
    private static NativeMethodContract Method(string c, Type type, string name, Type returns, params Type[] parameters) =>
        new(c, type, name, parameters, returns, false, true) { LookupFlags = NativeContract.PublicMembers };
}
