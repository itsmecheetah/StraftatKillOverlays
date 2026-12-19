using BepInEx;
using HarmonyLib;

[HarmonyPatch(typeof(Settings), nameof(Settings.IncreaseKillsAmount))]
public class KillPatch
{
	static void Postfix()
	{
		KillOverlays.Plugin.Logger.LogInfo("RAHHHHH KILL!!!");
	}
}
