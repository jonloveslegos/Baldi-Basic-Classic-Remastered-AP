using System;
using HarmonyLib;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BaldiAP.Hooks;

[HarmonyPatch(typeof(MainMenu))]
public class MainMenuPatches
{
    [HarmonyPatch(typeof(MainMenu), "Start")]
    [HarmonyPostfix]
    public static void Start(MainMenu __instance)
    {
        Object.FindObjectOfType<MainMenu>().transform.Find("Copyright").GetComponent<TextMeshProUGUI>().text = "Made by Grenhunterr, Mewlif and CallmeZero";
        Object.FindObjectOfType<MainMenu>().transform.Find("Copyright").GetComponent<TextMeshProUGUI>().fontSize = 19;
        Object.FindObjectOfType<MainMenu>().transform.Find("Version").GetComponent<TextMeshProUGUI>().text = "APv0.0.1";
    }
    
    [HarmonyPatch(nameof(MainMenu.Quit))]
    [HarmonyPrefix]
    public static bool Quit(MainMenu __instance)
    {
        Application.Quit();
        return false;
    }
}
