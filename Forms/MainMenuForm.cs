using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Media;
using System.Windows.Forms;
using SnakeGame.Services;

namespace SnakeGame
{
    public partial class MainMenuForm : Form
    {
        private RadioButton? radEndless;
        private RadioButton? radLevel;
        private Point dragOffset;
        private bool isDragging = false;

        private SoundPlayer menuBgmPlayer;
        private SoundPlayer clickPlayer;

        private readonly List<Particle> particles = new List<Particle>();
        private readonly System.Windows.Forms.Timer particleTimer = new System.Windows.Forms.Timer { Interval = 20 };

        private TextBox? txtName;
        private ComboBox? cmbDifficulty;
        private ComboBox? cmbSkin;
        private CheckBox? chkAI;
        private Button? btnStart;
        private Button? btnExit;
        private Button? btnRank;
        private Panel? card;
        private Button? btnClose;

        public MainMenuForm()
        {
            particleTimer.Tick += ParticleTimer_Tick;
            particleTimer.Start();

            this.MouseDown += Menu_MouseDown;
            this.MouseMove += Menu_MouseMove;
            this.MouseUp += Menu_MouseUp;

            menuBgmPlayer = new SoundPlayer("Resources/menu_bgm.wav");
            menuBgmPlayer.Load();
            clickPlayer = new SoundPlayer("Resources/click_sound.wav");
            clickPlayer.Load();
            menuBgmPlayer.PlayLooping();

            BuildCustomUI();
        }

        private void BuildCustomUI()
        {
            // ========== 窗口尺寸调整 ==========
            this.Text = "Snake Pro - Main Menu";
            this.ClientSize = new Size(1100, 860);  // ← 从780改为860
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(12, 12, 20);
            this.Font = new Font("微软雅黑", 11f);
            this.DoubleBuffered = true;

            // 右上角关闭按钮
            btnClose = new Button
            {
                Text = "×",
                Size = new Size(44, 44),
                Location = new Point(this.ClientSize.Width - 52, 12),
                BackColor = Color.FromArgb(30, 30, 45),
                ForeColor = Color.LightGray,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("微软雅黑", 16f)
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.MouseEnter += (s, e) => btnClose.BackColor = Color.FromArgb(220, 60, 60);
            btnClose.MouseLeave += (s, e) => btnClose.BackColor = Color.FromArgb(30, 30, 45);
            btnClose.Click += (s, e) =>
            {
                try { clickPlayer.Play(); } catch { }
                this.Close();
            };
            this.Controls.Add(btnClose);

            // ========== 卡片尺寸调整 ==========
            card = new Panel();
            card.Size = new Size(700, 680);  // ← 从600改为680
            card.BackColor = Color.FromArgb(26, 26, 40);
            card.Location = new Point(
                (this.ClientSize.Width - card.Width) / 2,
                (this.ClientSize.Height - card.Height) / 2
            );
            card.Paint += Card_Paint;
            this.Controls.Add(card);

            // SNAKE大标题
            Label title = new Label
            {
                Text = "SNAKE",
                Font = new Font("Arial Black", 58, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 215, 0),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(700, 120),
                Location = new Point(0, 5)
            };
            card.Controls.Add(title);

            int startY = 160;
            int labelX = 50;
            int inputX = 200;
            int inputWidth = 360;
            int lineGap = 62;

            // 玩家名称
            Label lblName = new Label
            {
                Text = "玩家名称",
                ForeColor = Color.LightGray,
                Location = new Point(labelX, startY),
                Size = new Size(130, 42),
                Font = new Font("微软雅黑", 12f),
                TextAlign = ContentAlignment.MiddleLeft
            };
            txtName = new TextBox
            {
                Location = new Point(inputX, startY),
                Width = inputWidth,
                Height = 42,
                BackColor = Color.FromArgb(42, 42, 58),
                ForeColor = Color.WhiteSmoke,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("微软雅黑", 12f)
            };

            // 游戏难度
            Label lblDiff = new Label
            {
                Text = "游戏难度",
                ForeColor = Color.LightGray,
                Location = new Point(labelX, startY + lineGap),
                Size = new Size(130, 42),
                Font = new Font("微软雅黑", 12f),
                TextAlign = ContentAlignment.MiddleLeft
            };
            cmbDifficulty = new ComboBox
            {
                Location = new Point(inputX, startY + lineGap),
                Width = inputWidth,
                Height = 42,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(42, 42, 58),
                ForeColor = Color.WhiteSmoke,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("微软雅黑", 12f)
            };
            cmbDifficulty.Items.AddRange(new string[] { "简单", "普通", "困难" });
            cmbDifficulty.SelectedIndex = 1;

            // 蛇皮肤
            Label lblSkin = new Label
            {
                Text = "蛇皮肤",
                ForeColor = Color.LightGray,
                Location = new Point(labelX, startY + lineGap * 2),
                Size = new Size(130, 42),
                Font = new Font("微软雅黑", 12f),
                TextAlign = ContentAlignment.MiddleLeft
            };
            cmbSkin = new ComboBox
            {
                Location = new Point(inputX, startY + lineGap * 2),
                Width = inputWidth,
                Height = 42,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(42, 42, 58),
                ForeColor = Color.WhiteSmoke,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("微软雅黑", 12f)
            };
            cmbSkin.Items.AddRange(new string[] { "Classic", "Fire", "Ice", "Neon" });
            cmbSkin.SelectedIndex = 0;

            // AI自动模式
            chkAI = new CheckBox
            {
                Text = "AI自动模式",
                ForeColor = Color.LightGray,
                Location = new Point(inputX, startY + lineGap * 3),
                Size = new Size(260, 42),
                Font = new Font("微软雅黑", 12f)
            };

            // 游戏模式单选
            Label lblMode = new Label
            {
                Text = "游戏模式",
                ForeColor = Color.LightGray,
                Location = new Point(labelX, startY + lineGap * 4),
                Size = new Size(130, 42),
                Font = new Font("微软雅黑", 12f),
                TextAlign = ContentAlignment.MiddleLeft
            };
            radEndless = new RadioButton
            {
                Text = "无尽模式",
                ForeColor = Color.LightGray,
                Location = new Point(inputX, startY + lineGap * 4),
                Size = new Size(160, 42),
                Font = new Font("微软雅黑", 12f),
                Checked = true
            };
            radLevel = new RadioButton
            {
                Text = "关卡挑战",
                ForeColor = Color.LightGray,
                Location = new Point(inputX + 170, startY + lineGap * 4),
                Size = new Size(160, 42),
                Font = new Font("微软雅黑", 12f)
            };

            // 按钮
            int btnTop = startY + lineGap * 4 + 65;
            int btnW = 380;
            int btnX = (card.Width - btnW) / 2;

            btnStart = new Button
            {
                Text = "开始游戏",
                Location = new Point(btnX, btnTop),
                Width = btnW,
                Height = 54,
                BackColor = Color.FromArgb(255, 200, 0),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("微软雅黑", 16f)
            };
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.MouseEnter += (s, e) => btnStart.BackColor = Color.FromArgb(255, 220, 60);
            btnStart.MouseLeave += (s, e) => btnStart.BackColor = Color.FromArgb(255, 200, 0);
            btnStart.Click += BtnStart_Click;

            btnRank = new Button
            {
                Text = "查看排行榜",
                Location = new Point(btnX, btnTop + 60),
                Width = btnW,
                Height = 48,
                BackColor = Color.FromArgb(45, 45, 65),
                ForeColor = Color.WhiteSmoke,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("微软雅黑", 16f)
            };
            btnRank.FlatAppearance.BorderSize = 0;
            btnRank.MouseEnter += (s, e) => btnRank.BackColor = Color.FromArgb(60, 60, 85);
            btnRank.MouseLeave += (s, e) => btnRank.BackColor = Color.FromArgb(45, 45, 65);
            btnRank.Click += BtnRank_Click;

            btnExit = new Button
            {
                Text = "退出游戏",
                Location = new Point(btnX, btnTop + 120),
                Width = btnW,
                Height = 48,
                BackColor = Color.FromArgb(55, 55, 70),
                ForeColor = Color.WhiteSmoke,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("微软雅黑", 16f)
            };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.MouseEnter += (s, e) => btnExit.BackColor = Color.FromArgb(70, 70, 90);
            btnExit.MouseLeave += (s, e) => btnExit.BackColor = Color.FromArgb(55, 55, 70);
            btnExit.Click += (s, e) =>
            {
                try { clickPlayer.Play(); } catch { }
                this.Close();
            };

            card.Controls.AddRange(new Control[]
            {
                lblName, txtName,
                lblDiff, cmbDifficulty,
                lblSkin, cmbSkin,
                chkAI,
                lblMode, radEndless, radLevel,
                btnStart, btnRank, btnExit
            });

            Random rand = new Random();
            for (int i = 0; i < 80; i++)
            {
                particles.Add(new Particle(
                    rand.Next(this.ClientSize.Width),
                    rand.Next(this.ClientSize.Height),
                    rand.Next(1, 3),
                    rand.Next(-2, 3),
                    rand.Next(-2, 3)
                ));
            }
        }

        private void ParticleTimer_Tick(object? sender, EventArgs e)
        {
            foreach (var p in particles)
                p.Update(this.ClientSize);
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            foreach (var p in particles)
            {
                using SolidBrush brush = new SolidBrush(p.Color);
                g.FillEllipse(brush, p.X, p.Y, p.Size, p.Size);
            }

            int winRadius = 16;
            Rectangle winRect = new Rectangle(0, 0, this.Width, this.Height);
            GraphicsPath winPath = new GraphicsPath();
            winPath.AddArc(winRect.X, winRect.Y, winRadius, winRadius, 180, 90);
            winPath.AddArc(winRect.Right - winRadius, winRect.Y, winRadius, winRadius, 270, 90);
            winPath.AddArc(winRect.Right - winRadius, winRect.Bottom - winRadius, winRadius, winRadius, 0, 90);
            winPath.AddArc(winRect.X, winRect.Bottom - winRadius, winRadius, winRadius, 90, 90);
            winPath.CloseAllFigures();
            this.Region = new Region(winPath);

            Pen winBorder = new Pen(Color.FromArgb(60, 60, 80), 1);
            g.DrawPath(winBorder, winPath);
            winBorder.Dispose();
            winPath.Dispose();
        }

        private void Card_Paint(object? sender, PaintEventArgs e)
        {
            if (card is null) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            int cardRadius = 14;
            Rectangle cardRect = new Rectangle(0, 0, card.Width, card.Height);
            GraphicsPath cardPath = new GraphicsPath();
            cardPath.AddArc(cardRect.X, cardRect.Y, cardRadius, cardRadius, 180, 90);
            cardPath.AddArc(cardRect.Right - cardRadius, cardRect.Y, cardRadius, cardRadius, 270, 90);
            cardPath.AddArc(cardRect.Right - cardRadius, cardRect.Bottom - cardRadius, cardRadius, cardRadius, 0, 90);
            cardPath.AddArc(cardRect.X, cardRect.Bottom - cardRadius, cardRadius, cardRadius, 90, 90);
            cardPath.CloseAllFigures();
            card.Region = new Region(cardPath);

            Pen cardBorder = new Pen(Color.FromArgb(80, 80, 100), 2);
            g.DrawPath(cardBorder, cardPath);
            cardBorder.Dispose();
            cardPath.Dispose();
        }

        private void Menu_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                dragOffset = new Point(-e.X, -e.Y);
                isDragging = true;
            }
        }
        private void Menu_MouseMove(object? sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point pos = Control.MousePosition;
                pos.Offset(dragOffset.X, dragOffset.Y);
                this.Location = pos;
            }
        }
        private void Menu_MouseUp(object? sender, MouseEventArgs e)
        {
            isDragging = false;
        }

        private void BtnRank_Click(object? sender, EventArgs e)
        {
            try { clickPlayer.Play(); } catch { }
            SnakeGame.Forms.RankForm rankWin = new SnakeGame.Forms.RankForm();
            rankWin.ShowDialog();
        }

        private void BtnStart_Click(object? sender, EventArgs e)
        {
            try { clickPlayer.Play(); } catch { }
            menuBgmPlayer.Stop();

            if (txtName is null || cmbDifficulty is null || cmbSkin is null || chkAI is null || radEndless is null || radLevel is null)
                return;

            GameMode selectMode = radEndless.Checked ? GameMode.Endless : GameMode.LevelChallenge;

            PlayerConfig config = new PlayerConfig
            {
                PlayerName = string.IsNullOrWhiteSpace(txtName.Text) ? "玩家" : txtName.Text,
                Difficulty = cmbDifficulty.SelectedIndex,
                Skin = (SkinType)cmbSkin.SelectedIndex,
                AiMode = chkAI.Checked,
                GameMode = selectMode
            };

            SnakeGame.Forms.GameForm game = new SnakeGame.Forms.GameForm(config);
            game.Show();
            this.Hide();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            menuBgmPlayer?.Stop();
            menuBgmPlayer?.Dispose();
            clickPlayer?.Dispose();
            particleTimer.Dispose();
            base.OnFormClosed(e);
        }
    }

    internal class Particle
    {
        public float X { get; set; }
        public float Y { get; set; }
        public int Size { get; }
        private float Vx { get; }
        private float Vy { get; }
        public Color Color { get; }

        public Particle(float x, float y, int size, float vx, float vy)
        {
            X = x;
            Y = y;
            Size = size;
            Vx = vx;
            Vy = vy;
            Random rand = new Random();
            int bright = rand.Next(180, 255);
            Color = rand.Next(3) == 0 ? Color.FromArgb(bright, bright, 120) : Color.FromArgb(bright, bright, bright);
        }

        public void Update(Size clientSize)
        {
            X += Vx;
            Y += Vy;
            if (X < 0 || X > clientSize.Width) X = clientSize.Width - X;
            if (Y < 0 || Y > clientSize.Height) Y = clientSize.Height - Y;
        }
    }
}