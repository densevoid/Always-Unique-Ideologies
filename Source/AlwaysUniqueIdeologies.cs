using HarmonyLib;
using System.Reflection;
using Verse;

public class AlwaysUniqueIdeologies : Mod
{
    public AlwaysUniqueIdeologies(ModContentPack content) : base(content)
    {
        new Harmony("densevoid.alwaysuniqideo").PatchAll(Assembly.GetExecutingAssembly());
    }
}
