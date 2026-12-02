using UnityEngine;
using System.Collections;

public class ControlsGui : MonoBehaviour {

	Rect windowRect = new Rect ();
	bool windowOpen = false;
	public Settings settings = new Settings();

	public static SettingsGui instance;

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	void DoMyWindow ( int windowID ) {

		int offsetX = 10;
		int offsetY = 30;

		GUI.Label (new Rect (offsetX, offsetY, 250, 30), "Rotate Model" );
		offsetY += 20;
		GUI.Label (new Rect (offsetX, offsetY, 250, 30), "Right Mouse Button" );
		offsetY += 30;

		GUI.Label (new Rect (offsetX, offsetY, 250, 30), "Move Model" );
		offsetY += 20;
		GUI.Label (new Rect (offsetX, offsetY, 250, 30), "Middle Mouse Button" );
		offsetY += 30;

		GUI.Label (new Rect (offsetX, offsetY, 250, 30), "Zoom In/Out" );
		offsetY += 20;
		GUI.Label (new Rect (offsetX, offsetY, 250, 30), "Mouse Scroll Wheel" );
		offsetY += 30;

		GUI.Label (new Rect (offsetX, offsetY, 250, 30), "Rotate Light" );
		offsetY += 20;
		GUI.Label (new Rect (offsetX, offsetY, 250, 30), "Middle Mouse Button + L" );
		offsetY += 30;

		GUI.Label (new Rect (offsetX, offsetY, 250, 30), "Rotate Background" );
		offsetY += 20;
		GUI.Label (new Rect (offsetX, offsetY, 250, 30), "Middle Mouse Button + B" );
		offsetY += 30;

		if (GUI.Button (new Rect (offsetX + 160, offsetY, 120, 30), "Close")) {
			windowOpen = false;
		}

	}

	void OnGUI () {
		UIScale.Apply ();


		windowRect = new Rect (UIScale.Width - 480, UIScale.Height - 370, 170, 280);

		if (windowOpen){
			windowRect = GUI.Window (22, windowRect, DoMyWindow, "Controls");
		}

		if (GUI.Button (new Rect(UIScale.Width - 370, UIScale.Height - 40, 80, 30), "Controls")) {
			if( windowOpen == true){
				windowOpen = false;
			}else{
				windowOpen = true;
			}
		}

	}
}
