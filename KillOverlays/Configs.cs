using BepInEx.Configuration;

namespace KillOverlays;

public static class Configs
{
    public static ConfigEntry<string> singleKillFilename;
		public static ConfigEntry<string> doubleKillFilename;
		public static ConfigEntry<string> tripleKillFilename;

		public static void Bind(ConfigFile configFile)
		{
			singleKillFilename = configFile.Bind("General",
					"singleKillFilename",
					"",
					"Filename of the single kill overlay (make sure your file is in BepInEx/config/itsmecheetah.straftat.killoverlays!!) If no file is provided, the built-in overlay will be used");
			doubleKillFilename = configFile.Bind("General",
					"doubleKillFilename",
					"",
					"Filename of the double kill overlay (make sure your file is in BepInEx/config/itsmecheetah.straftat.killoverlays!!) If no file is provided, the built-in overlay will be used");
			tripleKillFilename = configFile.Bind("General",
					"tripleKillFilename",
					"",
					"Filename of the triple kill overlay (make sure your file is in BepInEx/config/itsmecheetah.straftat.killoverlays!!) If no file is provided, the built-in overlay will be used");
		}
}
