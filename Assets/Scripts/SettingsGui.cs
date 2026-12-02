using UnityEngine;
using System.Collections;
using System.IO;

using System.Runtime.InteropServices;

using System.Xml;
using System.Xml.Serialization;

public class Settings {

	public bool normalMapMaxStyle;
	public bool normalMapMayaStyle;

	public bool postProcessEnabled;

	public PropChannelMap propRed;
	public PropChannelMap propGreen;
	public PropChannelMap propBlue;

	public FileFormat fileFormat;

}


public class SettingsGui : MonoBehaviour {

	public MainGui mainGui;
	public PostProcessGui postProcessGui;

	Rect windowRect = new Rect ();
	bool windowOpen = false;
	public Settings settings = new Settings();

	public static SettingsGui instance;

	char pathChar;

	// Use this for initialization
	void Start () {

		instance = this;

		if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer) {
			pathChar = '\\';
		} else {
			pathChar = '/';
		}

		LoadSettings ();
	
	}

	string GetPathToFile(){
		return ImageConvert.AppDataFile ("settings.txt");
	}

	public void LoadSettings(){

		string pathToFile = GetPathToFile();

		Debug.Log (pathToFile);
		//if (File.Exists (pathToFile)) {
			//FileAttributes fileAttributes = File.GetAttributes(pathToFile);
			//if ((fileAttributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly) {
				//File.SetAttributes (pathToFile, FileAttributes.Normal);
			//}
		//}

		if (System.IO.File.Exists (pathToFile)) {
			var serializer = new XmlSerializer (typeof(Settings));
			var stream = new FileStream (pathToFile, FileMode.Open);
			settings = serializer.Deserialize (stream) as Settings;
			stream.Close ();
		} else {
			settings.normalMapMaxStyle = true;
			settings.normalMapMayaStyle = false;
			settings.postProcessEnabled = true;
			settings.propRed = PropChannelMap.None;
			settings.propGreen = PropChannelMap.None;
			settings.propBlue = PropChannelMap.None;
			settings.fileFormat = FileFormat.bmp;
			SaveSettings();
		}

		SetSettings ();

	}

	void SaveSettings(){

		string pathToFile = GetPathToFile();
		
		Debug.Log (pathToFile);

		if (File.Exists (pathToFile)) {
			//FileAttributes fileAttributes = File.GetAttributes(pathToFile);
			//if ((fileAttributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly) {
				File.SetAttributes (pathToFile, FileAttributes.Normal);
			//}
		}

		var serializer = new XmlSerializer (typeof(Settings));
		var stream = new FileStream (pathToFile, FileMode.Create);
		serializer.Serialize (stream, settings);
		stream.Close ();
	}

	void SetNormalMode(){
		int flipNormalY = 0;
		if (settings.normalMapMayaStyle) {
			flipNormalY = 1;
		}
		
		Shader.SetGlobalInt ("_FlipNormalY", flipNormalY);
	}

	public void SetSettings(){
		SetNormalMode ();

		if( settings.postProcessEnabled ){
			postProcessGui.PostProcessOn();
		}else{
			postProcessGui.PostProcessOff();
		}

		mainGui.propRed = settings.propRed;
		mainGui.propGreen = settings.propGreen;
		mainGui.propBlue = settings.propBlue;

		mainGui.SetFormat( settings.fileFormat );
	}
	
	// Update is called once per frame
	void Update () {

	}

	void DoMyWindow ( int windowID ) {

		int offsetX = 10;
		int offsetY = 30;

		GUI.Label (new Rect (offsetX, offsetY, 250, 30), "Normal Map Style" );

		offsetY += 30;

		settings.normalMapMaxStyle = GUI.Toggle (new Rect (offsetX, offsetY, 100, 30), settings.normalMapMaxStyle, " Max Style");
		if ( settings.normalMapMaxStyle ) {
			settings.normalMapMayaStyle = false;
		} else {
			settings.normalMapMayaStyle = true;
		}


		settings.normalMapMayaStyle = GUI.Toggle (new Rect (offsetX + 100, offsetY, 100, 30), settings.normalMapMayaStyle, " Maya Style");
		if (settings.normalMapMayaStyle) {
			settings.normalMapMaxStyle = false;
		} else {
			settings.normalMapMaxStyle = true;
		}

		offsetY += 30;

		settings.postProcessEnabled = GUI.Toggle (new Rect (offsetX, offsetY, 280, 30), settings.postProcessEnabled, " Enable Post Process By Default");

		offsetY += 30;

		if (GUI.Button (new Rect (offsetX, offsetY, 260, 25), "Set Default Property Map Channels")) {
			settings.propRed = mainGui.propRed;
			settings.propGreen = mainGui.propGreen;
			settings.propBlue = mainGui.propBlue;
		}

		offsetY += 30;
		
		if (GUI.Button (new Rect (offsetX, offsetY, 260, 25), "Set Default File Format")) {
			settings.fileFormat = mainGui.selectedFormat;
		}

		offsetY += 35;

		string scaleLabel = "UI Scale: " + Mathf.RoundToInt (UIScale.Scale * 100f) + "%" + (UIScale.IsAuto ? " (auto)" : "");
		GUI.Label (new Rect (offsetX, offsetY, 260, 25), scaleLabel);

		offsetY += 25;

		if (GUI.Button (new Rect (offsetX, offsetY, 40, 25), "-")) {
			UIScale.Scale = UIScale.Scale - UIScale.Step;
		}
		float newScale = GUI.HorizontalSlider (new Rect (offsetX + 50, offsetY + 7, 110, 20), UIScale.Scale, UIScale.Min, UIScale.Max);
		if (!Mathf.Approximately (newScale, UIScale.Scale) && Event.current.type != EventType.Layout) {
			UIScale.Scale = newScale;
		}
		if (GUI.Button (new Rect (offsetX + 170, offsetY, 40, 25), "+")) {
			UIScale.Scale = UIScale.Scale + UIScale.Step;
		}
		if (GUI.Button (new Rect (offsetX + 215, offsetY, 45, 25), "Auto")) {
			UIScale.ResetToAuto ();
		}

		offsetY += 40;

		if (GUI.Button (new Rect (offsetX + 140, offsetY, 120, 30), "Save and Close")) {
			SaveSettings();
			SetNormalMode();
			windowOpen = false;
		}

		GUI.DragWindow ();
	}

	void OnGUI () {
		UIScale.Apply ();


		windowRect = new Rect (UIScale.Width - 300, UIScale.Height - 380, 280, 290);

		if (windowOpen){
			windowRect = GUI.Window (20, windowRect, DoMyWindow, "Setting and Preferences");
		}

		if (GUI.Button (new Rect(UIScale.Width - 280, UIScale.Height - 40, 80, 30), "Settings")) {
			if( windowOpen == true){
				SaveSettings();
				windowOpen = false;
			}else{
				windowOpen = true;
			}
		}
		
	}
}
