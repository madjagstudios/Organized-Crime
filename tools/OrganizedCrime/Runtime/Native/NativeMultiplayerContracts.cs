namespace OrganizedCrime.Runtime.Native;

// OC-185: literal native surfaces for the shared network-only warehouse builder.
public static class NativeMultiplayerContracts
{
    public static IReadOnlyList<NativeContract> OcPeerReadyCondition()
    {
        const string c = "OcPeerReadyCondition";
        return new NativeContract[]
        {
            new NativeConstructorContract(c, typeof(Il2CppFishNet.Observing.ObserverCondition), new[] { typeof(IntPtr) }),
            new NativeMethodContract(c, typeof(Il2CppFishNet.Observing.ObserverCondition), "ConditionMet", new[] { typeof(Il2CppFishNet.Connection.NetworkConnection), typeof(bool), typeof(bool).MakeByRefType() }, typeof(bool), false, false),
            new NativeMethodContract(c, typeof(Il2CppFishNet.Observing.ObserverCondition), "Clone", Type.EmptyTypes, typeof(Il2CppFishNet.Observing.ObserverCondition), false, false),
            new NativeMethodContract(c, typeof(Il2CppFishNet.Observing.ObserverCondition), "GetConditionType", Type.EmptyTypes, typeof(Il2CppFishNet.Observing.ObserverConditionType), false, false),
            new NativeMethodContract(c, typeof(Il2CppFishNet.Observing.ObserverCondition), "Initialize", new[] { typeof(Il2CppFishNet.Object.NetworkObject) }, typeof(void), false, false),
            new NativeMethodContract(c, typeof(Il2CppFishNet.Observing.ObserverCondition), "Deinitialize", new[] { typeof(bool) }, typeof(void), false, false),
            new NativePropertyContract(c, typeof(Il2CppFishNet.Observing.ObserverCondition), "NetworkObject", typeof(Il2CppFishNet.Object.NetworkObject), true, true, false),
            new NativePropertyContract(c, typeof(Il2CppFishNet.Observing.ObserverCondition), "_isEnabled", typeof(bool), true, true, false),
            new NativePropertyContract(c, typeof(Il2CppFishNet.Connection.NetworkConnection), "IsLocalClient", typeof(bool), true, false, false),
            new NativePropertyContract(c, typeof(Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "Pointer", typeof(IntPtr), true, false, false),
            new NativeMethodContract(c, typeof(UnityEngine.ScriptableObject), "CreateInstance", Type.EmptyTypes, typeof(Multiplayer.OcPeerReadyCondition), true, false) { GenericArguments = new[] { typeof(Multiplayer.OcPeerReadyCondition) } },
            new NativeEnumContract(c, typeof(Il2CppFishNet.Observing.ObserverConditionType), new Dictionary<string, long> { ["Normal"] = 1, ["Timed"] = 2 }),
        };
    }

    public static IReadOnlyList<NativeContract> OcPeerObserverHold()
    {
        const string c = "OcPeerObserverHold";
        // This checks the loader assembly only. Admission still requires the
        // native observer dispatch self-test to pass at runtime.
        var injector = typeof(Il2CppInterop.Runtime.Injection.ClassInjector);
        return new NativeContract[]
        {
            injector.Assembly.GetName().Version == new Version(1, 5, 1, 0)
                ? new NativeAssemblyVersionContract(c, injector, new Version(1, 5, 1, 0))
                : new NativeAssemblyVersionContract(c, injector, new Version(1, 6, 0, 0), "1.6.0-ci.1191+0d422e33"),
            new NativeConstructorContract(c, typeof(Il2CppFishNet.Observing.ObserverCondition), new[] { typeof(IntPtr) }),
            new NativeMethodContract(c, typeof(Il2CppFishNet.Observing.ObserverCondition), "ConditionMet", new[] { typeof(Il2CppFishNet.Connection.NetworkConnection), typeof(bool), typeof(bool).MakeByRefType() }, typeof(bool), false, false),
            new NativeMethodContract(c, typeof(Il2CppFishNet.Observing.ObserverCondition), "GetIsEnabled", Type.EmptyTypes, typeof(bool), false, false),
            new NativeMethodContract(c, typeof(UnityEngine.Object), "Destroy", new[] { typeof(UnityEngine.Object) }, typeof(void), true, false),
            new NativeMethodContract(c, typeof(UnityEngine.Object), "op_Equality", new[] { typeof(UnityEngine.Object), typeof(UnityEngine.Object) }, typeof(bool), true, false),
            new NativeMethodContract(c, typeof(UnityEngine.Component), "GetComponentsInChildren", new[] { typeof(bool) }, typeof(Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppArrayBase<Il2CppFishNet.Object.NetworkObject>), false, false) { GenericArguments = new[] { typeof(Il2CppFishNet.Object.NetworkObject) } },
            new NativeMethodContract(c, typeof(UnityEngine.Component), "GetComponent", Type.EmptyTypes, typeof(Il2CppFishNet.Observing.NetworkObserver), false, false) { GenericArguments = new[] { typeof(Il2CppFishNet.Observing.NetworkObserver) } },
            new NativeMethodContract(c, typeof(UnityEngine.GameObject), "AddComponent", Type.EmptyTypes, typeof(Il2CppFishNet.Observing.NetworkObserver), false, false) { GenericArguments = new[] { typeof(Il2CppFishNet.Observing.NetworkObserver) } },
            new NativePropertyContract(c, typeof(UnityEngine.Component), "gameObject", typeof(UnityEngine.GameObject), true, false, false),
            new NativePropertyContract(c, typeof(Il2CppFishNet.Object.NetworkObject), "IsSpawned", typeof(bool), true, false, false),
            new NativePropertyContract(c, typeof(Il2CppFishNet.Object.NetworkObject), "NetworkObserver", typeof(Il2CppFishNet.Observing.NetworkObserver), true, true, false),
            new NativePropertyContract(c, typeof(Il2CppFishNet.Observing.NetworkObserver), "OverrideType", typeof(Il2CppFishNet.Observing.NetworkObserver.ConditionOverrideType), true, true, false),
            new NativePropertyContract(c, typeof(Il2CppFishNet.Observing.NetworkObserver), "ObserverConditionsInternal", typeof(Il2CppSystem.Collections.Generic.List<Il2CppFishNet.Observing.ObserverCondition>), true, true, false),
            new NativeEnumContract(c, typeof(Il2CppFishNet.Observing.NetworkObserver.ConditionOverrideType), new Dictionary<string, long> { ["AddMissing"] = 1, ["UseManager"] = 2, ["IgnoreManager"] = 3 }),
            new NativePropertyContract(c, typeof(Il2CppFishNet.InstanceFinder), "ServerManager", typeof(Il2CppFishNet.Managing.Server.ServerManager), true, false, true),
            new NativePropertyContract(c, typeof(Il2CppFishNet.Managing.Server.ServerManager), "Objects", typeof(Il2CppFishNet.Managing.Server.ServerObjects), true, false, false),
            new NativePropertyContract(c, typeof(Il2CppFishNet.Object.NetworkObject), "Observers", typeof(Il2CppSystem.Collections.Generic.HashSet<Il2CppFishNet.Connection.NetworkConnection>), true, true, false),
            new NativeMethodContract(c, typeof(Il2CppSystem.Collections.Generic.HashSet<Il2CppFishNet.Connection.NetworkConnection>), "Contains", new[] { typeof(Il2CppFishNet.Connection.NetworkConnection) }, typeof(bool), false, false),
            new NativeMethodContract(c, typeof(Il2CppFishNet.Managing.Server.ServerObjects), "RebuildObservers", new[] { typeof(Il2CppFishNet.Connection.NetworkConnection), typeof(bool) }, typeof(void), false, false),
            new NativePropertyContract(c, typeof(Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "Pointer", typeof(IntPtr), true, false, false),
            new NativeMethodContract(c, typeof(Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase), "TryCast", Type.EmptyTypes, typeof(Multiplayer.OcPeerReadyCondition), false, false) { GenericArguments = new[] { typeof(Multiplayer.OcPeerReadyCondition) } },
            new NativeConstructorContract(c, typeof(Il2CppSystem.Collections.Generic.List<Il2CppFishNet.Observing.ObserverCondition>), Type.EmptyTypes),
            new NativeMethodContract(c, typeof(Il2CppSystem.Collections.Generic.List<Il2CppFishNet.Observing.ObserverCondition>), "Add", new[] { typeof(Il2CppFishNet.Observing.ObserverCondition) }, typeof(void), false, false),
            new NativePropertyContract(c, typeof(Il2CppSystem.Collections.Generic.List<Il2CppFishNet.Observing.ObserverCondition>), "Count", typeof(int), true, false, false),
            new NativePropertyContract(c, typeof(Il2CppSystem.Collections.Generic.List<Il2CppFishNet.Observing.ObserverCondition>), "Item", typeof(Il2CppFishNet.Observing.ObserverCondition), true, true, false) { IndexParameters = new[] { typeof(int) } },
        };
    }

    public static IReadOnlyList<NativeContract> WarehouseNetworkPrefab()
    {
        const string c = "WarehouseNetworkPrefab";
        return new NativeContract[]
        {
            new NativeConstructorContract(c, typeof(global::UnityEngine.GameObject), new Type[] { typeof(string) }),
            new NativeMethodContract(c, typeof(global::Il2CppFishNet.Managing.Object.PrefabObjects), "AddObject", new Type[] { typeof(global::Il2CppFishNet.Object.NetworkObject), typeof(bool) }, typeof(void), false, false),
            new NativeMethodContract(c, typeof(global::Il2CppFishNet.Managing.Object.PrefabObjects), "GetObjectCount", new Type[] {  }, typeof(int), false, false),
            new NativeMethodContract(c, typeof(global::Il2CppFishNet.Object.NetworkObject), "UpdateNetworkBehaviours", new Type[] { typeof(global::Il2CppFishNet.Object.NetworkObject), typeof(byte).MakeByRefType() }, typeof(void), false, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "AddComponent", new Type[] {  }, typeof(global::Il2CppFishNet.Object.NetworkObject), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppFishNet.Object.NetworkObject) } },
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "AddComponent", new Type[] {  }, typeof(global::Il2CppScheduleOne.Property.Property), false, false) { GenericArguments = new Type[] { typeof(global::Il2CppScheduleOne.Property.Property) } },
            new NativeMethodContract(c, typeof(global::UnityEngine.GameObject), "SetActive", new Type[] { typeof(bool) }, typeof(void), false, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.JsonUtility), "FromJsonOverwrite", new Type[] { typeof(string), typeof(global::Il2CppSystem.Object) }, typeof(void), true, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Object), "DestroyImmediate", new Type[] { typeof(global::UnityEngine.Object) }, typeof(void), true, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Object), "op_Equality", new Type[] { typeof(global::UnityEngine.Object), typeof(global::UnityEngine.Object) }, typeof(bool), true, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Object), "op_Inequality", new Type[] { typeof(global::UnityEngine.Object), typeof(global::UnityEngine.Object) }, typeof(bool), true, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Transform), "SetPositionAndRotation", new Type[] { typeof(global::UnityEngine.Vector3), typeof(global::UnityEngine.Quaternion) }, typeof(void), false, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "PropertyCode", typeof(string), true, false, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Property.Property), "PropertyName", typeof(string), true, false, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.GameObject), "transform", typeof(global::UnityEngine.Transform), true, false, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.Transform), "position", typeof(global::UnityEngine.Vector3), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.Transform), "rotation", typeof(global::UnityEngine.Quaternion), true, true, false),
            new NativePropertyContract(c, typeof(Il2CppFishNet.Object.NetworkObject), "NetworkBehaviours", typeof(Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<Il2CppFishNet.Object.NetworkBehaviour>), true, true, false),
            new NativePropertyContract(c, typeof(Il2CppFishNet.Object.NetworkObject), "PrefabId", typeof(ushort), true, true, false),
            new NativePropertyContract(c, typeof(Il2CppFishNet.Object.NetworkObject), "SpawnableCollectionId", typeof(ushort), true, true, false),
            new NativeMethodContract(c, typeof(Il2CppFishNet.Managing.Object.PrefabObjects), "GetObject", new Type[] { typeof(bool), typeof(int) }, typeof(Il2CppFishNet.Object.NetworkObject), false, false),
            new NativeMethodContract(c, typeof(Il2CppSystem.Object), "GetIl2CppType", Type.EmptyTypes, typeof(Il2CppSystem.Type), false, false),
            new NativePropertyContract(c, typeof(Il2CppSystem.Type), "FullName", typeof(string), true, false, false),
            new NativePropertyContract(c, typeof(UnityEngine.Component), "gameObject", typeof(UnityEngine.GameObject), true, false, false),
            new NativeMethodContract(c, typeof(UnityEngine.Component), "GetComponentsInChildren", new Type[] { typeof(bool) }, typeof(Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppArrayBase<Il2CppFishNet.Object.NetworkObject>), false, false) { GenericArguments = new Type[] { typeof(Il2CppFishNet.Object.NetworkObject) } },
            new NativePropertyContract(c, typeof(Il2CppFishNet.InstanceFinder), "ServerManager", typeof(Il2CppFishNet.Managing.Server.ServerManager), true, false, true),
            new NativePropertyContract(c, typeof(Il2CppFishNet.InstanceFinder), "ClientManager", typeof(Il2CppFishNet.Managing.Client.ClientManager), true, false, true),
            new NativePropertyContract(c, typeof(Il2CppFishNet.Managing.Client.ClientManager), "Started", typeof(bool), true, true, false),
            new NativeAssignableContract(c, typeof(UnityEngine.Component), typeof(Il2CppFishNet.Object.NetworkObject), true),
            new NativeAssignableContract(c, typeof(UnityEngine.Component), typeof(Il2CppFishNet.Object.NetworkBehaviour), true),
            new NativeAssignableContract(c, typeof(Il2CppSystem.Object), typeof(Il2CppFishNet.Object.NetworkBehaviour), true),
            new NativeAssignableContract(c, typeof(Il2CppFishNet.Object.NetworkBehaviour), typeof(Il2CppScheduleOne.Delivery.LoadingDock), false),
        };
    }
}
