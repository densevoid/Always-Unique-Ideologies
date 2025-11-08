using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using Verse;

[HarmonyPatch(typeof(FactionIdeosTracker), "ChooseOrGenerateIdeo")]
internal class FactionIdeosTracker__ChooseOrGenerateIdeo
{
    static bool Prefix(ref Ideo ___primaryIdeo, List<Ideo> ___ideosMinor, Faction ___faction, IdeoGenerationParms parms)
    {
        Log.Message("START");
        ___primaryIdeo = null;
        ___ideosMinor.Clear();
        Ideo result;
        if (!ModsConfig.IdeologyActive || parms.forceNoExpansionIdeo)
        {
            Log.Message("A");
            Ideo ideo = (___primaryIdeo = IdeoGenerator.GenerateNoExpansionIdeo((!___faction.def.allowedCultures.NullOrEmpty()) ? ___faction.def.allowedCultures[0] : DefDatabase<CultureDef>.AllDefs.RandomElement(), parms));
            Find.IdeoManager.Add(ideo);
        }
        else if (parms.fixedIdeo)
        {
            Log.Message("B");
            Ideo ideo2 = IdeoGenerator.MakeFixedIdeo(parms);
            ideo2.primaryFactionColor = ___faction.Color;
            ___primaryIdeo = ideo2;
            Find.IdeoManager.Add(ideo2);
        }
        else if (Find.IdeoManager.classicMode && Faction.OfPlayer != null && Faction.OfPlayer.ideos.PrimaryIdeo != null)
        {
            Log.Message("C");
            ___primaryIdeo = Faction.OfPlayer.ideos.PrimaryIdeo;
        }
        else if (
            (
                Rand.Chance(0.2f) 
                || Find.IdeoManager.IdeosListForReading.Count((Ideo i) => !i.solid) >= 10 
                || ___faction.def.hidden
            ) 
            && 
            Find.IdeoManager.IdeosListForReading.Where(
                (Ideo x) => IdeoUtility.CanUseIdeo(___faction.def, x, parms) 
                && !x.solid)
            .TryRandomElement(out result))
        {
            Log.Message("D");
            ___primaryIdeo = result;
        }
        else
        {
            Log.Message("E");
            Ideo ideo3 = IdeoGenerator.GenerateIdeo(parms);
            ideo3.primaryFactionColor = ___faction.Color;
            ___primaryIdeo = ideo3;
            Find.IdeoManager.Add(ideo3);
        }

        return false; // Пропускаем выполнение оригинального метода
    }
    /* private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator il)
     {
         List<CodeInstruction> list = new List<CodeInstruction>(instructions);
         int num = -1;
         int num2 = 0;
         List<Label> labels = new List<Label>();
         for (int i = num2; i < list.Count - 2; i++)
         {
             if (list[i].opcode == OpCodes.Ldc_R4 && (float)list[i].operand == 0.2f)
             {
                 labels = list[i].labels;
                 list[i].labels = new List<Label> { default(Label) };
                 num = i;
                 num2 = i + 1;
                 break;
             }
         }
         for (int j = num2; j < list.Count - 1; j++)
         {
             if (list[j].opcode == OpCodes.Ldfld && list[j].operand is FieldInfo fieldInfo && fieldInfo == AccessTools.Field(typeof(FactionDef), "hidden"))
             {
                 Label label = (Label)list[j + 1].operand;
                 List<CodeInstruction> list2 = new List<CodeInstruction>();
                 if (num != -1)
                 {
                     CodeInstruction val = new CodeInstruction(OpCodes.Leave, (object)label);
                     val.labels = labels;
                     list2.Add(val);
                     list.InsertRange(num, list2);
                 }
                 break;
             }
         }
         return list;
     }*/
}