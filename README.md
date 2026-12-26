<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>Auto Recraft README</title>
<style>
:root{color-scheme:light dark;--bg:#fff;--fg:#1f2328;--code:#f0f2f5;--line:#d8dee4;--blue:#0969da;--green:#1a7f37;--red:#c62828;--amber:#8a5a00}
@media(prefers-color-scheme:dark){:root{--bg:#0d1117;--fg:#e6edf3;--code:#1c232d;--line:#30363d;--blue:#58a6ff;--green:#56d364;--red:#ff7b72;--amber:#e3b341}}
body{background:var(--bg);color:var(--fg);font:16px/1.6 system-ui,Segoe UI,sans-serif;max-width:46rem;margin:auto;padding:1.5rem}
h1{color:var(--blue);margin-bottom:0}
h2{color:var(--blue);border-bottom:2px solid var(--line);margin-top:2.5rem;padding-bottom:.2rem}
a{color:var(--blue)}
code,pre{background:var(--code);border-radius:5px;font-family:Consolas,monospace}
code{padding:.1rem .3rem;overflow-wrap:anywhere}
pre{padding:1rem;overflow-x:auto}
.box{border-left:5px solid;background:var(--code);padding:.6rem 1rem;border-radius:5px;margin:1rem 0}
.red{border-color:var(--red)}.green{border-color:var(--green)}.amber{border-color:var(--amber)}
.red b{color:var(--red)}.green b{color:var(--green)}.amber b{color:var(--amber)}
table{border-collapse:collapse;width:100%}
td,th{border:1px solid var(--line);padding:.35rem .6rem;text-align:left;vertical-align:top}
</style>
</head>
<body>

<h1>Auto Recraft</h1>
<p><b>Monster Hunter World: Iceborne</b> · Personal-use mod. Built and tested on game revision <b><u>421810</u></b>.</p>

<h2>What it does</h2>
<div class="box green">During a quest or expedition, when you use an item whose <b>auto-craft box is checked</b> and you have the ingredients in your pouch, a replacement is <b>crafted immediately</b>, up to the carry limit.</div>

<h2>Requirements</h2>
<ul>
<li>Monster Hunter World: Iceborne (PC, Steam)</li>
<li>SharpPluginLoader 3.2.1 and everything its <a href="https://fexty12573.github.io/SharpPluginLoader/Install/Installation.html">install guide</a> lists</li>
<li><code>itemMake.imk</code> and <code>itemData.itm</code> (see <a href="#data">Getting the game data files</a>)</li>
</ul>

<h2>Installation</h2>
<div class="box amber"><b>Back up your save first:</b> <code>Steam\userdata\&lt;your id&gt;\582010</code></div>
<ol>
<li><b>Close the game.</b></li>
<li>Install SharpPluginLoader.</li>
<li>Copy the files so the game folder looks like this:
<pre>Monster Hunter World\
  nativePC\
    plugins\
      CSharp\
        AutoRecraft.dll
        AutoRecraft\
          itemMake.imk
          itemData.itm</pre></li>
<li>Start the game, press <code>F9</code> and open the <b>Auto Recraft</b> section. It should show <code>Recipes loaded: 101</code> on an unmodded game.</li>
</ol>
<p><b>Uninstall:</b> close the game, then delete <code>AutoRecraft.dll</code> and the <code>AutoRecraft</code> folder.</p>

<h2 id="data">Getting the game data files</h2>
<ol>
<li>Get <a href="https://www.nexusmods.com/monsterhunterworld/mods/411">MHWNoChunk</a>.</li>
<li>It needs <code>oo2core_8_win64.dll</code> next to <code>MHWNoChunk.exe</code>. Recent versions can download it; otherwise copy it from a game that ships it (e.g. Call of Duty Warzone) or from this <a href="https://discord.gg/FrY898fUmQ">Discord</a> server.</li>
<li>Open the tool and tick <b>Merge all chunks</b>.</li>
<li>Drag any <code>chunk*.bin</code>(I recommend the smallest size) file from <code>Monster Hunter World\chunk</code> onto the tool.</li>
<li>Under <code>common\item</code>, tick <code>itemMake.imk</code> and <code>itemData.itm</code>.</li>
<li>Click <b>Extract Selected</b> and choose an empty folder.</li>
<li>Copy the two files into <code>nativePC\plugins\CSharp\AutoRecraft\</code></li>
</ol>

<h2>How it behaves</h2>
<div class="box amber"><b>Any pouch decrease that does not go into the item box counts as “used”</b>, including using an item as a crafting ingredient. Uncheck its auto-craft box if you don’t want it replaced.<br><b>Ammo is not supported.</b></div>

<h2>Maintenance</h2>
<h3>After a game update, or when item/recipe mods change</h3>
<ul>
<li>Extract <code>itemMake.imk</code> and <code>itemData.itm</code> again.</li>
<li>If a mod puts either file in <code>nativePC\common\item\</code>, the plugin uses that copy automatically.</li>
</ul>
<h3>After SharpPluginLoader updates</h3>
<ul>
<li>In the project folder, run:
<pre>dotnet add package SharpPluginLoader.Core
dotnet build -c Release</pre></li>
<li>With the game closed, copy <code>bin\Release\net11.0\AutoRecraft.dll</code> to <code>nativePC\plugins\CSharp\</code></li>
<li>If the loader needs a newer .NET, change <code>TargetFramework</code> in <code>AutoRecraft.csproj</code> to match.</li>
</ul>
<h3>Missing area (no crafting in a particular place)</h3>
<ul>
<li>Read <code>state=</code> in the F9 panel there, add the number to <code>QuestStates</code> in <code>Class1.cs</code> and rebuild.</li>
<li>Maps Confirmed: <code>101, 102, 103, 104, 105, 108, 109</code>.</li>
<li>Arenas Confirmed: <code>201, 202</code>.</li>
<li>Base & Hubs seen: <code>301, 302, 303, 305, 306</code>. <b>Do not add these.</b></li>
<li>Special Maps seen: <code>409, 415</code></li>
</ul>
The rest of the list is inferred.

<h2>New game version: addresses</h2>
<div class="box red"><b>WARNING: the mod writes to memory.</b> If the game version changes, <b>remove AutoRecraft.dll first</b>. Wrong addresses can crash the game or damage your save.</div>
<table>
<tr><th>Value in AutoRecraft.cs</th><th>Meaning</th></tr>
<tr><td><code>0x145013950</code></td><td>Pointer to the save data object</td></tr>
<tr><td><code>+0xA0</code></td><td>Active save slot number (0–2)</td></tr>
<tr><td><code>+0xA8</code></td><td>Pointer to the start of the save slots</td></tr>
<tr><td><code>0x26CC00</code></td><td>Size of one save slot</td></tr>
<tr><td><code>0x1451C42B8</code></td><td>Pointer to the area object</td></tr>
<tr><td><code>+0xD328</code></td><td>Area number (“state”)</td></tr>
<tr><td><code>slot+0x38088</code></td><td>Item pouch, 24 entries of 0x10 bytes (ID, then count)</td></tr>
<tr><td><code>slot+0x38A10</code></td><td>Item box, 2150 entries of 0x10 bytes (ID, then count)</td></tr>
<tr><td><code>slot+0x1403B8</code></td><td>Auto-craft checkboxes, one bit per recipe ID</td></tr>
</table>

<h3>Finding them again</h3>
<p>Use Cheat Engine, <b>offline, with a backed-up save</b>.</p>
<ol>
<li><b>Pouch:</b> scan for an item’s count, use one, scan again, repeat. Change the value to confirm which address is real. The item ID is 4 bytes before it.</li>
<li><b>Save pointers:</b> use Cheat Engine’s pointer scan on that address. Keep paths that still work after restarting the game.</li>
<li><b>Offsets:</b> slot offset = item address − slot start address.</li>
<li><b>Box and checkboxes:</b> change one thing in game and search near the slot for what changed.</li>
<li><b>Area number:</b> scan for the current value, move to another area, scan again.</li>
</ol>
<p>The SharpPluginLoader community may already have updated addresses, so ask there first.</p>

<h2>Check after any change</h2>
<ul>
<li>✅ F9 panel(SharpPluginLoader) shows the right state, checked recipes and pouch contents.</li>
<li>✅ Using a checked item crafts one and removes the ingredients.</li>
<li>✅ Unchecked items are not crafted.</li>
<li>✅ Moving items to the box does not craft.</li>
</ul>

<h2>Credits</h2>
<ul>
<li>Several addresses were found by studying <a href="https://www.nexusmods.com/monsterhunterworld/mods/9101">Autocraft Item Box</a> by CannierWolf.</li>
<li>File layouts from Synthlight’s MHW-Editor.</li>
<li>SharpPluginLoader by Fexty.</li>
</ul>

<h2>Keep in the backup zip</h2>
<p><code>AutoRecraft.dll</code>, <code>itemMake.imk</code>, <code>itemData.itm</code>, <code>Class1.cs</code>, <code>AutoRecraft.csproj</code>, this README.</p>

</body>
</html>