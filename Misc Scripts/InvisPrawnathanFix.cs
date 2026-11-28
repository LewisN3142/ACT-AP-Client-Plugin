using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HarmonyLib;
using System.Threading.Tasks;
using UnityEngine;

namespace ACTAP
{
    [HarmonyPatch(typeof(NPC_Prawnathan), "Awake")]
    class InvisPrawnathanFix
    {
        [HarmonyPostfix]
        static void Postfix(NPC_Prawnathan __instance)
        {
            __instance.transform.SetParent(null);
            __instance.gameObject.SetActive(true);
        }
    }

    [HarmonyPatch(typeof(NPC_Prawnathan), "Interact")]
    class PrawnathanInteractFix
    {
        [HarmonyPrefix]
        static bool Prefix(NPC_Prawnathan __instance)
        {
            bool seenGarbage = CrabFile.current.progressData[ProgressData.NewCarciniaProgress.SeenGarbageDayScene].unlocked;

            if (!seenGarbage)
            {
                return true;
            }

            __instance.nonShopkeepVariant = false;
            __instance.gameObject.SetActive(true);

            Vector3 vector3 = Util.ZeroY(Player.singlePlayer.transform.position - __instance.transform.position);
            if (__instance.facePlayerOnInteract)
                __instance.lookVector = vector3;
            Player.singlePlayer.SnapLook(-vector3);

            System.Collections.IEnumerator shopRoutine = (System.Collections.IEnumerator)AccessTools.Method(typeof(NPC_Prawnathan), "OpenShopRoutine").Invoke(__instance, null);
            __instance.StartCoroutine(shopRoutine);

            return false;
        }
    }

    [HarmonyPatch(typeof(NPC_Prawnathan), "TrashDayRoutine")]
    class PrawnathanTrashDayFix
    {
        [HarmonyPostfix]
        static void Postfix(NPC_Prawnathan __instance, ref System.Collections.IEnumerator __result)
        {
            __result = RestoreShopkeeperAfterTrashDay(__instance, __result);
        }

        static System.Collections.IEnumerator RestoreShopkeeperAfterTrashDay(
            NPC_Prawnathan prawnathan,
            System.Collections.IEnumerator trashDayRoutine)
        {
            yield return trashDayRoutine;
            prawnathan.nonShopkeepVariant = false;
            prawnathan.gameObject.SetActive(true);
        }
    }

    [HarmonyPatch(typeof(CutsceneSpot),"Awake")]
    class CutscenePrawnathanFix
    {
        [HarmonyPostfix]
        static void Postfix(CutsceneSpot __instance)
        {
            if (__instance.name == "PrawnathanSpot")
            {
                Transform child = __instance.transform.GetChild(0);
                if (child)
                {
                    child.gameObject.SetActive(true);
                }
            }
        }
    }
}
