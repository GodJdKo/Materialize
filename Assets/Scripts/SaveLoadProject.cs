using UnityEngine;
using System.Collections;
using System.IO;

using System.Runtime.InteropServices;

using System.Xml;
using System.Xml.Serialization;

using System;
using System.Diagnostics;

public enum MapType {
	height,
	diffuse,
	diffuseOriginal,
	metallic,
	smoothness,
	normal,
	edge,
	ao,
	property,
	blank
}

public enum FileFormat {
	bmp,
	jpg,
	png,
	tga,
	tiff
}

public class ProjectObject {
	
	public HeightFromDiffuseSettings HFDS;
	public string heightMapPath;

	public EditDiffuseSettings EDS;
	public string diffuseMapPath;
	public string diffuseMapOriginalPath;

	public NormalFromHeightSettings NFHS;
	public string normalMapPath;

	public MetallicSettings MS;
	public string metallicMapPath;

	public SmoothnessSettings SS;
	public string smoothnessMapPath;

	public EdgeSettings ES;
	public string edgeMapPath;

	public AOSettings AOS;
	public string aoMapPath;

	public MaterialSettings MatS;
	
}

public class SaveLoadProject : MonoBehaviour {

	public MainGui mainGui;
	public HeightFromDiffuseGui heightFromDiffuseGui;
	public EditDiffuseGui editDiffuseGui;
	public NormalFromHeightGui normalFromHeightGui;
	public MetallicGui metallicGui;
	public SmoothnessGui SmoothnessGui;
	public EdgeFromNormalGui edgeFromNormalGui;
	public AOFromNormalGui aoFromNormalGui;
	public MaterialGui materailGui;

	ProjectObject thisProject;

	char pathChar;

	public bool busy = false;

	
	
	
	// Use this for initialization
	void Start () {

		if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer) {
			pathChar = '\\';
		} else {
			pathChar = '/';
		}

		thisProject = new ProjectObject ();
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	string SwitchFormats(  FileFormat selectedFormat ) {
		
		string extension = "bmp";
		switch (selectedFormat) {
		case FileFormat.bmp:
			extension = "bmp";
			break;
		case FileFormat.jpg:
			extension = "jpg";
			break;
		case FileFormat.png:
			extension = "png";
			break;
		case FileFormat.tga:
			extension = "tga";
			break;
		case FileFormat.tiff:
			extension = "tiff";
			break;
		}
		
		return extension;
	}

	public void LoadProject ( string pathToFile ) {
		UnityEngine.Debug.Log ("Loading Project: " + pathToFile);

		var serializer = new XmlSerializer(typeof(ProjectObject));
		var stream = new FileStream(pathToFile, FileMode.Open);
		thisProject = serializer.Deserialize(stream) as ProjectObject;
		stream.Close();

		heightFromDiffuseGui.SetValues(thisProject);
		editDiffuseGui.SetValues(thisProject);
		normalFromHeightGui.SetValues (thisProject);
		metallicGui.SetValues (thisProject);
		SmoothnessGui.SetValues (thisProject);
		edgeFromNormalGui.SetValues (thisProject);
		aoFromNormalGui.SetValues (thisProject);
		materailGui.SetValues (thisProject);

		mainGui.ClearAllTextures ();

		StartCoroutine ( LoadAllTextures( pathToFile ) );
	}

	public void SaveProject ( string pathToFile,  FileFormat selectedFormat ) {
		UnityEngine.Debug.Log ("Saving Project: " + pathToFile);

		string extension = SwitchFormats(selectedFormat);

		if ( pathToFile.Contains (".") ) {
			pathToFile = pathToFile.Substring (0, pathToFile.LastIndexOf ("."));
		}

		int fileIndex = pathToFile.LastIndexOf (pathChar);
		string projectName = pathToFile.Substring (fileIndex+1, pathToFile.Length-fileIndex-1);

		heightFromDiffuseGui.GetValues(thisProject);
		if (mainGui._HeightMap != null) {
			thisProject.heightMapPath = projectName + "_height." + extension;
		} else {
			thisProject.heightMapPath = "null";
		}

		editDiffuseGui.GetValues(thisProject);
		if (mainGui._DiffuseMap != null) {
			thisProject.diffuseMapPath = projectName + "_diffuse." + extension;
		} else {
			thisProject.diffuseMapPath = "null";
		}

		if (mainGui._DiffuseMapOriginal != null) {
			thisProject.diffuseMapOriginalPath = projectName + "_diffuseOriginal." + extension;
		} else {
			thisProject.diffuseMapOriginalPath = "null";
		}

		normalFromHeightGui.GetValues(thisProject);
		if (mainGui._NormalMap != null) {
			thisProject.normalMapPath = projectName + "_normal." + extension;
		} else {
			thisProject.normalMapPath = "null";
		}

		metallicGui.GetValues(thisProject);
		if (mainGui._MetallicMap != null) {
			thisProject.metallicMapPath = projectName + "_metallic." + extension;
		} else {
			thisProject.metallicMapPath = "null";
		}

		SmoothnessGui.GetValues(thisProject);
		if (mainGui._SmoothnessMap != null) {
			thisProject.smoothnessMapPath = projectName + "_smoothness." + extension;
		} else {
			thisProject.smoothnessMapPath = "null";
		}

		edgeFromNormalGui.GetValues(thisProject);
		if (mainGui._EdgeMap != null) {
			thisProject.edgeMapPath = projectName + "_edge." + extension;
		} else {
			thisProject.edgeMapPath = "null";
		}

		aoFromNormalGui.GetValues(thisProject);
		if (mainGui._AOMap != null) {
			thisProject.aoMapPath = projectName + "_ao." + extension;
		} else {
			thisProject.aoMapPath = "null";
		}

		materailGui.GetValues (thisProject);

		var serializer = new XmlSerializer(typeof(ProjectObject));
		var stream = new FileStream(pathToFile + ".mtz", FileMode.Create);
		serializer.Serialize(stream, thisProject);
		stream.Close();

		SaveAllFiles (pathToFile, selectedFormat);
	}

	public void SaveAllFiles (string pathToFile, FileFormat selectedFormat) {
		//int fileIndex = pathToFile.LastIndexOf (pathChar);
		//UnityEngine.Debug.Log = "You're saving all files: " + pathToFile.Substring (fileIndex+1, pathToFile.Length-fileIndex-1);
		string extension = SwitchFormats(selectedFormat);
		if (pathToFile.Contains (".")) {
			pathToFile = pathToFile.Substring (0, pathToFile.LastIndexOf ("."));
		}
		StartCoroutine ( SaveAllTextures( extension, pathToFile ) );
	}

	public void SaveFile ( string pathToFile, FileFormat selectedFormat, Texture2D textureToSave, string mapType ) {
		//int fileIndex = pathToFile.LastIndexOf (pathChar);
		//UnityEngine.Debug.Log = "You're saving file: " + pathToFile.Substring (fileIndex+1, pathToFile.Length-fileIndex-1);
		if (pathToFile.Contains (".")) {
			pathToFile = pathToFile.Substring (0, pathToFile.LastIndexOf ("."));
		}
		string extension = SwitchFormats(selectedFormat);
		StartCoroutine ( SaveTexture( extension, textureToSave, pathToFile + mapType ) );
	}

	public void PasteFile( MapType mapTypeToLoad ){

		string tempImagePath = ImageConvert.TempPath ("paste.png");
		UnityEngine.Debug.Log (tempImagePath);

		if (ImageConvert.ClipboardToPng (tempImagePath)) {
			StartCoroutine ( LoadTexture (mapTypeToLoad, tempImagePath) );
		} else {
			UnityEngine.Debug.Log ("No image on the clipboard");
		}

	}

	public void CopyFile( Texture2D textureToSave ){

		if (textureToSave == null) {
			return;
		}
		string tempImagePath = ImageConvert.TempPath ("copy.png");
		File.WriteAllBytes (tempImagePath, textureToSave.EncodeToPNG ());
		ImageConvert.PngToClipboard (tempImagePath);
	}

	//==============================================//
	//			Texture Saving Coroutines			//
	//==============================================//


	public IEnumerator SaveAllTextures( string extension, string pathToFile ) {

		StartCoroutine( SaveTexture ( extension, mainGui._HeightMap, pathToFile + "_height" ) );
		while( busy ){ yield return new WaitForSeconds( 0.01f ); }

		StartCoroutine( SaveTexture ( extension, mainGui._DiffuseMap, pathToFile + "_diffuse" ) );
		while( busy ){ yield return new WaitForSeconds( 0.01f ); }

		StartCoroutine( SaveTexture ( extension, mainGui._DiffuseMapOriginal, pathToFile + "_diffuseOriginal" ) );
		while( busy ){ yield return new WaitForSeconds( 0.01f ); }

		StartCoroutine( SaveTexture ( extension, mainGui._NormalMap, pathToFile + "_normal" ) );
		while( busy ){ yield return new WaitForSeconds( 0.01f ); }

		StartCoroutine( SaveTexture ( extension, mainGui._MetallicMap, pathToFile + "_metallic" ) );
		while( busy ){ yield return new WaitForSeconds( 0.01f ); }

		StartCoroutine( SaveTexture ( extension, mainGui._SmoothnessMap, pathToFile + "_smoothness" ) );
		while( busy ){ yield return new WaitForSeconds( 0.01f ); }

		StartCoroutine( SaveTexture ( extension, mainGui._EdgeMap, pathToFile + "_edge" ) );
		while( busy ){ yield return new WaitForSeconds( 0.01f ); }

		StartCoroutine( SaveTexture ( extension, mainGui._AOMap, pathToFile + "_ao" ) );
		while( busy ){ yield return new WaitForSeconds( 0.01f ); }
		
		yield return new WaitForSeconds( 0.01f );
	}

	
	public IEnumerator SaveTexture( string extension, Texture2D textureToSave, string pathToFile ) {
		busy = true;

		if (textureToSave != null) {

			
			bool useFIF = true;

			switch ( extension.ToLower() ) {
			case "tga":
				File.WriteAllBytes (pathToFile + ".tga", textureToSave.EncodeToTGA ());
				useFIF = false;
				break;
			case "png":
				byte[] pngBytes = textureToSave.EncodeToPNG ();
				File.WriteAllBytes (pathToFile + ".png", pngBytes);
				useFIF = false;
				//imageFormat = FREE_IMAGE_FORMAT.FIF_PNG;
				break;
			case "jpg":
				byte[] jpgBytes = textureToSave.EncodeToJPG ();
				File.WriteAllBytes (pathToFile + ".jpg", jpgBytes);
				useFIF = false;
				//imageFormat = FREE_IMAGE_FORMAT.FIF_JPEG;
				//flags = FREE_IMAGE_SAVE_FLAGS.JPEG_QUALITYSUPERB;
				break;
			default:
				break;
			}

			if( useFIF ){
				byte[] bytes = textureToSave.EncodeToPNG ();

				string tempFilePath = ImageConvert.TempPath ("save.png");
				File.WriteAllBytes (tempFilePath, bytes);

				bool saveSuccess = ImageConvert.ConvertFromPng (tempFilePath, pathToFile + "." + extension, extension);
				if (!saveSuccess) {
					UnityEngine.Debug.Log ("Could not save " + pathToFile + "." + extension);
				}
			}

			Resources.UnloadUnusedAssets();
		
		}
		yield return new WaitForSeconds (0.01f);
		busy = false;

	}

	//==============================================//
	//			Texture Loading Coroutines			//
	//==============================================//

	public IEnumerator LoadAllTextures( string pathToFile ) {
		pathToFile = pathToFile.Substring (0, pathToFile.LastIndexOf (pathChar));
		pathToFile += pathChar;

		if (thisProject.heightMapPath != "null") {
			StartCoroutine (LoadTexture (MapType.height, pathToFile + thisProject.heightMapPath));
		}
		while( busy ){ yield return new WaitForSeconds( 0.01f ); }

		if (thisProject.diffuseMapOriginalPath != "null") {
			StartCoroutine (LoadTexture (MapType.diffuseOriginal, pathToFile + thisProject.diffuseMapOriginalPath));
		}
		while( busy ){ yield return new WaitForSeconds( 0.01f ); }

		if (thisProject.diffuseMapPath != "null") {
			StartCoroutine (LoadTexture (MapType.diffuse, pathToFile + thisProject.diffuseMapPath));
		}
		while( busy ){ yield return new WaitForSeconds( 0.01f ); }

		if (thisProject.normalMapPath != "null") {
			StartCoroutine (LoadTexture (MapType.normal, pathToFile + thisProject.normalMapPath));
		}
		while( busy ){ yield return new WaitForSeconds( 0.01f ); }

		if (thisProject.metallicMapPath != "null") {
			StartCoroutine (LoadTexture (MapType.metallic, pathToFile + thisProject.metallicMapPath));
		}
		while( busy ){ yield return new WaitForSeconds( 0.01f ); }

		if (thisProject.smoothnessMapPath != "null") {
			StartCoroutine (LoadTexture (MapType.smoothness, pathToFile + thisProject.smoothnessMapPath));
		}
		while( busy ){ yield return new WaitForSeconds( 0.01f ); }

		if (thisProject.edgeMapPath != "null") {
			StartCoroutine (LoadTexture (MapType.edge, pathToFile + thisProject.edgeMapPath));
		}
		while( busy ){ yield return new WaitForSeconds( 0.01f ); }

		if (thisProject.aoMapPath != "null") {
			StartCoroutine (LoadTexture (MapType.ao, pathToFile + thisProject.aoMapPath));
		}
		while( busy ){ yield return new WaitForSeconds( 0.01f ); }

		yield return new WaitForSeconds( 0.01f );
	}

	public IEnumerator LoadTexture( MapType textureToLoad, string pathToFile ) {
		busy = true;

		int fileIndex = pathToFile.LastIndexOf ('.');
		string extension = pathToFile.Substring (fileIndex+1, pathToFile.Length-fileIndex-1);

		bool loadSuccess = false;
		string newPathToFile = ImageConvert.TempPath ("load.png");
		try {
			UnityEngine.Debug.Log ("Loading Image: " + pathToFile );
			loadSuccess = ImageConvert.ConvertToPng (pathToFile, newPathToFile);
		}
		catch (System.Exception e) {
			UnityEngine.Debug.Log( e );
			UnityEngine.Debug.Log( "Could not import image" );
		}

		if (loadSuccess) {
			Texture2D newTexture;

			//var path = System.IO.Path.Combine("file:///"+Application.streamingAssetsPath,"image.png");
			WWW www = new WWW ("file://" + newPathToFile);
			yield return www;
			newTexture = www.texture;
			newTexture.anisoLevel = 9;


			switch( textureToLoad ){
			case MapType.height:
				mainGui._HeightMap = newTexture;
				break;
			case MapType.diffuse:
				mainGui._DiffuseMap = newTexture;
				break;
			case MapType.diffuseOriginal:
				mainGui._DiffuseMapOriginal = newTexture;
				break;
			case MapType.normal:
				mainGui._NormalMap = newTexture;
				break;
			case MapType.metallic:
				mainGui._MetallicMap = newTexture;
				break;
			case MapType.smoothness:
				mainGui._SmoothnessMap = newTexture;
				break;
			case MapType.edge:
				mainGui._EdgeMap = newTexture;
				break;
			case MapType.ao:
				mainGui._AOMap = newTexture;
				break;
			default:
				break;
			}

			//File.Delete(newPathToFile);

			mainGui.SetLoadedTexture (textureToLoad);

			www.Dispose();

			Resources.UnloadUnusedAssets();

		}

		yield return new WaitForSeconds (0.01f);

		busy = false;

	}

}
