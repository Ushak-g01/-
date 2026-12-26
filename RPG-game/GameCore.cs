using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

public class GameCore
{
    public int HP { get; private set; }
    public int MaxHP { get; private set; }
    public int Coins { get; private set; }
    public List<string> Inventory { get; private set; }
    public string CurrentRoom { get; private set; }

    private readonly Dictionary<string, object> _flags;

    public GameCore()
    {
        HP = 30;
        MaxHP = 30;
        Coins = 0;
        Inventory = new List<string>();
        CurrentRoom = "tambour";
        _flags = new Dictionary<string, object>
        {
            { "gave_book", false },
            { "marta_offended", false },
            { "marta_in_organ", false },
            { "page_furnace", false },
            { "page_hall", false },
            { "page_chest", false },
            { "pages_inserted", 0 },
            { "chest_opened", false },
            { "valves_solved", false },
            { "lever_used", false },
            { "wrench_upgraded", false },
            { "finale", false },
            { "has_key", true },
            { "has_lockpick", false },
            { "door_furnace", false },
            { "furnace_cleared", false }
        };
    }

    // --- Флаги ---
    public bool GetBool(string key)
    {
        object v;
        if (_flags.TryGetValue(key, out v) && v is bool) return (bool)v;
        return false;
    }

    public int GetInt(string key)
    {
        object v;
        if (_flags.TryGetValue(key, out v) && v is int) return (int)v;
        return 0;
    }

    public void SetFlag(string key, object value)
    {
        _flags[key] = value;
    }

    // --- HP и монеты ---
    private static int ClampInt(int value, int min, int max)
    {
        if (value < min) return min;
        if (value > max) return max;
        return value;
    }

    public void ChangeHP(int delta)
    {
        HP = ClampInt(HP + delta, 0, MaxHP);
        if (HP <= 0) OnGameOver?.Invoke();
    }

    public void SyncHP(int value)
    {
        HP = ClampInt(value, 0, MaxHP);
    }

    public void AddCoins(int amount) => Coins += amount;

    public bool SpendCoins(int amount)
    {
        if (Coins < amount) return false;
        Coins -= amount;
        return true;
    }

    // --- Инвентарь ---
    public bool AddItem(string item)
    {
        if (Inventory.Count >= 6) return false;
        Inventory.Add(item);
        return true;
    }

    public bool RemoveItem(string item) => Inventory.Remove(item);

    public bool HasItem(string item) => Inventory.Contains(item);

    // --- Страницы Псалтыря ---
    public void TakePage(string pageFlag)
    {
        if (!new[] { "page_furnace", "page_hall", "page_chest" }.Contains(pageFlag)) return;
        if (GetBool(pageFlag)) return;

        SetFlag(pageFlag, true);
        AddItem("page");
    }

    public int PagesFound() => new[] { "page_furnace", "page_hall", "page_chest" }.Count(GetBool);

    public int PagesInserted() => GetInt("pages_inserted");

    public bool InsertPage()
    {
        if (PagesInserted() >= 3 || !HasItem("page")) return false;
        RemoveItem("page");
        SetFlag("pages_inserted", PagesInserted() + 1);
        return true;
    }

    public bool TryOpenOrganChest()
    {
        if (GetBool("chest_opened")) return true;
        if (PagesInserted() < 2) return false;

        SetFlag("chest_opened", true);
        TakePage("page_chest");
        return true;
    }

    // --- Труба и финал ---
    public string ShoutIntoPipe()
    {
        if (GetBool("marta_in_organ")) return "already";

        if (GetBool("gave_book"))
        {
            SetFlag("marta_in_organ", true);
            return "comes";
        }
        return "refuses";
    }

    public bool CheckFinale()
    {
        if (PagesInserted() < 3 || !GetBool("marta_in_organ")) return false;

        SetFlag("finale", true);
        return true;
    }

    // --- Навигация ---
    public void GotoRoom(string room) => CurrentRoom = room;

    public void Reset()
    {
        var fresh = new GameCore();
        HP = fresh.HP;
        MaxHP = fresh.MaxHP;
        Coins = fresh.Coins;
        Inventory = fresh.Inventory;
        CurrentRoom = fresh.CurrentRoom;
        _flags.Clear();
        foreach (var kv in fresh._flags) _flags[kv.Key] = kv.Value;
    }

    // --- Сохранение / загрузка ---
    public void Save(string path)
    {
        var sb = new StringBuilder();
        sb.AppendLine("HP=" + HP);
        sb.AppendLine("MaxHP=" + MaxHP);
        sb.AppendLine("Coins=" + Coins);
        sb.AppendLine("Room=" + CurrentRoom);
        sb.AppendLine("INV=" + string.Join(";", Inventory));
        foreach (var kv in _flags)
        {
            if (kv.Value is bool b)
                sb.AppendLine("FLAGB:" + kv.Key + "=" + (b ? "1" : "0"));
            else if (kv.Value is int i)
                sb.AppendLine("FLAGI:" + kv.Key + "=" + i);
        }
        File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
    }

    public bool Load(string path)
    {
        if (!File.Exists(path)) return false;

        string[] lines = File.ReadAllLines(path, Encoding.UTF8);
        foreach (string line in lines)
        {
            int sep = line.IndexOf('=');
            if (sep <= 0) continue;
            string key = line.Substring(0, sep);
            string value = line.Substring(sep + 1);

            if (key == "HP") HP = ParseInt(value, 30);
            else if (key == "MaxHP") MaxHP = ParseInt(value, 30);
            else if (key == "Coins") Coins = ParseInt(value, 0);
            else if (key == "Room") CurrentRoom = value;
            else if (key == "INV")
            {
                Inventory.Clear();
                if (!string.IsNullOrEmpty(value))
                    Inventory.AddRange(value.Split(';'));
            }
            else if (key.StartsWith("FLAGB:"))
                _flags[key.Substring(6)] = value == "1";
            else if (key.StartsWith("FLAGI:"))
                _flags[key.Substring(6)] = ParseInt(value, 0);
        }
        return true;
    }

    private static int ParseInt(string s, int fallback)
    {
        int v;
        return int.TryParse(s, out v) ? v : fallback;
    }

    // События (для консольного UI)
    public event Action OnLog;
    public event Action OnGameOver;
}
