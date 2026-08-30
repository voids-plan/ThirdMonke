using System;
using HarmonyLib;
using UnityEngine;

namespace ThirdMonke
{
    [HarmonyPatch(typeof(VRRig), "PostTick")]
    public static class VRRigPostTickPatch
    {
        [HarmonyPostfix]
        public static void Postfix(VRRig __instance)
        {
            try
            {
                bool flag = Plugin.ThirdPersonActive && (__instance.isOfflineVRRig || __instance.isMyPlayer);
                if (flag)
                {
                    AccessTools.Field(typeof(VRRig), "IsInvisibleToLocalPlayer").SetValue(__instance, false);
                    bool flag2 = __instance.headMesh != null;
                    if (flag2)
                    {
                        __instance.headMesh.SetActive(true);
                        Renderer[] componentsInChildren = __instance.headMesh.GetComponentsInChildren<Renderer>(true);
                        foreach (Renderer renderer in componentsInChildren)
                        {
                            renderer.enabled = true;
                        }
                    }
                    Renderer[] componentsInChildren2 = __instance.GetComponentsInChildren<Renderer>(true);
                    foreach (Renderer renderer2 in componentsInChildren2)
                    {
                        bool flag3 = Plugin.ShouldShowRenderer(renderer2, __instance);
                        if (flag3)
                        {
                            renderer2.enabled = true;
                        }
                    }
                }
            }
            catch (Exception arg)
            {
                Debug.LogError(string.Format("", arg));
            }
        }
    }
}
