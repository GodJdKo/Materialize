using UnityEngine;
using System;
using System.IO;
using System.Diagnostics;
using System.Runtime.InteropServices;

// Cross-platform image conversion helpers.
// Windows: native FreeImage.dll (as in the original Materialize).
// macOS:   the built-in `sips` tool for BMP/TGA/TIFF and `osascript` for the image clipboard.
public static class ImageConvert
{
	public static string TempDir {
		get {
			string dir = Application.temporaryCachePath;
			if (!Directory.Exists (dir)) {
				Directory.CreateDirectory (dir);
			}
			return dir;
		}
	}

	public static string TempPath (string name)
	{
		return Path.Combine (TempDir, name);
	}

	static bool IsWindows {
		get {
			return Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor;
		}
	}

	// ---------------------------------------------------------------- Windows / FreeImage

	const int FIF_UNKNOWN = -1, FIF_BMP = 0, FIF_JPEG = 2, FIF_PNG = 13, FIF_TARGA = 17, FIF_TIFF = 18;
	const int TIFF_NONE = 0x0800;

	[DllImport ("FreeImage")] static extern IntPtr FreeImage_Load (int fif, string filename, int flags);
	[DllImport ("FreeImage")] static extern void FreeImage_Unload (IntPtr dib);
	[DllImport ("FreeImage")] static extern bool FreeImage_Save (int fif, IntPtr dib, string filename, int flags);
	[DllImport ("FreeImage")] static extern IntPtr FreeImage_MakeThumbnail (IntPtr dib, int maxPixelSize, bool convert);

	static int FifFromExtension (string ext)
	{
		switch (ext.ToLower ().TrimStart ('.')) {
		case "bmp": return FIF_BMP;
		case "tga": return FIF_TARGA;
		case "tif":
		case "tiff": return FIF_TIFF;
		case "png": return FIF_PNG;
		case "jpg":
		case "jpeg": return FIF_JPEG;
		default: return FIF_UNKNOWN;
		}
	}

	// ---------------------------------------------------------------- macOS / sips

	static string SipsFormat (string ext)
	{
		switch (ext.ToLower ().TrimStart ('.')) {
		case "bmp": return "bmp";
		case "tga": return "tga";
		case "tif":
		case "tiff": return "tiff";
		case "jpg":
		case "jpeg": return "jpeg";
		default: return "png";
		}
	}

	static bool Run (string exe, string args)
	{
		try {
			Process p = new Process ();
			p.StartInfo.FileName = exe;
			p.StartInfo.Arguments = args;
			p.StartInfo.UseShellExecute = false;
			p.StartInfo.CreateNoWindow = true;
			p.StartInfo.RedirectStandardOutput = true;
			p.StartInfo.RedirectStandardError = true;
			p.Start ();
			p.StandardOutput.ReadToEnd ();
			string err = p.StandardError.ReadToEnd ();
			p.WaitForExit ();
			if (p.ExitCode != 0) {
				UnityEngine.Debug.Log (exe + " failed: " + err);
				return false;
			}
			return true;
		} catch (Exception e) {
			UnityEngine.Debug.Log (e);
			return false;
		}
	}

	// AppleScript string literal
	static string Q (string s)
	{
		return "\"" + s.Replace ("\\", "\\\\").Replace ("\"", "\\\"") + "\"";
	}

	// Process command-line argument
	static string A (string s)
	{
		return "\"" + s.Replace ("\"", "\\\"") + "\"";
	}

	static bool Sips (string src, string dst, string format, int maxSize)
	{
		if (File.Exists (dst)) {
			File.Delete (dst);
		}
		string args = "-s format " + format + " ";
		if (maxSize > 0) {
			args += "-Z " + maxSize + " ";
		}
		args += A (src) + " --out " + A (dst);
		return Run ("/usr/bin/sips", args) && File.Exists (dst);
	}

	// ---------------------------------------------------------------- public API

	// Converts any supported image (bmp/tga/tif/png/jpg) to a PNG file.
	public static bool ConvertToPng (string src, string dstPng)
	{
		if (IsWindows) {
			IntPtr bmp = FreeImage_Load (FifFromExtension (Path.GetExtension (src)), src, 0);
			if (bmp == IntPtr.Zero) return false;
			bool ok = FreeImage_Save (FIF_PNG, bmp, dstPng, 0);
			FreeImage_Unload (bmp);
			return ok;
		}
		string ext = Path.GetExtension (src).ToLower ();
		if (ext == ".png") {
			File.Copy (src, dstPng, true);
			return true;
		}
		return Sips (src, dstPng, "png", 0);
	}

	// Converts a PNG file to the given format (bmp/tga/tiff).
	public static bool ConvertFromPng (string srcPng, string dst, string extension)
	{
		if (IsWindows) {
			IntPtr bmp = FreeImage_Load (FIF_PNG, srcPng, 0);
			if (bmp == IntPtr.Zero) return false;
			int fif = FifFromExtension (extension);
			bool ok = FreeImage_Save (fif, bmp, dst, fif == FIF_TIFF ? TIFF_NONE : 0);
			FreeImage_Unload (bmp);
			return ok;
		}
		return Sips (srcPng, dst, SipsFormat (extension), 0);
	}

	// Writes a PNG thumbnail whose largest side is maxSize pixels.
	public static bool MakeThumbnailPng (string src, string dstPng, int maxSize)
	{
		if (IsWindows) {
			IntPtr bmp = FreeImage_Load (FifFromExtension (Path.GetExtension (src)), src, 0);
			if (bmp == IntPtr.Zero) return false;
			IntPtr thumb = FreeImage_MakeThumbnail (bmp, maxSize, true);
			bool ok = FreeImage_Save (FIF_PNG, thumb, dstPng, 0);
			FreeImage_Unload (bmp);
			FreeImage_Unload (thumb);
			return ok;
		}
		return Sips (src, dstPng, "png", maxSize);
	}

	// Writes the image currently on the system clipboard to a PNG file.
	public static bool ClipboardToPng (string dstPng)
	{
		if (IsWindows) {
			return Run (Path.Combine (Application.streamingAssetsPath, "c2i.exe"), A (dstPng)) && File.Exists (dstPng);
		}
		if (File.Exists (dstPng)) {
			File.Delete (dstPng);
		}
		string script = "set f to open for access (POSIX file " + Q (dstPng) + ") with write permission\n" +
		                "try\n write (the clipboard as «class PNGf») to f\nend try\nclose access f";
		string scriptPath = TempPath ("paste.applescript");
		File.WriteAllText (scriptPath, script);
		return Run ("/usr/bin/osascript", A (scriptPath)) && File.Exists (dstPng) && new FileInfo (dstPng).Length > 0;
	}

	// Puts a PNG file on the system clipboard as an image.
	public static bool PngToClipboard (string srcPng)
	{
		if (IsWindows) {
			return Run (Path.Combine (Application.streamingAssetsPath, "i2c.exe"), A (srcPng));
		}
		string script = "set the clipboard to (read (POSIX file " + Q (srcPng) + ") as «class PNGf»)";
		string scriptPath = TempPath ("copy.applescript");
		File.WriteAllText (scriptPath, script);
		return Run ("/usr/bin/osascript", A (scriptPath));
	}

	// Path for a per-user data file (settings, favorites).
	// Windows keeps the original location next to the executable.
	public static string AppDataFile (string name)
	{
		string dataPath = Application.dataPath;
		if (Application.isEditor) {
			return Path.Combine (dataPath, name);
		}
		if (IsWindows) {
			return dataPath.Substring (0, dataPath.Length - 16) + name;
		}
		return Path.Combine (Application.persistentDataPath, name);
	}

	// Moves a file or folder to the Recycle Bin / Trash.
	public static bool MoveToTrash (string path)
	{
		if (IsWindows) {
			return Run (Path.Combine (Application.streamingAssetsPath, "f2rb.exe"), A (path.Replace ("/", "\\")));
		}
		string script = "tell application \"Finder\" to delete (POSIX file " + Q (path) + " as alias)";
		string scriptPath = TempPath ("trash.applescript");
		File.WriteAllText (scriptPath, script);
		return Run ("/usr/bin/osascript", A (scriptPath));
	}
}
