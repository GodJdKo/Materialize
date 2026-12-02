using UnityEngine;

// Global scale factor for the immediate-mode (OnGUI) interface.
// Every OnGUI calls UIScale.Apply() first and lays itself out with
// UIScale.Width / UIScale.Height instead of Screen.width / Screen.height.
// Shortcuts: Cmd/Ctrl + '=' (bigger), Cmd/Ctrl + '-' (smaller), Cmd/Ctrl + '0' (automatic).
public static class UIScale
{
	const string PrefKey = "UIScale";
	public const float Min = 0.5f;
	public const float Max = 4f;
	public const float Step = 0.25f;

	static float scale = -1f;

	// Automatic value from the display's pixel density: ~110 dpi (a regular
	// monitor, what the layout was designed for) gives 100%, a Retina screen ~200%.
	public static float Auto {
		get {
			float dpi = Screen.dpi;
			if (dpi <= 0f) return 1f;
			float s = Mathf.Round ((dpi / 110f) / Step) * Step;
			return Mathf.Clamp (s, 1f, Max);
		}
	}

	public static bool IsAuto {
		get { return PlayerPrefs.GetFloat (PrefKey, 0f) <= 0f; }
	}

	public static float Scale {
		get {
			if (scale <= 0f) {
				float saved = PlayerPrefs.GetFloat (PrefKey, 0f);
				scale = saved > 0f ? saved : Auto;
			}
			return scale;
		}
		set {
			scale = Mathf.Clamp (Mathf.Round (value / Step) * Step, Min, Max);
			PlayerPrefs.SetFloat (PrefKey, scale);
			PlayerPrefs.Save ();
		}
	}

	public static void ResetToAuto ()
	{
		PlayerPrefs.DeleteKey (PrefKey);
		PlayerPrefs.Save ();
		scale = -1f;
	}

	// Screen size in GUI units (after scaling).
	public static float Width { get { return Screen.width / Scale; } }
	public static float Height { get { return Screen.height / Scale; } }

	public static void Apply ()
	{
		HandleShortcuts ();

		float k = Scale;
		GUI.matrix = Matrix4x4.Scale (new Vector3 (k, k, 1f));

		// Unity resets GUI.matrix for every OnGUI, but Event.current.mousePosition
		// can keep the transform applied by a previous script (especially while a
		// GUI.Window is open), so the scale ends up applied twice. Set it explicitly
		// from the real cursor position, in scaled GUI units.
		Event ev = Event.current;
		if (ev != null && ev.type != EventType.Used) {
			try {
				Vector3 m = Input.mousePosition;
				ev.mousePosition = new Vector2 (m.x, Screen.height - m.y) / k;
			} catch (System.Exception) {
			}
		}
	}

	static void HandleShortcuts ()
	{
		Event e = Event.current;
		if (e == null || e.type != EventType.KeyDown || !(e.command || e.control)) {
			return;
		}
		switch (e.keyCode) {
		case KeyCode.Equals:
		case KeyCode.Plus:
		case KeyCode.KeypadPlus:
			Scale = Scale + Step;
			e.Use ();
			break;
		case KeyCode.Minus:
		case KeyCode.KeypadMinus:
			Scale = Scale - Step;
			e.Use ();
			break;
		case KeyCode.Alpha0:
		case KeyCode.Keypad0:
			ResetToAuto ();
			e.Use ();
			break;
		}
	}
}
