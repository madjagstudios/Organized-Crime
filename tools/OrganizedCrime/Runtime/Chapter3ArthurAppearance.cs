using S1API.Entities;
using S1API.Entities.Appearances.AccessoryFields;
using S1API.Entities.Appearances.CustomizationFields;
using S1API.Entities.Appearances.FaceLayerFields;
using UnityEngine;

namespace OrganizedCrime.Runtime;

/// <summary>
/// Arthur Selby's look, in one place. Applied through
/// <c>builder.WithAppearanceDefaults</c> at prefab time, because S1API
/// refuses to spawn a physical custom NPC whose Avatar child is not
/// active ("native Awake reference graph is invalid: Avatar(active)"),
/// and only prefab-time appearance defaults give the native side a
/// buildable avatar before the spawn guard runs. A post-spawn clone
/// comes too late: the NPC never spawns.
/// S1API constants keep S1API's own mixed-case path convention
/// (e.g. <c>Avatar/Accessories/Head/FlatCap/FlatCap</c>); the bare
/// strings match the game resource container's lowercase listing
/// exactly. Accessories need the constant: a lowercase accessory path
/// resolves through the runtime verifier's fallbacks but never renders.
/// <c>ExpectedPaths</c> lists every path the look needs so
/// the runtime can verify each resolves and warn per unresolved path.
/// </summary>
public static class Chapter3ArthurAppearance
{
    public static IReadOnlyList<Native.NativeContract> Contracts => Native.NativeStoryContracts.Chapter3ArthurAppearance();

    public const string OldPersonWrinklesPath = "avatar/layers/face/oldpersonwrinkles";
    public const string ButtonUpPath = "avatar/layers/top/buttonup";
    public const string JeansPath = "avatar/layers/bottom/jeans";
    public const string ChevronPath = FacialHairAccessory.Chevron;

    /// <summary>
    /// Every resource path the look needs, in application order: hair,
    /// face layers, body layers, then accessories. The runtime
    /// verifies each resolves and logs one line per unresolved path.
    /// </summary>
    public static readonly IReadOnlyList<string> ExpectedPaths = new[]
    {
        HairStyle.BowlCut,
        Face.Agitated,
        OldPersonWrinklesPath,
        ButtonUpPath,
        JeansPath,
        ChevronPath,
        Head.FlatCap,
        Chest.Blazer,
        Feet.DressShoes,
        Waist.Belt,
        Neck.GoldChain,
    };

    public static void ApplyTo(NPCPrefabBuilder builder)
    {
        if (builder is null) return;
        builder.WithAppearanceDefaults(appearance =>
        {
            appearance.Gender = 0.0f;
            appearance.Height = 0.9822339f;
            appearance.Weight = 0.700238f;
            appearance.SkinColor = new Color32(180, 144, 113, 255);
            appearance.LeftEyeLidColor = new Color32(0, 0, 0, 0);
            appearance.RightEyeLidColor = new Color32(0, 0, 0, 0);
            appearance.EyeBallTint = new Color32(255, 255, 255, 255);
            appearance.EyeballMaterialIdentifier = "";
            appearance.PupilDilation = 0.65f;
            appearance.EyebrowScale = 1.064336f;
            appearance.EyebrowThickness = 1.246624f;
            appearance.EyebrowRestingHeight = -0.521843f;
            appearance.EyebrowRestingAngle = 1.0f;
            appearance.LeftEye = (0.5197827f, 0.5f);
            appearance.RightEye = (0.5197827f, 0.5f);
            appearance.HairPath = HairStyle.BowlCut;
            appearance.HairColor = new Color32(63, 49, 36, 255);
            appearance.WithFaceLayer<Face>(Face.Agitated, new Color32(0, 0, 0, 255));
            appearance.WithFaceLayer(OldPersonWrinklesPath, new Color32(0, 0, 0, 133));
            appearance.WithBodyLayer(ButtonUpPath, new Color32(237, 237, 237, 255));
            appearance.WithBodyLayer(JeansPath, new Color32(31, 42, 68, 255));
            appearance.WithAccessoryLayer<FacialHairAccessory>(ChevronPath, new Color32(59, 42, 32, 255));
            appearance.WithAccessoryLayer<Head>(Head.FlatCap, new Color32(58, 58, 58, 255));
            appearance.WithAccessoryLayer<Chest>(Chest.Blazer, new Color32(31, 42, 68, 255));
            appearance.WithAccessoryLayer<Feet>(Feet.DressShoes, new Color32(26, 26, 26, 255));
            appearance.WithAccessoryLayer<Waist>(Waist.Belt, new Color32(26, 26, 26, 255));
            appearance.WithAccessoryLayer<Neck>(Neck.GoldChain, new Color32(212, 175, 55, 255));
        });
    }
}
