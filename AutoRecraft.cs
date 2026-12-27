using ImGuiNET;
using SharpPluginLoader.Core;
using SharpPluginLoader.Core.Memory;
using System.Text;

public class AutoRecraft : IPlugin
{
    public string Name => "Auto Recraft";
    public string Author => "Veekey";

    // Bit = the recipe's ID, which is also its auto-craft checkbox number
    private record Recipe(int Bit, int Output, int First, int Second, int Yield, int Max);

    private const string DataFolder = "nativePC/plugins/CSharp/AutoRecraft";
    private List<Recipe> _recipes = new();
    private string[] _names = Array.Empty<string>();

    private const int PouchOffset = 0x38088, PouchSlots = 24, Stride = 0x10;
    private const int BoxOffset = 0x38A10, BoxSlots = 2150;
    private const int FlagOffset = 0x1403B8;

    // These are area IDs. 101-105, 108, 109, 201 and 202 are confirmed.
    private static readonly HashSet<int> QuestStates = new()
    {
        100, 101, 102, 103, 104, 105, 106, 107, 108, 109,
        200, 201, 202,
        403, 405, 409, 411, 412, 413, 414, 415, 416, 417
    };

    // The game's own add/remove item function: (item ID, amount, 0, 0).
    // A negative amount removes. Only valid for game revision 421810.
    private static readonly NativeFunction<int, int, int, nint, int> GiveItem =
        new((nint)0x1418951E0);

    // Pouch and box counts from the previous frame, by output item ID
    private readonly Dictionary<int, (int Pouch, int Box)> _previous = new();
    private string _status = "";
    private nint _slot;

    public PluginData Initialize() => new PluginData();

    public void OnLoad()
    {
        try
        {
            _recipes = LoadRecipes();
            Log.Info($"Loaded {_recipes.Count} recipes");
        }
        catch (Exception e)
        {
            Log.Error($"Could not load recipes: {e.Message}");
        }

        try { _names = LoadNames(); }
        catch (Exception e) { Log.Error($"Could not load item names: {e.Message}"); }
    }

    // Uses a modded file from nativePC if there is one, so other item mods still apply
    private static byte[] ReadGameFile(string name)
    {
        string modded = Path.Combine("nativePC/common/item", name);
        return File.ReadAllBytes(File.Exists(modded) ? modded : Path.Combine(DataFolder, name));
    }

    // Both files: 10-byte header (entry count at byte 6), then fixed-size entries
    private static List<Recipe> LoadRecipes()
    {
        byte[] items = ReadGameFile("itemData.itm");
        var limits = new Dictionary<int, int>();
        for (int i = 0; i < BitConverter.ToInt32(items, 6); i++)
        {
            int p = 10 + i * 32;
            limits[BitConverter.ToInt32(items, p)] = items[p + 10];
        }

        byte[] make = ReadGameFile("itemMake.imk");
        var recipes = new List<Recipe>();
        for (int i = 0; i < BitConverter.ToInt32(make, 6); i++)
        {
            int p = 10 + i * 31;
            int id = BitConverter.ToInt32(make, p);
            int first = BitConverter.ToInt32(make, p + 6);
            int second = BitConverter.ToInt32(make, p + 10);
            int output = BitConverter.ToInt32(make, p + 14);
            int yield = BitConverter.ToInt32(make, p + 18);

            if (id >= 0 && id < 256 && first > 0 && output > 0 && yield > 0
                && limits.TryGetValue(output, out int max))
                recipes.Add(new Recipe(id, output, first, second, yield, max));
        }
        return recipes;
    }

    // The text block is at the end of the file, with its size stored at byte 32
    private static string[] LoadNames()
    {
        byte[] b = File.ReadAllBytes(Path.Combine(DataFolder, "item_eng.gmd"));
        int size = BitConverter.ToInt32(b, 32);
        return Encoding.UTF8.GetString(b, b.Length - size, size).Split('\0');
    }

    // Each item has two strings: name, then description
    private string ItemName(int id) =>
        id * 2 < _names.Length ? _names[id * 2] : $"Item {id}";

    // The game's own item pop-up. Only valid for game revision 421810.
    private unsafe void ShowPopup(Recipe r, int made)
    {
        nint ui = MemoryUtil.Read<nint>((nint)0x1451C4640);
        if (ui == 0) return;

        byte* info = stackalloc byte[0x200];
        byte* record = stackalloc byte[0x40];
        new Span<byte>(info, 0x200).Clear();
        new Span<byte>(record, 0x40).Clear();

        byte[] name = Encoding.UTF8.GetBytes(ItemName(r.First));
        name.AsSpan(0, Math.Min(name.Length, 0x7F)).CopyTo(new Span<byte>(info, 0x80));

        // Values copied from a vanilla auto-craft pop-up
        *(int*)(info + 0x100) = 11;
        *(int*)(info + 0x104) = 64;
        *(int*)(info + 0x114) = r.First;
        *(int*)(info + 0x118) = 4;
        *(int*)(info + 0x120) = made;
        *(int*)(info + 0x124) = 0;      // no ingredient left over to list
        *(int*)(info + 0x138) = -1;
        *(int*)(info + 0x13C) = 100;
        *(int*)(info + 0x140) = 14;
        *(int*)(info + 0x144) = 5;
        *(int*)(info + 0x1F0) = 1;

        // Ingredient and amount used, then the result and amount made
        *(int*)(record + 0x00) = r.First;
        *(int*)(record + 0x04) = made;
        *(int*)(record + 0x08) = made;
        *(int*)(record + 0x0C) = r.Output;
        *(int*)(record + 0x10) = made;
        *(int*)(record + 0x18) = 1;

        new NativeAction<nint, nint, nint>((nint)0x141ADD370)
            .Invoke(ui, (nint)info, (nint)record);
    }

    public void OnUpdate(float deltaTime)
    {
        _slot = 0;
        nint save = MemoryUtil.Read<nint>((nint)0x145013950);
        nint stage = MemoryUtil.Read<nint>((nint)0x1451C42B8);
        if (save == 0 || stage == 0) { _previous.Clear(); return; }

        int index = MemoryUtil.Read<int>(save + 0xA0);
        nint slots = MemoryUtil.Read<nint>(save + 0xA8);
        if (slots == 0 || index < 0 || index > 2) { _previous.Clear(); return; }

        _slot = slots + index * 0x26CC00;
        int state = MemoryUtil.Read<int>(stage + 0xD328);
        _status = $"state={state}";

        if (!QuestStates.Contains(state)) { _previous.Clear(); return; }

        nint pouch = _slot + PouchOffset;

        var boxCounts = ReadBox();

        foreach (var r in _recipes)
        {
            if (!IsChecked(r.Bit) || !_previous.TryGetValue(r.Output, out var old)) continue;

            int now = Count(pouch, r.Output);
            if (now >= old.Pouch) continue;

            // Items that went into the box were moved, not used
            int moved = Math.Max(0, boxCounts.GetValueOrDefault(r.Output) - old.Box);
            int used = old.Pouch - now - moved;

            int made = 0;
            while (made < used && Craft(pouch, r)) made += r.Yield;

            if (made > 0) ShowPopup(r, made);
        }

        // Record counts after all crafting, so ingredients used by crafting don't trigger more
        foreach (var r in _recipes)
            _previous[r.Output] = (Count(pouch, r.Output), boxCounts.GetValueOrDefault(r.Output));
    }

    public void OnImGuiRender()
    {
        ImGui.TextWrapped(_status);
        if (_slot == 0) return;

        ImGui.Text($"Recipes loaded: {_recipes.Count}");
        foreach (var r in _recipes.Where(r => IsChecked(r.Bit)))
            ImGui.Text($"Checked {r.Bit}: {r.First} + {r.Second} -> {r.Yield}x {r.Output} (max {r.Max})");

        for (int i = 0; i < PouchSlots; i++)
        {
            nint p = _slot + PouchOffset + i * Stride;
            int id = MemoryUtil.Read<int>(p);
            int count = MemoryUtil.Read<int>(p + 4);
            if (id > 0 && count > 0) ImGui.Text($"id={id} count={count}");
        }
    }

    private bool IsChecked(int bit) =>
        (MemoryUtil.Read<byte>(_slot + FlagOffset + bit / 8) & (1 << (bit % 8))) != 0;

    // Returns the address of the pouch entry holding this item, or 0.
    private static nint Find(nint pouch, int id)
    {
        for (int i = 0; i < PouchSlots; i++)
        {
            nint p = pouch + i * Stride;
            if (MemoryUtil.Read<int>(p) == id && MemoryUtil.Read<int>(p + 4) > 0)
                return p;
        }
        return 0;
    }

    private static int Count(nint pouch, int id)
    {
        nint p = Find(pouch, id);
        return p == 0 ? 0 : MemoryUtil.Read<int>(p + 4);
    }

    // Total of each item in the box, by item ID
    private Dictionary<int, int> ReadBox()
    {
        var totals = new Dictionary<int, int>();
        for (int i = 0; i < BoxSlots; i++)
        {
            nint p = _slot + BoxOffset + i * Stride;
            int id = MemoryUtil.Read<int>(p);
            if (id > 0)
                totals[id] = totals.GetValueOrDefault(id) + MemoryUtil.Read<int>(p + 4);
        }
        return totals;
    }

    private static nint FindEmpty(nint pouch)
    {
        for (int i = 0; i < PouchSlots; i++)
        {
            nint p = pouch + i * Stride;
            if (MemoryUtil.Read<int>(p) == 0 || MemoryUtil.Read<int>(p + 4) == 0)
                return p;
        }
        return 0;
    }

    private static unsafe bool Craft(nint pouch, Recipe r)
    {
        nint first = Find(pouch, r.First);
        nint second = r.Second == 0 ? 0 : Find(pouch, r.Second);
        int have = Count(pouch, r.Output);
        if (first == 0 || (r.Second != 0 && second == 0) || have + r.Yield > r.Max) return false;

        // Make sure the result has somewhere to go before using ingredients
        bool hasRoom = have > 0 || FindEmpty(pouch) != 0
            || MemoryUtil.Read<int>(first + 4) == 1
            || (second != 0 && MemoryUtil.Read<int>(second + 4) == 1);
        if (!hasRoom) return false;

        GiveItem.Invoke(r.First, -1, 0, 0);
        if (r.Second != 0) GiveItem.Invoke(r.Second, -1, 0, 0);
        GiveItem.Invoke(r.Output, r.Yield, 0, 0);

        Log.Info($"Auto-crafted {r.Yield} of item {r.Output}");
        return true;
    }
}