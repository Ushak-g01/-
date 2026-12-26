using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace RpgVisual
{
    // ===== Состояние =====
    public class GameState
    {
        public int Hp = 100, MaxHp = 100;
        public int Gold = 3;
        public bool GaveBook = false;
        public bool HasPick = true;
        public bool HasKey = false;
        public bool HasWrench = false;
        public bool Page1 = false;
        public bool Page2 = false;
        public bool Page3 = false;
        public bool OrganLockOpened = false;
        public bool ChestOpened = false;
        public bool BookComplete = false;
        public bool MarthaCame = false;
        public bool Robot1Dead = false;
        public bool Robot2Dead = false;
        public bool LeverUsed = false;
        public string CurrentNode = "start";
        public List<string> Log = new List<string>();
    }

    public class Choice
    {
        public string Text;
        public string NextNode;
        public Action<GameState> Effect;
        public Func<GameState, bool> Condition;
    }

    public class StoryNode
    {
        public string Speaker;
        public string Text;
        public string SceneBg;
        public List<Choice> Choices = new List<Choice>();
    }

    public interface ICoreBridge
    {
        GameState State { get; }
        StoryNode GetCurrentNode();
        void Choose(int index);
    }

    // ===== Загрузчик картинок по имени =====
    public class SpriteManager
    {
        private Dictionary<string, Bitmap> cache = new Dictionary<string, Bitmap>();

        public SpriteManager()
        {
            string dir = Path.Combine(Application.StartupPath, "assets");
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            LoadAll(dir);
        }

        private void LoadAll(string dir)
        {
            foreach (var file in Directory.GetFiles(dir, "*.png"))
            {
                try
                {
                    var bmp = new Bitmap(file);
                    cache[Path.GetFileNameWithoutExtension(file)] = bmp;
                }
                catch { }
            }
        }

        public Bitmap Get(string name)
        {
            return cache.TryGetValue(name, out var bmp) ? bmp : null;
        }

        public bool Has(string name) => cache.ContainsKey(name);
    }

    // ===== Ядро-заглушка с сюжетом =====
    public class StubCore : ICoreBridge
    {
        Dictionary<string, StoryNode> nodes = new Dictionary<string, StoryNode>();
        public GameState State { get; private set; } = new GameState();

        public StubCore()
        {
            // Тамбур
            nodes["start"] = new StoryNode
            {
                Speaker = "Тамбур",
                Text = "Ты входишь в тамбур паровой церкви. Здесь пахнет маслом и старой бумагой. За стойкой — Марта, механик с гаечным ключом наперевес.",
                SceneBg = "tambur",
                Choices = new List<Choice>
                {
                    new Choice { Text = "Показать Марте Паровой Псалтырь", NextNode = "martha_give",
                        Effect = s => { s.GaveBook = true; s.Gold += 1; s.Log.Add("Отдал книгу Марте"); } },
                    new Choice { Text = "Не отдавать книгу", NextNode = "martha_refuse",
                        Effect = s => { s.GaveBook = false; s.Log.Add("Не отдал книгу"); } },
                    new Choice { Text = "Спросить про Плавильню", NextNode = "martha_info" }
                }
            };

            nodes["martha_give"] = new StoryNode
            {
                Speaker = "Марта",
                Text = "«Паровой Псалтырь? Ты либо гений, либо покойник. Дай посмотреть». Она берёт книгу и даёт тебе зелье. «Три страницы украдены. Одна — в Плавильне, в сундуке. Вторая — в Органной, за органом. Третья — у меня. Шутка. Третья — в сундуке в Органной, но откроется, только когда вставишь первые две. Собери все — и книга заговорит. И позови меня, я умею читать».",
                SceneBg = "tambur",
                Choices = new List<Choice>
                {
                    new Choice { Text = "Идти в Плавильню", NextNode = "plavilnya" },
                    new Choice { Text = "Спросить ещё раз", NextNode = "martha_info" }
                }
            };

            nodes["martha_refuse"] = new StoryNode
            {
                Speaker = "Марта",
                Text = "«Жадина. Купи отмычку. Дверь в Плавильню заперта, а ключ от неё — у меня. Шутка. Вот отмычка, три монеты. И не зови меня потом читать. Я обиделась».",
                SceneBg = "tambur",
                Choices = new List<Choice>
                {
                    new Choice { Text = "Идти в Плавильню", NextNode = "plavilnya" }
                }
            };

            nodes["martha_info"] = new StoryNode
            {
                Speaker = "Марта",
                Text = "«Плавильня — за той дверью. Там два робота и рычаг. Рычаг отключает одного. Сундук со второй страницей — там же. Только не суйся к клапанам без меня, механик».",
                SceneBg = "tambur",
                Choices = new List<Choice>
                {
                    new Choice { Text = "Назад", NextNode = "start" }
                }
            };

            // Плавильня
            nodes["plavilnya"] = new StoryNode
            {
                Speaker = "Плавильня",
                Text = "Жарко. Два робота-молота на страже. В углу — рычаг. На стене — сундук.",
                SceneBg = "plavilnya",
                Choices = new List<Choice>
                {
                    new Choice { Text = "Дёрнуть рычаг (отключить одного робота)", NextNode = "plavilnya_lever",
                        Condition = s => !s.LeverUsed,
                        Effect = s => { s.LeverUsed = true; s.Robot1Dead = true; s.Log.Add("Рычаг дёрнут"); } },
                    new Choice { Text = "Атаковать робота", NextNode = "plavilnya_fight",
                        Condition = s => !s.Robot1Dead || !s.Robot2Dead },
                    new Choice { Text = "Открыть сундук", NextNode = "plavilnya_chest",
                        Condition = s => s.Robot1Dead && s.Robot2Dead && !s.ChestOpened },
                    new Choice { Text = "Идти в Органную", NextNode = "organnaya",
                        Condition = s => s.ChestOpened }
                }
            };

            nodes["plavilnya_lever"] = new StoryNode
            {
                Speaker = "Плавильня",
                Text = "Рычаг со скрежетом опускается. Один робот замирает, искры летят из его корпуса.",
                SceneBg = "plavilnya",
                Choices = new List<Choice>
                {
                    new Choice { Text = "Добить второго робота", NextNode = "plavilnya_fight" }
                }
            };

            nodes["plavilnya_fight"] = new StoryNode
            {
                Speaker = "Плавильня",
                Text = "Бой! Робот-молот замахивается. Ты можешь атаковать, блокировать или бежать.",
                SceneBg = "plavilnya",
                Choices = new List<Choice>
                {
                    new Choice { Text = "Атака", NextNode = "plavilnya_win",
                        Effect = s => { s.Robot2Dead = true; s.Hp -= 10; s.Log.Add("Робот повержен, −10 HP"); } },
                    new Choice { Text = "Блок", NextNode = "plavilnya_block",
                        Effect = s => { s.Hp -= 3; s.Log.Add("Блок, −3 HP"); } },
                    new Choice { Text = "Бегство", NextNode = "start",
                        Effect = s => s.Log.Add("Сбежал в Тамбур") }
                }
            };

            nodes["plavilnya_block"] = new StoryNode
            {
                Speaker = "Плавильня",
                Text = "Ты блокируешь удар. Робот шатается — хороший момент для атаки.",
                SceneBg = "plavilnya",
                Choices = new List<Choice>
                {
                    new Choice { Text = "Атака", NextNode = "plavilnya_win",
                        Effect = s => { s.Robot2Dead = true; s.Hp -= 5; s.Log.Add("Робот повержен"); } }
                }
            };

            nodes["plavilnya_win"] = new StoryNode
            {
                Speaker = "Плавильня",
                Text = "Роботы повержены. Теперь можно открыть сундук.",
                SceneBg = "plavilnya",
                Choices = new List<Choice>
                {
                    new Choice { Text = "Открыть сундук", NextNode = "plavilnya_chest" }
                }
            };

            nodes["plavilnya_chest"] = new StoryNode
            {
                Speaker = "Плавильня",
                Text = "В сундуке — вторая страница Псалтыря и гаечный ключ +1.",
                SceneBg = "plavilnya",
                Choices = new List<Choice>
                {
                    new Choice { Text = "Забрать и идти в Органную", NextNode = "organnaya",
                        Effect = s => { s.Page2 = true; s.HasWrench = true; s.ChestOpened = true; s.Log.Add("Вторая страница + ключ"); } }
                }
            };

            // Органная
            nodes["organnaya"] = new StoryNode
            {
                Speaker = "Органная",
                Text = "Круглая комната. В центре — Паровой Псалтырь на подставке, три пустых паза. За спиной — дверь к органу, запертая на паровой замок.",
                SceneBg = "organnaya",
                Choices = new List<Choice>
                {
                    new Choice { Text = "Вставить ключ в замок (мини-игра с клапанами)", NextNode = "valves",
                        Condition = s => !s.OrganLockOpened },
                    new Choice { Text = "Вставить две страницы в пазы", NextNode = "insert_pages",
                        Condition = s => s.Page2 && !s.BookComplete },
                    new Choice { Text = "Открыть сундук за органом", NextNode = "organ_chest",
                        Condition = s => s.Page2 && !s.Page3 },
                    new Choice { Text = "Крикнуть в трубу: «Марта! Мне нужна твоя помощь!»", NextNode = "call_martha",
                        Condition = s => s.BookComplete && !s.MarthaCame }
                }
            };

            nodes["valves"] = new StoryNode
            {
                Speaker = "Органная",
                Text = "Три клапана: левый, правый, оба. Подсказка: «Сначала левый, потом правый, потом оба». Какой нажимаешь первым?",
                SceneBg = "organnaya",
                Choices = new List<Choice>
                {
                    new Choice { Text = "Левый", NextNode = "valves_right" },
                    new Choice { Text = "Правый", NextNode = "valves_fail",
                        Effect = s => { s.Hp -= 10; s.Log.Add("Пар ударил, −10 HP"); } },
                    new Choice { Text = "Оба", NextNode = "valves_fail",
                        Effect = s => { s.Hp -= 10; s.Log.Add("Пар ударил, −10 HP"); } }
                }
            };

            nodes["valves_right"] = new StoryNode
            {
                Speaker = "Органная",
                Text = "Левый клапан сработал. Теперь — правый?",
                SceneBg = "organnaya",
                Choices = new List<Choice>
                {
                    new Choice { Text = "Правый", NextNode = "valves_both" },
                    new Choice { Text = "Оба", NextNode = "valves_fail",
                        Effect = s => { s.Hp -= 10; s.Log.Add("Пар ударил, −10 HP"); } }
                }
            };

            nodes["valves_both"] = new StoryNode
            {
                Speaker = "Органная",
                Text = "Правый клапан сработал. Осталось нажать оба.",
                SceneBg = "organnaya",
                Choices = new List<Choice>
                {
                    new Choice { Text = "Оба", NextNode = "valves_ok" }
                }
            };

            nodes["valves_ok"] = new StoryNode
            {
                Speaker = "Органная",
                Text = "Давление сброшено. Паровой замок открыт!",
                SceneBg = "organnaya",
                Choices = new List<Choice>
                {
                    new Choice { Text = "Назад", NextNode = "organnaya",
                        Effect = s => { s.OrganLockOpened = true; s.HasKey = true; s.Log.Add("Замок открыт"); } }
                }
            };

            nodes["valves_fail"] = new StoryNode
            {
                Speaker = "Органная",
                Text = "Струя пара бьёт в тебя! −10 HP. Попробуй снова.",
                SceneBg = "organnaya",
                Choices = new List<Choice>
                {
                    new Choice { Text = "Попробовать снова", NextNode = "valves" }
                }
            };

            nodes["insert_pages"] = new StoryNode
            {
                Speaker = "Органная",
                Text = "Ты вставляешь две страницы в пазы. Книга гудит, и сундук за органом щёлкает замком.",
                SceneBg = "organnaya",
                Choices = new List<Choice>
                {
                    new Choice { Text = "Открыть сундук", NextNode = "organ_chest" }
                }
            };

            nodes["organ_chest"] = new StoryNode
            {
                Speaker = "Органная",
                Text = "В сундуке — третья страница. Теперь книга полная.",
                SceneBg = "organnaya",
                Choices = new List<Choice>
                {
                    new Choice { Text = "Вставить третью страницу", NextNode = "book_complete",
                        Effect = s => { s.Page3 = true; s.BookComplete = true; s.Log.Add("Книга полная"); } }
                }
            };

            nodes["book_complete"] = new StoryNode
            {
                Speaker = "Органная",
                Text = "Книга полная. Но прочитать псалом нужно вслух. Ты не умеешь. В комнате — рычаг связи (паровая труба с переговорной трубкой).",
                SceneBg = "organnaya",
                Choices = new List<Choice>
                {
                    new Choice { Text = "Крикнуть в трубу: «Марта! Мне нужна твоя помощь!»", NextNode = "call_martha" }
                }
            };

            nodes["call_martha"] = new StoryNode
            {
                Speaker = "Органная",
                Text = "Ты кричишь в трубу. Ответ зависит от того, отдал ли ты книгу в Тамбуре.",
                SceneBg = "organnaya",
                Choices = new List<Choice>
                {
                    new Choice { Text = "Марта приходит (если отдал книгу)", NextNode = "final",
                        Condition = s => s.GaveBook,
                        Effect = s => { s.MarthaCame = true; s.Log.Add("Марта пришла"); } },
                    new Choice { Text = "Марта отказывается (если не отдал книгу)", NextNode = "martha_refuses",
                        Condition = s => !s.GaveBook }
                }
            };

            nodes["martha_refuses"] = new StoryNode
            {
                Speaker = "Марта (в трубе)",
                Text = "«Я же сказала: обиделась. Приходи в Тамбур, отдай книгу, тогда поговорим».",
                SceneBg = "organnaya",
                Choices = new List<Choice>
                {
                    new Choice { Text = "Вернуться в Тамбур и отдать книгу", NextNode = "martha_give_return" }
                }
            };

            nodes["martha_give_return"] = new StoryNode
            {
                Speaker = "Марта",
                Text = "Ты возвращаешься и отдаёшь книгу. Марта смягчается и идёт с тобой в Органную.",
                SceneBg = "tambur",
                Choices = new List<Choice>
                {
                    new Choice { Text = "Идти в Органную", NextNode = "final",
                        Effect = s => { s.GaveBook = true; s.MarthaCame = true; s.Log.Add("Марта согласилась"); } }
                }
            };

            nodes["final"] = new StoryNode
            {
                Speaker = "Финал",
                Text = "Марта читает псалом. Псалтырь запускается. Пар идёт по трубам. Город дышит. «Паровой Псалтырь» — конец первой главы.",
                SceneBg = "organnaya",
                Choices = new List<Choice>
                {
                    new Choice { Text = "В главное меню", NextNode = "__menu__" }
                }
            };
        }

        public StoryNode GetCurrentNode()
        {
            if (State.CurrentNode == "__menu__") State.CurrentNode = "start";
            return nodes[State.CurrentNode];
        }

        public void Choose(int index)
        {
            var node = GetCurrentNode();
            if (index < 0 || index >= node.Choices.Count) return;
            var ch = node.Choices[index];
            ch.Effect?.Invoke(State);
            State.CurrentNode = ch.NextNode;
        }
    }

    // ===== Сцена с картинками по имени =====
    public class SceneRenderer
    {
        private SpriteManager sprites;
        public SceneRenderer(SpriteManager sprites) { this.sprites = sprites; }

        public void Draw(Graphics g, string bg, Rectangle area)
        {
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;

            string bgName = "bg_" + bg;
            var bgBmp = sprites.Get(bgName);
            if (bgBmp != null)
            {
                g.DrawImage(bgBmp, area);
            }
            else
            {
                Color top, bottom;
                switch (bg)
                {
                    case "tambur": top = Color.FromArgb(50, 45, 35); bottom = Color.FromArgb(80, 70, 55); break;
                    case "plavilnya": top = Color.FromArgb(70, 25, 20); bottom = Color.FromArgb(130, 50, 30); break;
                    case "organnaya": top = Color.FromArgb(25, 25, 45); bottom = Color.FromArgb(55, 50, 85); break;
                    default: top = Color.FromArgb(30, 30, 40); bottom = Color.FromArgb(50, 50, 65); break;
                }
                using (var brush = new LinearGradientBrush(area, top, bottom, 90f))
                    g.FillRectangle(brush, area);
            }

            DrawSprite(g, "hero", area.X + area.Width / 2 - 48, area.Y + area.Height - 180, 96, 96);
            DrawSprite(g, "martha", area.X + 100, area.Y + area.Height - 180, 96, 96);
            DrawSprite(g, "book", area.X + area.Width - 160, area.Y + 80, 96, 96);

            if (bg == "plavilnya")
            {
                DrawSprite(g, "robot", area.X + 220, area.Y + area.Height - 200, 96, 96);
                DrawSprite(g, "robot", area.X + area.Width - 260, area.Y + area.Height - 200, 96, 96);
            }
        }

        private void DrawSprite(Graphics g, string name, float x, float y, int w, int h)
        {
            var bmp = sprites.Get(name);
            if (bmp != null)
                g.DrawImage(bmp, x, y, w, h);
            else
            {
                using (var b = new SolidBrush(Color.FromArgb(220, 200, 80)))
                    g.FillRectangle(b, x, y, w, h);
            }
        }
    }

    // ===== Форма =====
    public partial class Form1 : Form
    {
        private ICoreBridge core = new StubCore();
        private SpriteManager sprites = new SpriteManager();
        private SceneRenderer scene;

        public Form1()
        {
            InitializeComponent();
            scene = new SceneRenderer(sprites);
            RefreshUI();
            gameTimer.Start();
        }

        private void PlayButton_Click(object sender, EventArgs e)
        {
            menuPanel.Visible = false;
            settingsPanel.Visible = false;
            gamePanel.Visible = true;
            core.State.CurrentNode = "start";
            RefreshUI();
        }

        private void SettingsButton_Click(object sender, EventArgs e)
        {
            menuPanel.Visible = false;
            settingsPanel.Visible = true;
        }

        private void ExitButton_Click(object sender, EventArgs e) => Application.Exit();

        private void SettingsBackButton_Click(object sender, EventArgs e)
        {
            settingsPanel.Visible = false;
            menuPanel.Visible = true;
        }

        private void FullscreenCheck_CheckedChanged(object sender, EventArgs e)
        {
            this.FormBorderStyle = fullscreenCheck.Checked ? FormBorderStyle.None : FormBorderStyle.Sizable;
            this.WindowState = fullscreenCheck.Checked ? FormWindowState.Maximized : FormWindowState.Normal;
        }

        private void VolumeTrack_ValueChanged(object sender, EventArgs e)
        {
            volumeLabel.Text = $"Громкость: {volumeTrack.Value}%";
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            RefreshUI();
        }

        private void RefreshUI()
        {
            if (!gamePanel.Visible) return;

            var node = core.GetCurrentNode();
            var state = core.State;

            speakerLabel.Text = node.Speaker;
            textLabel.Text = node.Text;
            hudLabel.Text = $"HP {state.Hp}/{state.MaxHp}   Gold {state.Gold}";
            inventoryLabel.Text =
                $"Инвентарь: {(state.Page1 ? "Стр1 " : "")}{(state.Page2 ? "Стр2 " : "")}{(state.Page3 ? "Стр3 " : "")}" +
                $"{(state.HasKey ? "Ключ " : "")}{(state.HasWrench ? "Гаечный " : "")}";

            choicePanel.Controls.Clear();
            for (int i = 0; i < node.Choices.Count; i++)
            {
                var ch = node.Choices[i];
                if (ch.Condition != null && !ch.Condition(state)) continue;

                int idx = node.Choices.IndexOf(ch);
                var btn = new Button
                {
                    Text = ch.Text,
                    Size = new Size(460, 42),
                    Margin = new Padding(0, 0, 0, 6),
                    BackColor = Color.FromArgb(60, 60, 90),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 11),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                btn.Click += (s, e) => { core.Choose(idx); RefreshUI(); };
                choicePanel.Controls.Add(btn);
            }

            logLabel.Text = string.Join("\n", state.Log.GetRange(
                Math.Max(0, state.Log.Count - 5), Math.Min(5, state.Log.Count)));
            Invalidate();
        }

        private void ScenePanel_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;
            var node = core.GetCurrentNode();
            scene.Draw(g, node.SceneBg, scenePanel.ClientRectangle);
        }
    }
}