using System;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace SixteenTwentyEight;

[BepInPlugin("com.eouser.1628", "16 → 28", "1.0.1")]
public sealed class Plugin : BasePlugin
{
    public override void Load()
    {
        new Harmony("com.eouser.1628").PatchAll();
        Log.LogInfo("16 → 28 carregado: resposta local em vermelho.");
    }
}

[HarmonyPatch(typeof(ChatController), nameof(ChatController.RpcSendChat))]
internal static class LocalChatPatch
{
    // RpcSendChat is the network-sending method. Returning false prevents
    // the message "16" from being sent to other players.
    private static bool Prefix(ChatController __instance, object[] __args)
    {
        var message = __args != null && __args.Length > 0 ? __args[0] as string : null;
        if (message != "16")
            return true;

        var localPlayer = PlayerControl.LocalPlayer;
        if (localPlayer != null)
            __instance.AddChat(localPlayer, "<color=#FF0000>28</color>", false);

        return false;
    }
}
