using System.Globalization;
using System.Runtime.CompilerServices;
using Il2CppScheduleOne.PlayerScripts;

namespace OrganizedCrime.Runtime.Native;

// Never access a game object while constructing the deferred reader list.
public static class NativeLiveProbeReaders
{
    public static IReadOnlyList<NativeContract> Contracts => new NativeContract[]
    {
        new NativePropertyContract("NativeLiveProbeReaders", typeof(Player), "Local", typeof(Player), true, false, true),
        new NativePropertyContract("NativeLiveProbeReaders", typeof(Player), "CrimeData", typeof(PlayerCrimeData), true, false, false),
        new NativePropertyContract("NativeLiveProbeReaders", typeof(PlayerCrimeData), "TimeSinceSighted", typeof(float), true, false, false),
    };

    public static IEnumerable<NativeLiveProbe> Create() => new[]
    {
        new NativeLiveProbe("Player.Local", ReadLocalPresence),
        new NativeLiveProbe("Player.Local.CrimeData.TimeSinceSighted", ReadTimeSinceSighted),
    };

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static string ReadLocalPresence() => Player.Local is null ? "absent" : "present";

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static string ReadTimeSinceSighted()
    {
        var value = Player.Local?.CrimeData?.TimeSinceSighted;
        return value?.ToString("R", CultureInfo.InvariantCulture) ?? "unavailable";
    }
}