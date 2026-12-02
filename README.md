# Materialize — macOS port

A macOS fork of [Materialize](https://github.com/BoundingBoxSoftware/Materialize) by Bounding Box Software. It is a standalone tool that creates PBR texture maps (height, normal, metallic, smoothness, edge, AO) from a single image.

The original only ran on Windows. This fork builds a native **Universal macOS app** (Apple Silicon + Intel).

## What changed from upstream

- **Unity 6** — the project moved from Unity 2017.4 to Unity 6000.6.
- **No Windows-only dependencies on macOS**
  - Images: BMP / TGA / TIFF loading, saving and thumbnails use macOS's built-in `sips`. Windows still uses `FreeImage.dll` through `Assets/Scripts/ImageConvert.cs`.
  - Image copy / paste uses the macOS clipboard (`osascript`) instead of `c2i.exe` / `i2c.exe`.
  - Deleting from the file browser moves items to the macOS Trash instead of calling `f2rb.exe`.
  - Settings and favorites are stored in `~/Library/Application Support/Bounding Box Software/Materialize/`.
  - Temporary files are written to the user cache, not inside the app bundle.
- **UI scale for Retina / HiDPI screens** — the interface scales with screen density automatically.
  - Settings → *UI Scale* has −/+ buttons, a slider (50–400 %) and an *Auto* button.
  - Shortcuts: `Cmd =` / `Cmd -` / `Cmd 0` (auto).
- **Cleanup**
  - Removed unused code that could not compile: the OBJ-IO library, which was missing its sources upstream because of an over-broad `[Oo]bj/` ignore rule, and the Windows-only `ClipboardHelper.dll`, `FreeImageNET.dll` and I18N DLLs.
  - Replaced an obsolete runtime shader with Unity's built-in one.

## Building

1. Install **Unity 6000.6.x** with *Mac Build Support (Mono)*.
2. Open the project. Unity imports it the first time.
3. Run the menu **Build → Build macOS App**. Or build headless:

   ```bash
   /path/to/Unity.app/Contents/MacOS/Unity -batchmode -nographics \
     -projectPath . -buildTarget OSXUniversal \
     -executeMethod BuildMac.Build -logFile build.log
   ```

The app is written to `Build/macOS/Materialize.app`.

> **Note:** if your Unity install lives on an exFAT/FAT drive, macOS creates `._*` AppleDouble files next to the DLLs, and the Unity linker then fails with `Failed to resolve assembly ... ._Unity.Scripting.dll`. Delete them:
> `find /path/to/Unity/PlaybackEngines -name '._*' -delete`

## License

Same as upstream — see [LICENSE](LICENSE).
