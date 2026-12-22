using UnityEngine;
using UnityEngine.Video;
using System.IO;
using BepInEx;

public static class Overlay
{
		internal static GameObject host;
		internal static FirstPersonController controller;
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

			if (player != null)
			{
				player.Stop();
				Object.Destroy(player);
			}

			host = new GameObject("KillOverlayPlayer");
			Object.DontDestroyOnLoad(host);

			player = host.AddComponent<VideoPlayer>();
			player.errorReceived += (_, msg) => KillOverlays.Plugin.Logger.LogError($"Video player: {msg}");
			player.prepareCompleted += vp => KillOverlays.Plugin.Logger.LogInfo($"prepared {url} ({vp.width}x{vp.height})");	
			
			player.playOnAwake = false;
			player.renderMode = VideoRenderMode.CameraNearPlane;
			player.url = url;
			player.Prepare();
		}

		public static void Play()
		{
			if (player != null)
			{
				KillOverlays.Plugin.Logger.LogInfo($"playing {url}");
				player.targetCamera = controller.playerCamera;
				player.Play();
			}
			else 
			{
				KillOverlays.Plugin.Logger.LogInfo($"player is null. resetting.");
				Reset();

				if (player != null)
				{
					KillOverlays.Plugin.Logger.LogInfo($"ok, now we're playing again");
					player.targetCamera = controller.playerCamera;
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
