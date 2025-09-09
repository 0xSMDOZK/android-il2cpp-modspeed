using UnityEngine;
#if DEVELOPMENT_BUILD || UNITY_EDITOR

public class DebugMenu : MonoBehaviour
{
	private bool _show;
	private Rect _windowRect = new Rect(20, 20, 260, 140);

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.F1))
		{
			_show = !_show;
		}
	}

	private void OnGUI()
	{
		if (!_show) return;
		_windowRect = GUI.Window(98901, _windowRect, DrawWindow, "Debug Menu");
	}

	private void DrawWindow(int id)
	{
		GUILayout.BeginVertical();
		GUILayout.Label("Development Tools");

		bool inv = GUILayout.Toggle(DebugSettings.IsInvincible, "Invincibility (God Mode)");
		if (inv != DebugSettings.IsInvincible)
		{
			DebugSettings.SetInvincible(inv);
		}

		GUILayout.Space(8);
		GUILayout.Label("F1: Toggle Menu");
		GUILayout.EndVertical();
		GUI.DragWindow();
	}
}
#endif
