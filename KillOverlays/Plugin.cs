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

        Logger = base.Logger;
        Logger.LogInfo($"hola");

				Configs.Bind(Config);
				Configs.singleKillFilename.SettingChanged += (_, _) => {
					if (TryPatchKills())
						Overlay.Reset(); 
				};

				TryPatchKills();
    }

		private bool TryPatchKills()
		{
			if (Overlay.ResolveUrl())
			{
				Harmony.CreateAndPatchAll(typeof(KillPatch));
				Logger.LogInfo($"{Overlay.url} exists, patching");
				return true;
			}
			else
			{
				Logger.LogWarning($"{Overlay.url} does not exist. KillOverlays is disabled until the file path is corrected");
				return false;
			}
		}
}
