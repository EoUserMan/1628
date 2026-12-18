using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using UnityEngine;

namespace EoUser1628;

[BepInPlugin("com.eouser.1628", "1628", "1.0.0")]
public sealed class Plugin : BasePlugin
{
    public override void Load()
    {
        var harmony = new Harmony("com.eouser.1628");
        harmony.PatchAll();
        Log.LogInfo("1628 loaded: local-only 16 -> red 28.");
    }
}

[HarmonyPatch(typeof(ChatController), nameof(ChatController.RpcSendChat))]
internal static class LocalChatPatch
{
    private static bool Prefix(ChatController __instance, string chatText)
    {
        if (chatText != "16")
            return true;

        // Add the response only to this client's chat UI, and block the network RPC.
        var localPlayer = PlayerControl.LocalPlayer;
        if (localPlayer != null)
            __instance.AddChat(localPlayer, "<color=#FF0000>28</color>", false);

        return false;
    }
}
