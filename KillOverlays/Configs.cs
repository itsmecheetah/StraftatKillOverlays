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
					"defaultSingleKill.mp4",
					"Filename of the single kill overlay (make sure your file is in BepInEx/config/itsmecheetah.straftat.killoverlays!!)");
			doubleKillFilename = configFile.Bind("General",
					"doubleKillFilename",
					"defaultDoubleKill.mp4",
					"Filename of the double kill overlay (make sure your file is in BepInEx/config/itsmecheetah.straftat.killoverlays!!)");
			tripleKillFilename = configFile.Bind("General",
					"tripleKillFilename",
					"defaultTripleKill.mp4",
					"Filename of the triple kill overlay (make sure your file is in BepInEx/config/itsmecheetah.straftat.killoverlays!!)");
		}
}
