using BepInEx;
using BepInEx.Logging;
using ComputerysModdingUtilities;

[assembly: StraftatMod(isVanillaCompatible: true)]

namespace KillOverlays;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;
        
    private void Awake()
    {
        // Plugin startup logic
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");

				Configs.Bind(Config);
    }
}
