using UnityEngine;
using UnityEngine.Video;
using System.IO;
using BepInEx;

public static class Overlay
{
		internal static FirstPersonController controller;
		internal static Camera camera;
		internal static VideoPlayer player;
		internal static string url;

		public static void Reset()
		{
			controller = FirstPersonController.instance;
			
			if (!ResolveUrl())
			{
				KillOverlays.Plugin.Logger.LogWarning($"{url} does not exist");
				return;
			} 
			else if (controller == null)
			{
				KillOverlays.Plugin.Logger.LogError("fpcontroller is null");
				return;
			} 
			else if (controller.playerCamera == null)
			{
				KillOverlays.Plugin.Logger.LogError("playerCamera is null");
				return;
			}	

			if (player is not null)
			{
				player.Stop();
				Object.Destroy(player);
			}

			camera = controller.playerCamera;
			player = camera.gameObject.AddComponent<VideoPlayer>();
			player.errorReceived += (_, msg) => KillOverlays.Plugin.Logger.LogError($"Video player: {msg}");
			player.prepareCompleted += vp => KillOverlays.Plugin.Logger.LogInfo($"prepared {url} ({vp.width}x{vp.height})");	
			
			player.url = url;
			player.Prepare();
		}

		public static void Play()
		{
			KillOverlays.Plugin.Logger.LogInfo($"playing {url}");
			if (player is not null)
				player.Play();
			else 
			{
				KillOverlays.Plugin.Logger.LogInfo($"player is null. resetting.");
				Reset();

				KillOverlays.Plugin.Logger.LogInfo($"ok, now we're playing again");
				player.Play();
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
