using System.Reflection;
using System.Reflection.Emit;
using Verse;
using HarmonyLib;
// ReSharper disable InconsistentNaming
// ReSharper disable UnusedType.Global

namespace DetGlitterFix;

[StaticConstructorOnStartup]
public class HarmonyPatches
{
    static HarmonyPatches()
    {
        Log.Message("[DetGlitterFix] Patching Harmony patch");
        var harmonyInstance = new Harmony("Gulp1n.DetGlitterFix");
        var assembly = Assembly.GetExecutingAssembly();
        harmonyInstance.PatchAll(assembly);

    }
}

[HarmonyPatch(typeof(HediffSet), nameof(HediffSet.HasRegeneration), MethodType.Getter)]
static class HediffSet_HasRegeneration_Patch
{
    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var codes = new List<CodeInstruction>(instructions);

        for (var i = 0; i < codes.Count; i++)
        {
            if (codes[i].Calls(AccessTools.PropertyGetter(typeof(ModsConfig), nameof(ModsConfig.AnomalyActive))))
            {
                for (int j = 0; j < 4; j++)
                {
                    codes[i + j].opcode = OpCodes.Nop;
                }
                
                break;
            }
        }

        return codes;
    }
}

[HarmonyPatch(typeof(Pawn_HealthTracker), nameof(Pawn_HealthTracker.HealthTickInterval))]
static class Pawn_HealthTracker_HealthTickInterval_Patch
{
    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var codes = new List<CodeInstruction>(instructions);

        for (var i = 0; i < codes.Count; i++)
        {
            if (codes[i].Calls(AccessTools.PropertyGetter(typeof(ModsConfig), nameof(ModsConfig.AnomalyActive))))
            {
                for (int j = 0; j < 2; j++)
                {
                    codes[i + j].opcode = OpCodes.Nop;
                }
                
                break;
            }
        }

        return codes;
    }
}

[HarmonyPatch(typeof(HediffStatsUtility), nameof(HediffStatsUtility.SpecialDisplayStats))]
static class HediffStatsUtility_SpecialDisplayStats_Patch
{
    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var codes = new List<CodeInstruction>(instructions);

        for (var i = 0; i < codes.Count; i++)
        {
            if (codes[i].Calls(AccessTools.PropertyGetter(typeof(ModsConfig), nameof(ModsConfig.AnomalyActive))))
            {
                for (int j = 0; j < 2; j++)
                {
                    codes[i + j].opcode = OpCodes.Nop;
                }
                
                break;
            }
        }

        return codes;
    }
}