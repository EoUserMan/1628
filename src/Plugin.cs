using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace SixteenTwentyEight;

[BepInPlugin("com.eouser.1628", "16 → 28", "1.0.3")]
public sealed class Plugin : BasePlugin
{
    public override void Load()
    {
        var harmony = new Harmony("com.eouser.1628");
        harmony.PatchAll();
        Log.LogInfo("16 → 28 carregado. Patch de ChatController.SendChat aplicado.");
    }
}

// Intercepta o envio antes de RpcSendChat, para que "16" nunca seja enviado.
[HarmonyPatch(typeof(ChatController), nameof(ChatController.SendChat))]
internal static class LocalChatPatch
{
    private static bool Prefix(ChatController __instance)
    {
        if (__instance == null || __instance.TextArea == null)
            return true;

        var message = __instance.TextArea.text;
        if (message != "16")
            return true;

        __instance.TextArea.text = string.Empty;

        if (PlayerControl.LocalPlayer != null)
        {
            __instance.AddChat(
                PlayerControl.LocalPlayer,
                "<color=#FF0000>28</color>");
        }

        return false;
    }
}
