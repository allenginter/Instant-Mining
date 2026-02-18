using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace InstantOreMiner
{
    [BepInPlugin("com.allen.instantoreminer", "Instant Ore Miner", "1.0.0")]
    public class InstantOreMiner : BaseUnityPlugin
    {
        void Awake()
        {
            Harmony.CreateAndPatchAll(typeof(InstantOreMiner));
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(MineRock5), nameof(MineRock5.Damage))]
        static bool MineRock5_Prefix(MineRock5 __instance, HitData hit)
        {
            if (hit.m_attacker != null && hit.m_damage.m_pickaxe > 0f)
            {
                // We use m_point to tell the game where the pickaxe landed
                float damageRadius = 100f;
                float damageAmount = 9999f;

                __instance.GetComponent<ZNetView>()?.InvokeRPC(ZNetView.Everybody, "AreaDamage", new object[] { hit.m_point, damageRadius, damageAmount });

                // Set the initial hit to 0 so we don't trigger a double-damage loop
                hit.m_damage.m_pickaxe = 0f;
            }
            return true;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(MineRock), nameof(MineRock.Damage))]
        static bool MineRock_Prefix(MineRock __instance, HitData hit)
        {
            if (hit.m_attacker != null && hit.m_damage.m_pickaxe > 0f)
            {
                hit.m_damage.m_pickaxe = 9999f;
            }
            return true;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(Destructible), nameof(Destructible.Damage))]
        static bool Destructible_Prefix(Destructible __instance, HitData hit)
        {
            if (hit.m_attacker != null && hit.m_damage.m_pickaxe > 0f)
            {
                hit.m_damage.m_pickaxe = 9999f;
            }
            return true;
        }
    }
}