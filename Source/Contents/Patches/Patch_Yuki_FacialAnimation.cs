using System.Collections;
using HarmonyLib;
using Verse;

namespace UranvManosaba.Contents.Patches;

[StaticConstructorOnStartup]
internal static class YukiFacialAnimation
{
    static YukiFacialAnimation()
    {
        var facialAnimation = LoadedModManager.RunningModsListForReading.FirstOrDefault(mod =>
            string.Equals(mod.PackageIdPlayerFacing, "Nals.FacialAnimation", StringComparison.OrdinalIgnoreCase));
        var generatorType = facialAnimation?.assemblies.loadedAssemblies
            .Select(assembly => assembly.GetType("FacialAnimation.FaceTypeGenerator`1"))
            .FirstOrDefault(type => type != null);
        if (generatorType == null)
            return;

        // Limit FA's choices for Yuki and keep the original Def instances.
        foreach (var (part, defNames) in new[]
                 {
                     ("Brow", new[] { "BrowFutuuMayu", "BrowNormal" }),
                     ("Mouth", new[] { "MouthNormal" }),
                     ("Skin", new[] { "SkinNormal" }),
                     ("LidOption", new[] { "LidOptionNormal" })
                 })
        {
            var defType = generatorType.Assembly.GetType($"FacialAnimation.{part}TypeDef");
            if (defType == null)
                continue;

            var faceType = defNames
                .Select(defName => GenDefDatabase.GetDefSilentFail(defType, defName))
                .FirstOrDefault(def => def != null);
            if (faceType == null)
                continue;

            var choices = AccessTools.Field(generatorType.MakeGenericType(defType), "raceFaceTypeList");
            if (choices?.GetValue(null) is not IDictionary choicesByRace)
                continue;

            var fixedChoices = Array.CreateInstance(defType, 1);
            fixedChoices.SetValue(faceType, 0);
            choicesByRace[nameof(ModDefOf.UmThingRaceYuki)] = fixedChoices;
        }
    }
}
