namespace OrganizedCrime.Runtime.Native;

// OC-156: fixed metadata expectations for composition-owned reads and lifecycle events.
public static class NativeCompositionContracts
{
    public static IReadOnlyList<NativeContract> Chapter3Module()
    {
        const string c = "Chapter3Module";
        return new NativeContract[]
        {
            new NativeConstantContract(c, typeof(global::S1API.Law.PursuitLevel), "Arresting", typeof(global::S1API.Law.PursuitLevel), (int)2),
            new NativePropertyContract(c, typeof(global::UnityEngine.Time), "realtimeSinceStartup", typeof(float), true, false, true),
        };
    }

    public static IReadOnlyList<NativeContract> MelonEngineAdapters()
    {
        const string c = "MelonEngineAdapters";
        return new NativeContract[]
        {
            new NativeConstantContract(c, typeof(global::Il2CppScheduleOne.GameTime.SleepController.EPhase), "RunningSleepEvents", typeof(global::Il2CppScheduleOne.GameTime.SleepController.EPhase), (int)2),
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "add_OnLoadComplete", new Type[] { typeof(global::System.Action) }, typeof(void), true, false),
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "add_OnPreLoad", new Type[] { typeof(global::System.Action) }, typeof(void), true, false),
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "add_OnPreSceneChange", new Type[] { typeof(global::System.Action) }, typeof(void), true, false),
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "add_OnSaveComplete", new Type[] { typeof(global::System.Action) }, typeof(void), true, false),
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "add_OnSaveStart", new Type[] { typeof(global::System.Action) }, typeof(void), true, false),
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "remove_OnLoadComplete", new Type[] { typeof(global::System.Action) }, typeof(void), true, false),
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "remove_OnPreLoad", new Type[] { typeof(global::System.Action) }, typeof(void), true, false),
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "remove_OnPreSceneChange", new Type[] { typeof(global::System.Action) }, typeof(void), true, false),
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "remove_OnSaveComplete", new Type[] { typeof(global::System.Action) }, typeof(void), true, false),
            new NativeMethodContract(c, typeof(global::S1API.Lifecycle.GameLifecycle), "remove_OnSaveStart", new Type[] { typeof(global::System.Action) }, typeof(void), true, false),
            new NativeMethodContract(c, typeof(global::UnityEngine.Input), "GetKeyDown", new Type[] { typeof(global::UnityEngine.KeyCode) }, typeof(bool), true, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.NetworkSingleton<global::Il2CppScheduleOne.GameTime.SleepController>), "Instance", typeof(global::Il2CppScheduleOne.GameTime.SleepController), true, true, true),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.DevUtilities.Singleton<global::Il2CppScheduleOne.Persistence.LoadManager>), "Instance", typeof(global::Il2CppScheduleOne.Persistence.LoadManager), true, true, true),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.GameInput), "IsTyping", typeof(bool), true, true, true),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.GameTime.SleepController), "CurrentPhase", typeof(global::Il2CppScheduleOne.GameTime.SleepController.EPhase), true, true, false),
            new NativePropertyContract(c, typeof(global::Il2CppScheduleOne.Persistence.LoadManager), "LoadedGameFolderPath", typeof(string), true, true, false),
            new NativePropertyContract(c, typeof(global::UnityEngine.Time), "deltaTime", typeof(float), true, false, true),
        };
    }

    public static IReadOnlyList<NativeContract> IOcEngineAdapters() => new NativeContract[]
    {
        new NativeTypeNameContract("IOcEngineAdapters", "UnityEngine.KeyCode, UnityEngine.CoreModule"),
    };

    public static IReadOnlyList<NativeContract> IFishWarehousePropertyHost() => new NativeContract[]
    {
        new NativeTypeNameContract("IFishWarehousePropertyHost", "Il2CppScheduleOne.Persistence.Datas.PropertyData, Assembly-CSharp"),
        new NativeTypeNameContract("IFishWarehousePropertyHost", "Il2CppScheduleOne.Property.Property, Assembly-CSharp"),
    };
}
