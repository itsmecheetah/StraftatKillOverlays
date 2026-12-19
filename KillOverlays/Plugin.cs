using BepInEx;
using BepInEx.Logging;
using ComputerysModdingUtilities;
using HarmonyLib;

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
        // Plugin startup logic
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");

				Configs.Bind(Config);

				Harmony.CreateAndPatchAll(typeof(KillPatch));
    }
}
