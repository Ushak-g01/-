namespace RpgVisual
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel menuPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Button playButton;
        private System.Windows.Forms.Button settingsButton;
        private System.Windows.Forms.Button exitButton;

        private System.Windows.Forms.Panel settingsPanel;
        private System.Windows.Forms.Label settingsTitle;
        private System.Windows.Forms.CheckBox fullscreenCheck;
        private System.Windows.Forms.TrackBar volumeTrack;
        private System.Windows.Forms.Label volumeLabel;
        private System.Windows.Forms.Button settingsBackButton;

        private System.Windows.Forms.Panel gamePanel;
        private System.Windows.Forms.Panel scenePanel;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.Label speakerLabel;
        private System.Windows.Forms.Label textLabel;
        private System.Windows.Forms.FlowLayoutPanel choicePanel;
        private System.Windows.Forms.Label logLabel;
        private System.Windows.Forms.Label inventoryLabel;
        private System.Windows.Forms.Label hudLabel;
        private System.Windows.Forms.Timer gameTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // ===== Меню =====
            this.menuPanel = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.playButton = new System.Windows.Forms.Button();
            this.settingsButton = new System.Windows.Forms.Button();
            this.exitButton = new System.Windows.Forms.Button();

            // ===== Настройки =====
            this.settingsPanel = new System.Windows.Forms.Panel();
            this.settingsTitle = new System.Windows.Forms.Label();
            this.fullscreenCheck = new System.Windows.Forms.CheckBox();
            this.volumeTrack = new System.Windows.Forms.TrackBar();
            this.volumeLabel = new System.Windows.Forms.Label();
            this.settingsBackButton = new System.Windows.Forms.Button();

            // ===== Игра =====
            this.gamePanel = new System.Windows.Forms.Panel();
            this.scenePanel = new System.Windows.Forms.Panel();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.speakerLabel = new System.Windows.Forms.Label();
            this.textLabel = new System.Windows.Forms.Label();
            this.choicePanel = new System.Windows.Forms.FlowLayoutPanel();
            this.logLabel = new System.Windows.Forms.Label();
            this.inventoryLabel = new System.Windows.Forms.Label();
            this.hudLabel = new System.Windows.Forms.Label();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);

            // ===== menuPanel =====
            this.menuPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.menuPanel.BackColor = System.Drawing.Color.FromArgb(18, 18, 28);

            this.titleLabel.AutoSize = false;
            this.titleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.titleLabel.Height = 140;
            this.titleLabel.Text = "ПАРОВОЙ ПСАЛТЫРЬ";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(255, 210, 120);

            this.playButton.Text = "Играть";
            this.playButton.Size = new System.Drawing.Size(280, 55);
            this.playButton.Location = new System.Drawing.Point(500, 280);
            this.playButton.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.playButton.BackColor = System.Drawing.Color.FromArgb(70, 70, 100);
            this.playButton.ForeColor = System.Drawing.Color.White;
            this.playButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.playButton.Click += new System.EventHandler(this.PlayButton_Click);

            this.settingsButton.Text = "Настройки";
            this.settingsButton.Size = new System.Drawing.Size(280, 55);
            this.settingsButton.Location = new System.Drawing.Point(500, 350);
            this.settingsButton.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.settingsButton.BackColor = System.Drawing.Color.FromArgb(70, 70, 100);
            this.settingsButton.ForeColor = System.Drawing.Color.White;
            this.settingsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.settingsButton.Click += new System.EventHandler(this.SettingsButton_Click);

            this.exitButton.Text = "Выход";
            this.exitButton.Size = new System.Drawing.Size(280, 55);
            this.exitButton.Location = new System.Drawing.Point(500, 420);
            this.exitButton.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.exitButton.BackColor = System.Drawing.Color.FromArgb(70, 70, 100);
            this.exitButton.ForeColor = System.Drawing.Color.White;
            this.exitButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.exitButton.Click += new System.EventHandler(this.ExitButton_Click);

            this.menuPanel.Controls.Add(this.titleLabel);
            this.menuPanel.Controls.Add(this.playButton);
            this.menuPanel.Controls.Add(this.settingsButton);
            this.menuPanel.Controls.Add(this.exitButton);

            // ===== settingsPanel =====
            this.settingsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsPanel.BackColor = System.Drawing.Color.FromArgb(18, 18, 28);
            this.settingsPanel.Visible = false;

            this.settingsTitle.Text = "НАСТРОЙКИ";
            this.settingsTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.settingsTitle.ForeColor = System.Drawing.Color.FromArgb(255, 210, 120);
            this.settingsTitle.AutoSize = true;
            this.settingsTitle.Location = new System.Drawing.Point(540, 80);

            this.fullscreenCheck.Text = "Полноэкранный режим";
            this.fullscreenCheck.ForeColor = System.Drawing.Color.White;
            this.fullscreenCheck.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.fullscreenCheck.Location = new System.Drawing.Point(450, 200);
            this.fullscreenCheck.AutoSize = true;
            this.fullscreenCheck.CheckedChanged += new System.EventHandler(this.FullscreenCheck_CheckedChanged);

            this.volumeLabel.Text = "Громкость: 50%";
            this.volumeLabel.ForeColor = System.Drawing.Color.White;
            this.volumeLabel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.volumeLabel.Location = new System.Drawing.Point(450, 250);
            this.volumeLabel.AutoSize = true;

            this.volumeTrack.Minimum = 0;
            this.volumeTrack.Maximum = 100;
            this.volumeTrack.Value = 50;
            this.volumeTrack.Location = new System.Drawing.Point(450, 280);
            this.volumeTrack.Width = 380;
            this.volumeTrack.ValueChanged += new System.EventHandler(this.VolumeTrack_ValueChanged);

            this.settingsBackButton.Text = "Назад";
            this.settingsBackButton.Size = new System.Drawing.Size(200, 50);
            this.settingsBackButton.Location = new System.Drawing.Point(540, 400);
            this.settingsBackButton.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.settingsBackButton.BackColor = System.Drawing.Color.FromArgb(70, 70, 100);
            this.settingsBackButton.ForeColor = System.Drawing.Color.White;
            this.settingsBackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.settingsBackButton.Click += new System.EventHandler(this.SettingsBackButton_Click);

            this.settingsPanel.Controls.Add(this.settingsTitle);
            this.settingsPanel.Controls.Add(this.fullscreenCheck);
            this.settingsPanel.Controls.Add(this.volumeLabel);
            this.settingsPanel.Controls.Add(this.volumeTrack);
            this.settingsPanel.Controls.Add(this.settingsBackButton);

            // ===== gamePanel =====
            this.gamePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gamePanel.Visible = false;

            this.scenePanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.scenePanel.Width = 760;
            this.scenePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.ScenePanel_Paint);

            this.rightPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightPanel.BackColor = System.Drawing.Color.FromArgb(25, 25, 35);

            this.hudLabel.AutoSize = false;
            this.hudLabel.Location = new System.Drawing.Point(20, 10);
            this.hudLabel.Size = new System.Drawing.Size(480, 24);
            this.hudLabel.ForeColor = System.Drawing.Color.FromArgb(255, 220, 140);
            this.hudLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.speakerLabel.AutoSize = true;
            this.speakerLabel.Location = new System.Drawing.Point(20, 40);
            this.speakerLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.speakerLabel.ForeColor = System.Drawing.Color.FromArgb(255, 220, 120);

            this.textLabel.Location = new System.Drawing.Point(20, 75);
            this.textLabel.Size = new System.Drawing.Size(470, 160);
            this.textLabel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.textLabel.ForeColor = System.Drawing.Color.White;

            this.choicePanel.Location = new System.Drawing.Point(20, 245);
            this.choicePanel.Size = new System.Drawing.Size(480, 280);
            this.choicePanel.AutoScroll = true;
            this.choicePanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.choicePanel.WrapContents = false;

            this.inventoryLabel.Location = new System.Drawing.Point(20, 530);
            this.inventoryLabel.Size = new System.Drawing.Size(480, 60);
            this.inventoryLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.inventoryLabel.ForeColor = System.Drawing.Color.FromArgb(180, 220, 255);

            this.logLabel.Location = new System.Drawing.Point(20, 595);
            this.logLabel.Size = new System.Drawing.Size(480, 100);
            this.logLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.logLabel.ForeColor = System.Drawing.Color.Gray;

            this.rightPanel.Controls.Add(this.hudLabel);
            this.rightPanel.Controls.Add(this.speakerLabel);
            this.rightPanel.Controls.Add(this.textLabel);
            this.rightPanel.Controls.Add(this.choicePanel);
            this.rightPanel.Controls.Add(this.inventoryLabel);
            this.rightPanel.Controls.Add(this.logLabel);

            this.gamePanel.Controls.Add(this.scenePanel);
            this.gamePanel.Controls.Add(this.rightPanel);

            // ===== Timer =====
            this.gameTimer.Interval = 30;
            this.gameTimer.Tick += new System.EventHandler(this.GameTimer_Tick);

            // ===== Form1 =====
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.menuPanel);
            this.Controls.Add(this.settingsPanel);
            this.Controls.Add(this.gamePanel);
            this.DoubleBuffered = true;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Паровой Псалтырь";
        }
    }
}