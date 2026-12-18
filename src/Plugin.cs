using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace SixteenTwentyEight;

[BepInPlugin("com.eouser.1628", "16 → 28", "1.0.4")]
public sealed class Plugin : BasePlugin
{
    public override void Load()
    {
        new Harmony("com.eouser.1628").PatchAll();
        Log.LogInfo("16 → 28 carregado: resposta local após enviar 16.");
    }
}

// Deixa o "16" ser enviado normalmente e acrescenta "28" depois,
// somente no chat local deste jogador.
[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.RpcSendChat))]
internal static class LocalChatPatch
{
    private static void Postfix(PlayerControl __instance, string message)
    {
        if (message != "16" || __instance != PlayerControl.LocalPlayer)
            return;

        var chat = HudManager.Instance != null ? HudManager.Instance.Chat : null;
        if (chat == null)
            return;

        chat.AddChat(
            PlayerControl.LocalPlayer,
            "<color=#FF0000>28</color>");
    }
}
