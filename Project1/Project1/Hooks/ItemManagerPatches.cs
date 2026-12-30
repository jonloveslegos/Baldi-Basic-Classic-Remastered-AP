using System;
using BaldiAP.Enums;
using HarmonyLib;
using UnityEngine;

namespace BaldiAP.Hooks;


[HarmonyPatch(typeof(ItemManager))]
public class ItemManagerPatches
{
    [HarmonyPatch(nameof(ItemManager.AddItem))]
    [HarmonyPatch(new Type[] {typeof(ItemObject)})]
    [HarmonyPrefix]
    public static void AddItem(ItemObject item, ItemManager __instance)
    {
        if (item.name == ItemNames.AlarmClock)
        {
            __instance.AddItem(item);
        }
        else if (item.name != ItemNames.AlarmClock)
        {
            Debug.Log(item);
        }
    }
    
    [HarmonyPatch(typeof(ItemManager), "Awake")]
    [HarmonyPostfix]
    public static void Awake(ItemManager __instance)
    {
        var item_list = Resources.FindObjectsOfTypeAll<ItemObject>();
        foreach (var item in item_list)
        {
            Debug.Log(item);
            Debug.Log(item.name);
        }
    }
}