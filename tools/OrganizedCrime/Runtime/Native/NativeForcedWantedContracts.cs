using S1API.Entities;
using S1API.Law;
using S1API.Property;
using NativePlayer = Il2CppScheduleOne.PlayerScripts.Player;
using NativeCrime = Il2CppScheduleOne.PlayerScripts.PlayerCrimeData;

namespace OrganizedCrime.Runtime.Native;

// OC-74 pins and the additional native reads found in the live OC-156 source survey.
// Kept out of adapter source so existing source-boundary pins still inspect only
// the operations an adapter performs. No static initializer resolves game types.
public static class NativeForcedWantedContracts
{
    public static IReadOnlyList<NativeContract> WantedWriter()
    {
        const string consumer = "S1ApiChapter3WantedWriter";
        return new NativeContract[]
        {
            LocalPlayer(consumer),
            CrimeData(consumer),
            PursuitRead(consumer),
            PursuitValues(consumer),
            new NativeMethodContract(consumer, typeof(LawManager), "SetWantedLevel",
                new[] { typeof(Player), typeof(PursuitLevel) }, typeof(void), true, false),
        };
    }

    public static IReadOnlyList<NativeContract> CurfewReader()
    {
        const string consumer = "S1ApiChapter3CurfewReader";
        return new NativeContract[]
        {
            new NativeTypeShapeContract(consumer, typeof(CurfewManager), typeof(object), true, true, false),
            new NativePropertyContract(consumer, typeof(CurfewManager), "IsCurrentlyActive", typeof(bool), true, false, true),
            new NativeConstantContract(consumer, typeof(CurfewManager), "CurfewStartTime", typeof(int), 2100),
        };
    }

    public static IReadOnlyList<NativeContract> ExposureReader()
    {
        const string consumer = "S1ApiChapter3PlayerExposureReader";
        return new NativeContract[]
        {
            LocalPlayer(consumer),
            CrimeData(consumer),
            PursuitRead(consumer),
            PursuitValues(consumer),
            new NativePropertyContract(consumer, typeof(Player), "IsInVehicle", typeof(bool), true, false, false),
            new NativePropertyContract(consumer, typeof(Player), "CurrentProperty", typeof(PropertyWrapper), true, false, false),
            new NativePropertyContract(consumer, typeof(Player), "IsArrested", typeof(bool), true, false, false),
            new NativePropertyContract(consumer, typeof(PropertyWrapper), "PropertyCode", typeof(string), true, false, false),
        };
    }

    public static IReadOnlyList<NativeContract> PursuitHold()
    {
        const string consumer = "S1ApiChapter3PursuitHold";
        return new NativeContract[]
        {
            LocalPlayer(consumer),
            CrimeData(consumer),
            PursuitRead(consumer),
            PursuitValues(consumer),
            new NativePropertyContract(consumer, typeof(PlayerCrimeData), "TimeSinceSighted", typeof(float), true, false, false)
                { ForbidsSet = true },
            new NativeMethodContract(consumer, typeof(PlayerCrimeData), "GetSearchTime", Type.EmptyTypes, typeof(float), false, false),
            // Existing OC-74 compatibility pin; this adapter deliberately does not invoke it.
            new NativeMethodContract(consumer, typeof(PlayerCrimeData), "SetPursuitLevel",
                new[] { typeof(PursuitLevel) }, typeof(void), false, false),
            new NativePropertyContract(consumer, typeof(NativePlayer), "Local", typeof(NativePlayer), true, false, true),
            new NativePropertyContract(consumer, typeof(NativePlayer), "CrimeData", typeof(NativeCrime), true, false, false),
            new NativePropertyContract(consumer, typeof(NativeCrime), "TimeSinceSighted", typeof(float), true, true, false),
        };
    }

    private static NativeContract LocalPlayer(string consumer) =>
        new NativePropertyContract(consumer, typeof(Player), "Local", typeof(Player), true, false, true);
    private static NativeContract CrimeData(string consumer) =>
        new NativePropertyContract(consumer, typeof(Player), "CrimeData", typeof(PlayerCrimeData), true, false, false);
    private static NativeContract PursuitRead(string consumer) =>
        new NativePropertyContract(consumer, typeof(PlayerCrimeData), "CurrentPursuitLevel", typeof(PursuitLevel), true, false, false);
    private static NativeContract PursuitValues(string consumer) =>
        new NativeEnumContract(consumer, typeof(PursuitLevel), new Dictionary<string, long>
        {
            ["None"] = 0, ["Investigating"] = 1, ["Arresting"] = 2, ["NonLethal"] = 3, ["Lethal"] = 4,
        });
}
