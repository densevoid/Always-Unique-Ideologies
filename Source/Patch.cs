using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using Verse;

[HarmonyPatch(typeof(FactionIdeosTracker), "ChooseOrGenerateIdeo")]
internal class FactionIdeosTracker__ChooseOrGenerateIdeo
{
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator il)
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
    }
}

[HarmonyPatch(typeof(IdeoUtility), "GenerateRandomMemes")]
internal class IdeoUtility_GenerateRandomMemes_Patch
{
    [HarmonyPatch("GenerateRandomMemes", new Type[] { typeof(int), typeof(IdeoGenerationParms) })]
    static bool Prefix(ref int count, IdeoGenerationParms parms)
    {
        //Проверяем происходит ли генерация идеологии во время создания мира, иначе увеличиваем количество возможных мемов
        var stackTrace = new StackTrace();
        var frames = stackTrace.GetFrames();
        var isWorldGen = false;

        foreach (var frame in frames)
        {
            var method = frame.GetMethod();
            if (method.Name == "GenerateWorld")
            {
                isWorldGen = true;
            }
        }

        if (!isWorldGen)
        {
            var extraCount = Rand.RangeInclusive(0, AlwaysUniqueIdeologies.settings.extraMemesCount);
            count += extraCount;
        }

        return true;
    }
}