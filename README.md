<div align="center">

# ⚒️ Auto Recraft

**Monster Hunter World: Iceborne**

![Game revision](https://img.shields.io/badge/game_revision-421810-blue)
![SharpPluginLoader](https://img.shields.io/badge/SharpPluginLoader-3.2.1-green)
![Use](https://img.shields.io/badge/use-personal-orange)

Personal-use mod. Built and tested on game revision <ins>**421810**</ins>.

</div>

---

## ✨ What it does

> [!TIP]
> During a quest or expedition, when you use an item whose **auto-craft box is checked** and you have the ingredients in your pouch, a replacement is **crafted immediately**, up to the carry limit, and the game’s own **auto-craft notification** appears.

## 📋 Requirements

- Monster Hunter World: Iceborne (PC, Steam)
- SharpPluginLoader 3.2.1 and everything its [install guide](https://fexty12573.github.io/SharpPluginLoader/Install/Installation.html) lists
- `itemMake.imk`, `itemData.itm` and `item_eng.gmd` (see [Getting the game data files](#-getting-the-game-data-files))

## 🛠️ Installation

> [!IMPORTANT]
> **Back up your save first:** `Steam\userdata\<your id>\582010`

1. **Close the game.**
2. Install SharpPluginLoader.
3. Copy the files so the game folder looks like this:

   ```text
   Monster Hunter World\
     nativePC\
       plugins\
         CSharp\
           AutoRecraft.dll
           AutoRecraft\
             itemMake.imk
             itemData.itm
             item_eng.gmd
   ```

4. Start the game, press <kbd>F9</kbd> and open the **Auto Recraft** section. It should show `Recipes loaded: 101` on an unmodded game.

**Uninstall:** close the game, then delete `AutoRecraft.dll` and the `AutoRecraft` folder.

## 📦 Getting the game data files

1. Get [MHWNoChunk](https://www.nexusmods.com/monsterhunterworld/mods/411).
2. It needs `oo2core_8_win64.dll` next to `MHWNoChunk.exe`. Recent versions can download it. Otherwise, copy it from a game that ships it (e.g. Call of Duty Warzone) or get it from this [Discord](https://discord.gg/FrY898fUmQ) server.
3. Open the tool and tick **Merge all chunks**.
4. Drag any `chunk*.bin` file from `Monster Hunter World\chunk` onto the tool (I recommend the smallest one).
5. Tick `itemMake.imk` and `itemData.itm` under `common\item`, and `item_eng.gmd` under `common\text\steam`.
6. Click **Extract Selected** and choose an empty folder.
7. Copy the three files into `nativePC\plugins\CSharp\AutoRecraft\`

## ⚙️ How it behaves

> [!WARNING]
> **Any pouch decrease that does not go into the item box counts as “used”**, including using an item as a crafting ingredient. Uncheck its auto-craft box if you don’t want it replaced.
>
> **Ammo is not supported.** Item names in the notification come from the English file only.

## 🔧 Maintenance

### After a game update, or when item/recipe mods change

- Extract all three game files again.
- If a mod puts `itemMake.imk` or `itemData.itm` in `nativePC\common\item\`, the plugin uses that copy automatically.
- `item_eng.gmd` is always read from the `AutoRecraft` folder, so copy a modded one there yourself.

### After SharpPluginLoader updates

1. In the project folder, run:

   ```bash
   dotnet add package SharpPluginLoader.Core
   dotnet build -c Release
   ```

2. With the game closed, copy `bin\Release\net11.0\AutoRecraft.dll` to `nativePC\plugins\CSharp\`
3. If the loader needs a newer .NET, change `TargetFramework` in `AutoRecraft.csproj` to match.

The project must allow unsafe code. Keep this inside `<PropertyGroup>` in `AutoRecraft.csproj`:

```xml
<AllowUnsafeBlocks>true</AllowUnsafeBlocks>
```

### Missing area (no crafting in a particular place)

Read `state=` in the <kbd>F9</kbd> panel there, add the number to `QuestStates` in `AutoRecraft.cs` and rebuild.

| Area type | Numbers | Status |
|---|---|---|
| Maps | `101, 102, 103, 104, 105, 108, 109` | ✅ Confirmed |
| Arenas | `201, 202` | ✅ Confirmed |
| Special maps | `409, 415` | 👀 Seen |
| Base and hubs | `301, 302, 303, 305, 306` | ⛔ **Do not add** |

The rest of the list is inferred.

## 🧭 New game version: addresses

> [!CAUTION]
> **The mod writes to memory and calls game functions.** If the game version changes, **remove `AutoRecraft.dll` first**. Wrong addresses can crash the game or damage your save.

| Value in AutoRecraft.cs | Meaning |
|---|---|
| `0x145013950` | Pointer to the save data object |
| `+0xA0` | Active save slot number (0–2) |
| `+0xA8` | Pointer to the start of the save slots |
| `0x26CC00` | Size of one save slot |
| `0x1451C42B8` | Pointer to the area object |
| `+0xD328` | Area number (“state”) |
| `slot+0x38088` | Item pouch, 24 entries of 0x10 bytes (ID, then count) |
| `slot+0x38A10` | Item box, 2150 entries of 0x10 bytes (ID, then count) |
| `slot+0x1403B8` | Auto-craft checkboxes, one bit per recipe ID |
| `0x1451C4640` | Pointer to the UI object, used by the notification |
| `0x1418951E0` | Function: add or remove an item `(ID, amount, 0, 0)` |
| `0x141ADD370` | Function: show the notification `(UI, info, record)` |

<details>
<summary><b>🔍 Finding them again</b> (click to expand)</summary>

<br>

Use Cheat Engine, **offline, with a backed-up save**.

1. **Pouch:** scan for an item’s count, use one, scan again, repeat. Change the value to confirm which address is real. The item ID is 4 bytes before it.
2. **Save pointers:** use Cheat Engine’s pointer scan on that address. Keep paths that still work after restarting the game.
3. **Offsets:** slot offset = item address − slot start address.
4. **Box and checkboxes:** change one thing in game and search near the slot for what changed.
5. **Area number:** scan for the current value, move to another area, scan again.

**Functions** are harder to find again:

- **Add or remove item:** use *Find out what writes to this address* on a pouch count, pick up that item with auto-craft off, then follow the callers with <kbd>Shift</kbd>+<kbd>F8</kbd>.
- **Notification:** look for the call made right after a gathered item is received. Confirm it by replacing the call with code that does nothing and checking that the notification disappears.
- The layout of `info` and `record` may also change, so compare them with a fresh vanilla capture.

The SharpPluginLoader community may already have updated addresses, so ask there first.

</details>

## ✅ Check after any change

- [ ] The <kbd>F9</kbd> panel (SharpPluginLoader) shows the right state, checked recipes and pouch contents.
- [ ] Using a checked item crafts one and removes the ingredients.
- [ ] Unchecked items are not crafted.
- [ ] Moving items to the box does not craft.
- [ ] The notification shows the right name, icon and count.
- [ ] Using up the last ingredient or consumable causes no problems.
- [ ] Repeated quick crafting does not crash the game.

## 🙏 Credits

- Several addresses were found by studying [Autocraft Item Box](https://www.nexusmods.com/monsterhunterworld/mods/9101) by CannierWolf.
- File layouts from Synthlight’s MHW-Editor.
- SharpPluginLoader by Fexty.

## 🗜️ Keep in the backup zip

`AutoRecraft.dll`, `itemMake.imk`, `itemData.itm`, `item_eng.gmd`, `AutoRecraft.cs`, `AutoRecraft.csproj`, this README.