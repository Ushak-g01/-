using System;
using System.Collections.Generic;
using System.Linq;

public class BattleCore
{
    public enum BattleResult { None, Win, Defeat, Flee }

    public class Unit
    {
        public string Id;
        public string Name;
        public int HP;
        public int Atk;
        public bool Alive;
        public bool Charging;
    }

    private static readonly Random Rng = new Random();

    private Unit _player;
    private List<Unit> _enemies;
    private bool _blocking;
    private bool _leverUsed;
    private GameCore _game;

    public BattleResult Result { get; private set; }
    public event Action<string> OnLog;

    public IReadOnlyList<Unit> Enemies => _enemies;

    private void Log(string msg) => OnLog?.Invoke(msg);

    public void Start(GameCore game)
    {
        _game = game;
        Result = BattleResult.None;
        _blocking = false;
        _leverUsed = false;

        _player = new Unit
        {
            Id = "player",
            Name = "Игрок",
            HP = game.HP,
            Atk = game.GetBool("wrench_upgraded") ? 7 : 5,
            Alive = true
        };

        _enemies = new List<Unit>();
        _enemies.Add(new Unit { Id = "heavy", Name = "Паровой болван", HP = 22, Atk = 6, Alive = true });
        _enemies.Add(new Unit { Id = "fast", Name = "Медный сверлок", HP = 12, Atk = 3, Alive = true });

        Log("В Плавильне два робота. Слева — Болван, справа — Сверлок.");
    }

    public void PlayerAttack(int enemyIndex)
    {
        if (Result != BattleResult.None || enemyIndex < 0 || enemyIndex >= _enemies.Count || !_enemies[enemyIndex].Alive) return;
        HitEnemy(_enemies[enemyIndex], _player.Atk + Rng.Next(5) - 2);
        EndTurn();
    }

    public void PlayerBlock()
    {
        if (Result != BattleResult.None) return;
        _blocking = true;
        Log("Вы поднимаете гаечный ключ как щит.");
        EndTurn();
    }

    public void PlayerUseItem(string item)
    {
        if (Result != BattleResult.None) return;

        if (item == "potion")
        {
            if (_game.RemoveItem("potion"))
            {
                _player.HP = Math.Min(_player.HP + 10, _game.MaxHP);
                Log("Зелье шипит и греет. +10 HP.");
            }
            else Log("Зелья нет.");
        }
        else if (item == "holy_steam")
        {
            if (_game.RemoveItem("holy_steam"))
            {
                Log("Вы отвинчиваете банку «святого пара». Враги шипят!");
                foreach (Unit e in _enemies.Where(e => e.Alive).ToList())
                    HitEnemy(e, 15);
            }
            else Log("Святого пара нет.");
        }
        EndTurn();
    }

    public void PlayerPullLever()
    {
        if (Result != BattleResult.None) return;
        if (_leverUsed) { Log("Рычаг уже дёрнут."); return; }

        _leverUsed = true;
        _game.SetFlag("lever_used", true);

        Unit heavy = _enemies.FirstOrDefault(e => e.Id == "heavy");
        if (heavy != null && heavy.Alive)
        {
            heavy.HP = 0;
            heavy.Alive = false;
            Log("Рычаг лязгает — Болван замирает навсегда!");
        }
        EndTurn();
    }

    public void PlayerFlee()
    {
        if (Result != BattleResult.None) return;

        if (Rng.Next(2) == 0)
        {
            Log("Вы выкатываетесь в дверь Тамбура.");
            Finish(BattleResult.Flee);
        }
        else
        {
            Log("Дверь лязгает прямо перед носом. Ход потерян.");
            EndTurn();
        }
    }

    private void EndTurn()
    {
        CheckEnd();
        if (Result != BattleResult.None) return;

        foreach (Unit enemy in _enemies.Where(e => e.Alive).ToList())
        {
            if (_player.HP <= 0) break;

            if (enemy.Id == "heavy")
            {
                if (enemy.Charging)
                {
                    DamagePlayer(enemy.Atk * 2, enemy.Name);
                    enemy.Charging = false;
                }
                else if (Rng.Next(2) == 0)
                {
                    enemy.Charging = true;
                    Log(enemy.Name + " гудит и копит пар — следующий удар будет сильным!");
                }
                else
                {
                    DamagePlayer(enemy.Atk, enemy.Name);
                }
            }
            else if (enemy.Id == "fast")
            {
                for (int i = 0; i < 2 && _player.HP > 0; i++)
                    DamagePlayer(enemy.Atk, enemy.Name);
            }
        }
        _blocking = false;
        CheckEnd();
    }

    private void CheckEnd()
    {
        if (Result != BattleResult.None) return;

        if (_enemies.Count(e => e.Alive) == 0)
        {
            Log("Плавильня затихает. Только пар из труб.");
            Finish(BattleResult.Win);
        }
        else if (_player.HP <= 0)
        {
            Finish(BattleResult.Defeat);
        }
    }

    private void Finish(BattleResult result)
    {
        Result = result;
        if (result == BattleResult.Win || result == BattleResult.Flee)
            _game.SyncHP(_player.HP);
    }

    private void HitEnemy(Unit e, int dmg)
    {
        e.HP -= dmg;
        Log($"Удар по «{e.Name}»: {dmg} урона.");
        if (e.HP <= 0)
        {
            e.Alive = false;
            Log(e.Name + " разваливается на шестерёнки.");
        }
    }

    private void DamagePlayer(int raw, string who)
    {
        int dmg = _blocking ? (raw + 1) / 2 : raw;
        _player.HP -= dmg;
        Log($"{who} бьёт вас: {dmg} урона" + (_blocking ? " (блок!)" : "") + ".");
    }
}