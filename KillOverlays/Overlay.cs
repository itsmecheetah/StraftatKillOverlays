using UnityEngine;
using UnityEngine.Video;

public static class Overlay
{
		public static void Play(string url)
		{
			VideoPlayer player = Camera.main.gameObject.AddComponent<VideoPlayer>();
			player.renderMode = VideoRenderMode.CameraNearPlane;
			player.url = url;

			player.Play();
		}
}
