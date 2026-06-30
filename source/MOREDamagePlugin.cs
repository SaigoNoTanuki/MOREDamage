using BepInEx;
using GlobalEnums;
using UnityEngine;
using HarmonyLib;
using BepInEx.Configuration;

namespace MOREDamage
{
    [BepInPlugin("io.github.saigonotanuki.moredamage", "MORE Damage", "1.0.0")]
    public partial class MOREDamagePlugin : BaseUnityPlugin
    {
        private static ConfigEntry<int> multiplierConfig;
        
        private void Awake()
        {
            multiplierConfig = Config.Bind("General",
                                            "Multiplier",
                                            2,
                                            "Sets multiplier value. [Default: 2]");

            var harmony = new Harmony("io.github.saigonotanuki.moredamage");
            harmony.PatchAll();
            Logger.LogInfo("MORE Damage has loaded!");
        }

        [HarmonyPatch(typeof(HeroController), "TakeDamage")]
        public static class DamagePatcher
        {
            [HarmonyPrefix]
            public static void Prefix(GameObject go, CollisionSide damageSide, ref int damageAmount, HazardType hazardType, DamagePropertyFlags damagePropertyFlags)
            {
                damageAmount *= multiplierConfig.Value;
            }
        }
    }
}
