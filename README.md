# Quasimorph Unity Explorer

![thumbnail icon](media/thumbnail.png)

Unity Explorer for Quasimorph

Uses https://github.com/NBKRedSpy/UnityExplorer-Standalone-Harmony which is a fork of https://github.com/sinai-dev/UnityExplorer

Unity Explorer startup messages and errors are written to the game's `Player.log` with the `[UnityExplorer]` prefix.
The bundled Explorer DLL is built for Quasimorph's Unity 6000.6 API. See the fork's README
for the Unity 6000.6 build and dependency-merging instructions.

# Configuration

## Unity Explorer Specific Configuration
The Unity Explorer's configs will be created at \<steam dir\>\steamapps\workshop\content\2059170\3494516652

## MCM
This mod optionally supports the Mod Configuration Menu.

## Config File
The configuration file will be created on the first game run and can be found at `%AppData%\..\LocalLow\Magnum Scriptum Ltd\Quasimorph_ModConfigs\MapMarkers\config.json`.

|Name|Default|Description|
|--|--|--|
|Enable|True|Enables the UE.  If false, UE will not be initialized and has no impact on the game whatsoever.|

# Buy Me a Coffee
If you enjoy my mods and want to buy me a coffee, check out my [Ko-Fi](https://ko-fi.com/nbkredspy71915) page.
Thanks!

# Source Code
Source code is available on GitHub at https://github.com/NBKRedSpy/QM_UnityExplorer

# Change Log
## 1.1.0
* Added option to disable UE instead of needing to remove the mod.
* Added optional MCM support.

