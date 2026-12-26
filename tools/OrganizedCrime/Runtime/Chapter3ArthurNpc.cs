using S1API.Entities;

namespace OrganizedCrime.Runtime;

/// <summary>
/// Arthur Selby. Uses S1API's parameterless <c>protected NPC()</c>
/// constructor, the one for physical NPCs. Nell uses the deprecated
/// four-argument constructor, which is for contacts with no body, and four
/// missions depend on her contact identity, so hers isn't reused. Arthur is
/// persistent: S1API writes custom NPCs to the save's <c>NPCs.json</c> with
/// no opt-out, and he should survive a reload.
/// </summary>
public sealed class Chapter3ArthurNpc : NPC
{
    public static IReadOnlyList<Native.NativeContract> Contracts => Native.NativeStoryContracts.Chapter3ArthurNpc();

    /// <summary>
    /// The installed build declares <c>IsPhysical</c> as
    /// <c>public virtual bool</c> resolved per type through an internal
    /// role declaration resolver, so overriding it is the one public
    /// way to declare a subclass physical.
    /// </summary>
    public override bool IsPhysical => true;

    protected override void ConfigurePrefab(NPCPrefabBuilder builder)
    {
        if (builder is null) return;
        builder.WithIdentity(Chapter3ArthurIds.NpcId, Chapter3ArthurIds.FirstName, Chapter3ArthurIds.LastName);
        // The full look lives in Chapter3ArthurAppearance and is defined
        // here, at prefab time: S1API refuses to spawn a physical custom
        // NPC whose Avatar is not active, and a post-spawn clone comes
        // too late because the NPC never spawns.
        Chapter3ArthurAppearance.ApplyTo(builder);
    }
}
