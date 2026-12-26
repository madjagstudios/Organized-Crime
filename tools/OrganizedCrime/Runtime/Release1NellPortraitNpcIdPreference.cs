using MelonLoader;

namespace OrganizedCrime.Runtime;

/// <summary>
/// Reads the <c>OrganizedCrime.NellPortraitNpcId</c> preference. Empty, the default, means Nell's
/// usual portrait. Depends on MelonLoader, so the test project doesn't include this file.
/// </summary>
public static class Release1NellPortraitNpcIdPreference
{
    public static IReadOnlyList<Native.NativeContract> Contracts => Native.NativeStoryContracts.Release1NellPortraitNpcIdPreference();

    private const string CategoryIdentifier = "OrganizedCrime";
    private const string EntryIdentifier = "NellPortraitNpcId";
    private const string DefaultValue = "";

    public static string Read()
    {
        var category = MelonPreferences.GetCategory(CategoryIdentifier) ?? MelonPreferences.CreateCategory(CategoryIdentifier);
        var entry = category.GetEntry<string>(EntryIdentifier) ?? category.CreateEntry(EntryIdentifier, DefaultValue);
        return entry.Value ?? DefaultValue;
    }
}
