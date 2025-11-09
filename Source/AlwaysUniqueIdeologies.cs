using HarmonyLib;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using Verse;

public class AlwaysUniqueIdeologies : Mod
{
    public static AlwaysUniqueIdeologiesSettings settings;

    public AlwaysUniqueIdeologies(ModContentPack content) : base(content)
    {
        settings = GetSettings<AlwaysUniqueIdeologiesSettings>();
        new Harmony("densevoid.alwaysuniqideo").PatchAll(Assembly.GetExecutingAssembly());
    }
    public override void DoSettingsWindowContents(Rect inRect)
    {
        Listing_Standard listingStandard = new Listing_Standard();
        listingStandard.Begin(inRect);
        listingStandard.Label("Extra memes count: " + settings.extraMemesCount);
        settings.extraMemesCount = Mathf.RoundToInt(listingStandard.Slider(settings.extraMemesCount, 0, 6));
        listingStandard.End();
        base.DoSettingsWindowContents(inRect);
    }
    public override string SettingsCategory()
    {
        return "Always Unique Ideologies";
    }
}
public class AlwaysUniqueIdeologiesSettings : ModSettings
{
    public int extraMemesCount = 0;

    /// <summary>
    /// The part that writes our settings to file. Note that saving is by ref.
    /// </summary>
    public override void ExposeData()
    {
        Scribe_Values.Look(ref extraMemesCount, "extraMemes");
        base.ExposeData();
    }
}
