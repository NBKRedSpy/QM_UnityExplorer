[h1]Quasimorph Unity Explorer[/h1]


Unity Explorer for Quasimorph

Uses https://github.com/NBKRedSpy/UnityExplorer-Standalone-Harmony which is a fork of https://github.com/sinai-dev/UnityExplorer

[h1]Assembly-CSharp Log Warning Note[/h1]

The Player.log will show the following warning and can be ignored:
[i]Multiple loaded assemblies share the simple name 'Assembly-CSharp'. Type resolution will use the first registered. Avoid asmdef name collisions.[/i]

This is due to how Unity Explorer scans for dlls and has no effect.  It is just trying to reload the game's Assembly-CSharp.dll

[h1]Configuration[/h1]

[h2]Unity Explorer Specific Configuration[/h2]

The Unity Explorer's configs will be created at <steam dir>\steamapps\workshop\content\2059170\3494516652

[h2]MCM[/h2]

This mod optionally supports the Mod Configuration Menu.

[h2]Config File[/h2]

The configuration file will be created on the first game run and can be found at [i]%AppData%\..\LocalLow\Magnum Scriptum Ltd\Quasimorph_ModConfigs\MapMarkers\config.json[/i].
[table]
[tr]
[td]Name
[/td]
[td]Default
[/td]
[td]Description
[/td]
[/tr]
[tr]
[td]Enable
[/td]
[td]True
[/td]
[td]Enables the UE.  If false, UE will not be initialized and has no impact on the game whatsoever.
[/td]
[/tr]
[/table]

[h1]Buy Me a Coffee[/h1]

If you enjoy my mods and want to buy me a coffee, check out my [url=https://ko-fi.com/nbkredspy71915]Ko-Fi[/url] page.
Thanks!

[h1]Source Code[/h1]

Source code is available on GitHub at https://github.com/NBKRedSpy/QM_UnityExplorer

[h1]Change Log[/h1]

[url=https://github.com/NBKRedSpy/QM_UnityExplorer/blob/main/CHANGELOG.md]Change Log[/url]
