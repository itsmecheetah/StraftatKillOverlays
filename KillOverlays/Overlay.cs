using UnityEngine;
using UnityEngine.Video;
using System.IO;
using System.Linq;
using BepInEx;

public static class Overlay
{
		internal static GameObject host;
		internal static VideoPlayer player;
		internal static string url;

		public static void Reset()
		{	
			if (!ResolveUrl())
			{
				KillOverlays.Plugin.Logger.LogWarning($"{url} does not exist");
				return;
			} 

			if (player != null)
			{
				player.Stop();
				Object.Destroy(player);
				Object.Destroy(host);
			}

			host = new GameObject("KillOverlayPlayer");
			Object.DontDestroyOnLoad(host);

			player = host.AddComponent<VideoPlayer>();
			player.errorReceived += (_, msg) => KillOverlays.Plugin.Logger.LogError($"Video player: {msg}");
			player.prepareCompleted += vp => KillOverlays.Plugin.Logger.LogInfo($"prepared {url} ({vp.width}x{vp.height})");	

			player.playOnAwake = false;
			player.renderMode = VideoRenderMode.APIOnly;
			player.url = url;
			player.Prepare();
		}

		public static void Play()
		{
			if (player != null)
			{
				KillOverlays.Plugin.Logger.LogInfo($"playing {url}");
				player.Play();
			}
			else 
			{
				KillOverlays.Plugin.Logger.LogInfo($"player is null. resetting.");
				Reset();

				if (player != null)
				{
					KillOverlays.Plugin.Logger.LogInfo($"ok, now we're playing again");
					player.Play();
				}
			}
		}

		public static bool ResolveUrl()
		{
			url = Path.Combine(Paths.ConfigPath, "itsmecheetah.straftat.killoverlays", KillOverlays.Configs.singleKillFilename.Value);
			if (File.Exists(url))
				return true;
			else
				return false;
		}
}
