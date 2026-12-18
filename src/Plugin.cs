using System;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace SixteenTwentyEight;

[BepInPlugin("com.eouser.1628", "16 → 28", "1.0.0")]
public sealed class Plugin : BasePlugin
{
    public override void Load()
    {
        Log.LogInfo("16 → 28 carregado.");
        new Harmony("com.eouser.1628").PatchAll();
    }
}

[HarmonyPatch]
internal static class LocalChatPatch
{
    private static MethodBase TargetMethod()
    {
        var type = AccessTools.TypeByName("ChatController");
        return type == null ? null : AccessTools.Method(type, "SendChat");
    }

    // Read the input before the game's SendChat method clears the text field.
    private static void Prefix(object __instance, ref bool __state)
    {
        __state = false;
        try
        {
            var inputField = FindMemberValue(__instance, "chatTextField", "ChatTextField", "textField");
            var typed = inputField?.GetType().GetProperty("text")?.GetValue(inputField)?.ToString();
            __state = typed?.Trim() == "16";
        }
        catch { }
    }

    private static void Postfix(object __instance, bool __state)
    {
        if (!__state) return;
        try
        {
            var addChat = __instance.GetType()
                .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .FirstOrDefault(m => m.Name == "AddChat" && m.GetParameters().Length >= 2);
            var playerType = AccessTools.TypeByName("PlayerControl");
            var localPlayer = playerType?.GetProperty("LocalPlayer", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
            if (addChat == null || localPlayer == null) return;

            var parameters = addChat.GetParameters();
            var args = new object[parameters.Length];
            args[0] = localPlayer;
            args[1] = "<color=#FF0000>28</color>";
            for (var i = 2; i < args.Length; i++)
                args[i] = parameters[i].HasDefaultValue ? parameters[i].DefaultValue :
                    (parameters[i].ParameterType == typeof(bool) ? true : null);
            addChat.Invoke(__instance, args);
        }
        catch (Exception ex)
        {
            BepInEx.Logging.Logger.CreateLogSource("16 → 28").LogWarning(ex);
        }
    }

    private static object FindMemberValue(object instance, params string[] names)
    {
        if (instance == null) return null;
        var type = instance.GetType();
        foreach (var name in names)
        {
            var field = AccessTools.Field(type, name);
            if (field != null) return field.GetValue(instance);
            var property = AccessTools.Property(type, name);
            if (property != null) return property.GetValue(instance);
        }
        return null;
    }
}