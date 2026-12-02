using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildMac
{
	[MenuItem ("Build/Build macOS App")]
	public static void Build ()
	{
		PlayerSettings.productName = "Materialize";
		PlayerSettings.companyName = "Bounding Box Software";
		PlayerSettings.SetApplicationIdentifier (UnityEditor.Build.NamedBuildTarget.Standalone, "com.boundingboxsoftware.materialize");
		PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
		PlayerSettings.resizableWindow = true;
		PlayerSettings.usePlayerLog = true;
		PlayerSettings.defaultScreenWidth = 1600;
		PlayerSettings.defaultScreenHeight = 900;

		UnityEditor.OSXStandalone.UserBuildSettings.architecture = UnityEditor.Build.OSArchitecture.x64ARM64;

		BuildPlayerOptions options = new BuildPlayerOptions {
			scenes = new[] { "Assets/MainScene.unity" },
			locationPathName = "Build/macOS/Materialize.app",
			target = BuildTarget.StandaloneOSX,
			options = BuildOptions.None
		};

		BuildReport report = BuildPipeline.BuildPlayer (options);
		Debug.Log ("BUILD RESULT: " + report.summary.result + " size=" + report.summary.totalSize + " errors=" + report.summary.totalErrors);
		if (Application.isBatchMode) {
			EditorApplication.Exit (report.summary.result == BuildResult.Succeeded ? 0 : 1);
		}
	}
}
