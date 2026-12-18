using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace SixteenTwentyEight;

[BepInPlugin("com.eouser.1628", "16 → 28", "1.0.2")]
public sealed class Plugin : BasePlugin
{
    public override void Load()
    {
        new Harmony("com.eouser.1628").PatchAll();
        Log.LogInfo("16 → 28 carregado: resposta local em vermelho.");
    }
}

// ChatController.SendChat() calls PlayerControl.RpcSendChat(string).
// Intercept that method so the trigger is never sent over the network.
[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.RpcSendChat))]
internal static class LocalChatPatch
{
    private static bool Prefix(PlayerControl __instance, string message)
    {
        if (message != "16")
            return true;

        if (PlayerControl.LocalPlayer != null && HudManager.Instance != null &&
            HudManager.Instance.Chat != null)
        {
            HudManager.Instance.Chat.AddChat(
                PlayerControl.LocalPlayer,
                "<color=#FF0000>28</color>");
        }

        return false;
    }
}
