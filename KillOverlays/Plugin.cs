using BepInEx;
using BepInEx.Logging;
using ComputerysModdingUtilities;
using HarmonyLib;
using UnityEngine;

[assembly: StraftatMod(isVanillaCompatible: true)]

namespace KillOverlays;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
		internal static Plugin Instance;
    internal static new ManualLogSource Logger;
       
    private void Awake()
    {
				Instance = this;

        Logger = base.Logger;
        Logger.LogInfo($"hola");

				Configs.Bind(Config);
				Configs.singleKillFilename.SettingChanged += (_, _) => {
					Overlay.Reset(); 
				};

				Overlay.Reset();
				Harmony.CreateAndPatchAll(typeof(KillPatch));
    }
}
