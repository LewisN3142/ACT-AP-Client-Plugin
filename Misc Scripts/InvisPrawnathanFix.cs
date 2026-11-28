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
            bool visitedAll = CrabFile.current.progressData[ProgressData.NewCarciniaProgress.VisitedAllShops].unlocked;

            if (!seenGarbage && !visitedAll)
            {
                return true;
            }

            __instance.nonShopkeepVariant = false;

            Vector3 vector3 = Util.ZeroY(Player.singlePlayer.transform.position - __instance.transform.position);
            if (__instance.facePlayerOnInteract)
                __instance.lookVector = vector3;
            Player.singlePlayer.SnapLook(-vector3);

            string routineName = seenGarbage ? "OpenShopRoutine" : "TrashDayRoutine";
            System.Collections.IEnumerator routine = (System.Collections.IEnumerator)AccessTools.Method(typeof(NPC_Prawnathan), routineName).Invoke(__instance, null);
            __instance.StartCoroutine(routine);

            return false;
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
