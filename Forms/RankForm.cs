using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using SnakeGame.Services;

namespace SnakeGame.Forms
{
    public partial class RankForm : Form
    {
        private ListView? listRank;
        private Button? btnBack;
        private Button? btnClose;
        private Label? lblTitle;

        // 鼠标拖动
        private Point dragOffset;
        private bool isDragging = false;

        // 粒子背景
        private readonly List<Particle> particles = new List<Particle>();
        private readonly System.Windows.Forms.Timer particleTimer = new System.Windows.Forms.Timer { Interval = 20 };

        public RankForm()
        {
            particleTimer.Tick += ParticleTimer_Tick;
            particleTimer.Start();

            this.MouseDown += RankForm_MouseDown;
            this.MouseMove += RankForm_MouseMove;
            this.MouseUp += RankForm_MouseUp;

            InitializeUI();
            LoadRankData();

            // 初始化粒子
            Random rand = new Random();
            for (int i = 0; i < 60; i++)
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

        private void InitializeUI()
        {
            Text = "Snake Pro - 排行榜";
            ClientSize = new Size(800, 620);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = Color.FromArgb(12, 12, 20);
            Font = new Font("微软雅黑", 11f);
            DoubleBuffered = true;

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
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);

            // 标题
            lblTitle = new Label
            {
                Text = "🏆 排行榜 TOP10",
                Font = new Font("Arial Black", 36, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 215, 0),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(800, 80),
                Location = new Point(0, 20)
            };
            this.Controls.Add(lblTitle);

            // ListView 排行榜
            listRank = new ListView
            {
                Size = new Size(720, 420),
                Location = new Point(40, 110),
                BackColor = Color.FromArgb(26, 26, 40),
                ForeColor = Color.WhiteSmoke,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("微软雅黑", 12),
                BorderStyle = BorderStyle.None
            };
            listRank.Columns.Add("排名", 100);
            listRank.Columns.Add("玩家名称", 300);
            listRank.Columns.Add("分数", 200);
            listRank.HeaderStyle = ColumnHeaderStyle.Nonclickable;

            // 设置表头颜色（通过 OwnerDraw 或默认样式）
            // 这里用默认样式，通过 BackColor 间接影响

            btnBack = new Button
            {
                Text = "返回主菜单",
                Size = new Size(260, 50),
                Location = new Point((ClientSize.Width - 260) / 2, 550),
                BackColor = Color.FromArgb(60, 60, 90),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("微软雅黑", 13)
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.MouseEnter += (s, e) => btnBack.BackColor = Color.FromArgb(80, 80, 120);
            btnBack.MouseLeave += (s, e) => btnBack.BackColor = Color.FromArgb(60, 60, 90);
            btnBack.Click += (s, e) => this.Close();

            Controls.Add(listRank);
            Controls.Add(btnBack);
        }

        private void LoadRankData()
        {
            if (listRank == null) return;
            listRank.Items.Clear();

            string[] data = ScoreService.QueryRankTop10();
            if (data == null || data.Length == 0)
            {
                ListViewItem empty = new ListViewItem(new[] { "-", "暂无游戏记录", "0" });
                empty.BackColor = Color.FromArgb(35, 35, 50);
                listRank.Items.Add(empty);
                return;
            }

            for (int i = 0; i < data.Length; i++)
            {
                string[] split = data[i].Split(" - ");
                if (split.Length != 2) continue;
                string name = split[0];
                string scoreStr = split[1].Replace("分", "");

                ListViewItem row = new ListViewItem(new[]
                {
                    (i + 1).ToString(),
                    name,
                    scoreStr
                });

                // 前三名高亮
                if (i == 0) row.ForeColor = Color.FromArgb(255, 215, 0);      // 金色
                else if (i == 1) row.ForeColor = Color.FromArgb(192, 192, 192); // 银色
                else if (i == 2) row.ForeColor = Color.FromArgb(205, 127, 50);  // 铜色
                else row.ForeColor = Color.WhiteSmoke;

                // 隔行变色
                if (i % 2 == 0)
                    row.BackColor = Color.FromArgb(30, 30, 45);
                else
                    row.BackColor = Color.FromArgb(24, 24, 38);

                listRank.Items.Add(row);
            }
        }

        // ========== 粒子动画 ==========
        private void ParticleTimer_Tick(object? sender, EventArgs e)
        {
            foreach (var p in particles)
                p.Update(this.ClientSize);
            this.Invalidate();
        }

        // ========== 圆角边框 + 粒子绘制 ==========
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            // 绘制粒子
            foreach (var p in particles)
            {
                using SolidBrush brush = new SolidBrush(p.Color);
                g.FillEllipse(brush, p.X, p.Y, p.Size, p.Size);
            }

            // 圆角窗口边框
            int winRadius = 16;
            Rectangle winRect = new Rectangle(0, 0, this.Width, this.Height);
            using (GraphicsPath winPath = new GraphicsPath())
            {
                winPath.AddArc(winRect.X, winRect.Y, winRadius, winRadius, 180, 90);
                winPath.AddArc(winRect.Right - winRadius, winRect.Y, winRadius, winRadius, 270, 90);
                winPath.AddArc(winRect.Right - winRadius, winRect.Bottom - winRadius, winRadius, winRadius, 0, 90);
                winPath.AddArc(winRect.X, winRect.Bottom - winRadius, winRadius, winRadius, 90, 90);
                winPath.CloseAllFigures();
                this.Region = new Region(winPath);

                using Pen winBorder = new Pen(Color.FromArgb(60, 60, 80), 1);
                g.DrawPath(winBorder, winPath);
            }
        }

        // ========== 鼠标拖动 ==========
        private void RankForm_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                dragOffset = new Point(-e.X, -e.Y);
                isDragging = true;
            }
        }

        private void RankForm_MouseMove(object? sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point pos = Control.MousePosition;
                pos.Offset(dragOffset.X, dragOffset.Y);
                this.Location = pos;
            }
        }

        private void RankForm_MouseUp(object? sender, MouseEventArgs e)
        {
            isDragging = false;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            particleTimer.Stop();
            particleTimer.Dispose();
            base.OnFormClosed(e);
        }
    }

    // ========== 粒子类（与 MainMenuForm 一致） ==========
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