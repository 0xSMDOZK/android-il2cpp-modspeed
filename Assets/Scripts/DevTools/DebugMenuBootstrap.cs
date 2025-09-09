using UnityEngine;
#if DEVELOPMENT_BUILD || UNITY_EDITOR

public static class DebugMenuBootstrap
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void CreateDebugMenuInstance()
	{
		if (Object.FindObjectOfType<DebugMenu>() != null) return;

		GameObject go = new GameObject("DebugMenu");
		Object.DontDestroyOnLoad(go);
		go.AddComponent<DebugMenu>();
	}
}
#endif
