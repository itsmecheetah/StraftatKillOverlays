using System;
using System.IO;
using System.Reflection;
using HarmonyLib;
using KillOverlays;

[HarmonyPatch(typeof(Settings), nameof(Settings.IncreaseKillsAmount))]
public class KillPatch
{
	private static string PluginPath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location));
	static void Postfix()
	{
		try
		{
			Overlay.Play();
		}
		catch (Exception e)
		{
			Plugin.Logger.LogError($"overlay fail: {e}");
		}
	}
}
