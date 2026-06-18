using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SnakeGame;
using SnakeGame.AI;
using SnakeGame.Services;
using System.Media;

namespace SnakeGame.Forms
{
    public class GameForm : Form
    {
        private Snake snake;
        private Food food;
        private SoundPlayer eatSound;
        private SoundPlayer dieSound;
        private SoundPlayer gameBgmPlayer;
        private SoundPlayer clickPlayer;

        private List<Obstacle> obstacles = new List<Obstacle>();
        private readonly GameMode gameMode;
        private readonly SkinType useSkin;
        private bool _autoDemo;
        private AISnakeAgent? _aiAgent;
        private readonly string _playerName;

        private class StarParticle
        {
            public float X;
            public float Y;
            public float MoveX;
            public float MoveY;
            public int Size;
            public int Alpha;
            public int FadeStep;
        }
        private List<StarParticle> starField = new List<StarParticle>();
        private readonly Random rand = new Random();

        private System.Windows.Forms.Timer gameTimer;
        private int score = 0;
        private int level = 1;
        private int gridSize = 20;
        private int maxX, maxY;
        private bool paused = false;
        private bool gameOver = false;

        private Button? btnBackMenu;
        private Button? btnRestartGame;
        private Panel? gameOverPanel;
        private readonly PlayerConfig configInfo;

        public GameForm(PlayerConfig config)
        {
            InitializeComponent();
            gameBgmPlayer = new SoundPlayer("Resources/game_bgm.wav");
            gameBgmPlayer.Load();
            eatSound = new SoundPlayer("Resources/eat.wav");
            eatSound.Load();
            dieSound = new SoundPlayer("Resources/die.wav");
            dieSound.Load();
            clickPlayer = new SoundPlayer("Resources/click_sound.wav");
            clickPlayer.Load();

            gameBgmPlayer.PlayLooping();

            configInfo = config;
            useSkin = config.Skin;
            gameMode = config.GameMode;
            _autoDemo = config.AiMode;
            _playerName = config.PlayerName;
            int diff = config.Difficulty;

            DoubleBuffered = true;
            KeyPreview = true;

            maxX = ClientSize.Width / gridSize;
            maxY = ClientSize.Height / gridSize;

            snake = new Snake();
            food = new Food(maxX, maxY);
            food.Generate();

            SpawnDynamicStars(350);

            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = GetGameSpeed(diff);
            gameTimer.Tick += GameFrameUpdate;
            gameTimer.Start();

            KeyDown += GameKeyDown;
            FormClosed += (s, e) =>
            {
                gameTimer?.Stop();
                gameTimer?.Dispose();
                gameBgmPlayer?.Stop();
                gameBgmPlayer?.Dispose();
                eatSound?.Dispose();
                dieSound?.Dispose();
                clickPlayer?.Dispose();
            };

            BuildGameOverPanel();
        }

        private void InitializeComponent()
        {
            Text = "Snake Pro - Dynamic Star";
            ClientSize = new Size(900, 650);
            BackColor = Color.FromArgb(2, 2, 8);
        }

        private void SpawnDynamicStars(int count)
        {
            starField.Clear();
            for (int i = 0; i < count; i++)
            {
                int starSize = rand.Next(1, 5);
                starField.Add(new StarParticle
                {
                    X = rand.Next(ClientSize.Width),
                    Y = rand.Next(ClientSize.Height),
                    MoveX = (float)(rand.NextDouble() - 0.5) * 0.7f,
                    MoveY = (float)(rand.NextDouble() - 0.5) * 0.7f,
                    Size = starSize,
                    Alpha = rand.Next(70, 210),
                    FadeStep = rand.Next(2) == 0 ? 2 : -2
                });
            }
        }

        private void UpdateStarMotion()
        {
            foreach (var star in starField)
            {
                star.X += star.MoveX;
                star.Y += star.MoveY;
                if (star.X < 0) star.X = ClientSize.Width;
                if (star.X > ClientSize.Width) star.X = 0;
                if (star.Y < 0) star.Y = ClientSize.Height;
                if (star.Y > ClientSize.Height) star.Y = 0;

                star.Alpha += star.FadeStep;
                if (star.Alpha > 220) star.FadeStep = -2;
                if (star.Alpha < 60) star.FadeStep = 2;
            }
        }

        private void BuildGameOverPanel()
        {
            gameOverPanel = new Panel
            {
                Size = new Size(460, 260),
                BackColor = Color.FromArgb(30, 30, 50),
                Visible = false
            };
            gameOverPanel.Location = new Point(
                (ClientSize.Width - gameOverPanel.Width) / 2,
                (ClientSize.Height - gameOverPanel.Height) / 2
            );

            Label lblGameOver = new Label
            {
                Text = "GAME OVER",
                Font = new Font("Arial", 32, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 65, 65),
                Size = new Size(460, 60),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 20)
            };

            btnBackMenu = new Button
            {
                Text = "返回主菜单",
                Size = new Size(340, 50),
                Location = new Point(60, 90),
                BackColor = Color.FromArgb(55, 55, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("微软雅黑", 13)
            };
            btnBackMenu.FlatAppearance.BorderSize = 0;
            btnBackMenu.MouseEnter += (s, e) => btnBackMenu.BackColor = Color.FromArgb(75, 75, 105);
            btnBackMenu.MouseLeave += (s, e) => btnBackMenu.BackColor = Color.FromArgb(55, 55, 80);
            btnBackMenu.Click += BtnBackMenuClick;

            btnRestartGame = new Button
            {
                Text = "重新开局",
                Size = new Size(340, 50),
                Location = new Point(60, 160),
                BackColor = Color.FromArgb(225, 185, 0),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("微软雅黑", 13, FontStyle.Bold)
            };
            btnRestartGame.FlatAppearance.BorderSize = 0;
            btnRestartGame.MouseEnter += (s, e) => btnRestartGame.BackColor = Color.FromArgb(255, 215, 35);
            btnRestartGame.MouseLeave += (s, e) => btnRestartGame.BackColor = Color.FromArgb(225, 185, 0);
            btnRestartGame.Click += BtnRestartClick;

            gameOverPanel.Controls.AddRange(new Control[] { lblGameOver, btnBackMenu, btnRestartGame });
            Controls.Add(gameOverPanel);
            gameOverPanel.BringToFront();
        }

        private void BtnBackMenuClick(object? sender, EventArgs e)
        {
            try { clickPlayer.Play(); } catch { }
            gameBgmPlayer.Stop();
            gameTimer.Stop();
            Hide();
            MainMenuForm menu = new MainMenuForm();
            menu.Show();
            Close();
        }

        private void BtnRestartClick(object? sender, EventArgs e)
        {
            try { clickPlayer.Play(); } catch { }
            snake = new Snake();
            food = new Food(maxX, maxY);
            food.Generate();
            obstacles.Clear();
            score = 0;
            level = 1;
            paused = false;
            gameOver = false;
            _aiAgent = null;
            _autoDemo = false;

            gameTimer.Interval = GetGameSpeed(configInfo.Difficulty);
            gameTimer.Start();
            gameBgmPlayer.PlayLooping();
            if (gameOverPanel != null) gameOverPanel.Visible = false;
            Invalidate();
        }

        private Direction ReverseDir(Direction dir)
        {
            return dir switch
            {
                Direction.Up => Direction.Down,
                Direction.Down => Direction.Up,
                Direction.Left => Direction.Right,
                Direction.Right => Direction.Left,
                _ => dir
            };
        }

        private void GameFrameUpdate(object? sender, EventArgs e)
        {
            if (paused || gameOver) return;

            if (_autoDemo)
            {
                List<Point> obsPointList = new List<Point>();
                foreach (var o in obstacles) obsPointList.Add(o.Position);
                _aiAgent = new AISnakeAgent(maxX, maxY, obsPointList);
                Direction aiNext = _aiAgent.GetAutoNextDir(snake, food.Position);
                if (snake.Direction != ReverseDir(aiNext))
                    snake.Direction = aiNext;
            }

            snake.Move();
            CheckAllCollision();
            UpdateStarMotion();
            Invalidate();
        }

        private void CheckAllCollision()
        {
            Point head = snake.Body[0];
            if (head.X < 0 || head.Y < 0 || head.X >= maxX || head.Y >= maxY)
            {
                TriggerGameOver();
                return;
            }
            for (int i = 1; i < snake.Body.Count; i++)
            {
                if (snake.Body[i] == head)
                {
                    TriggerGameOver();
                    return;
                }
            }
            foreach (var obs in obstacles)
            {
                if (obs.Position == head)
                {
                    TriggerGameOver();
                    return;
                }
            }
            if (head == food.Position)
            {
                snake.Grow();
                score++;
                food.Generate();
                if (score % 5 == 0) LevelUp();
                try { eatSound.Play(); } catch { }
            }
        }

        private void LevelUp()
        {
            level++;
            gameTimer.Interval = Math.Max(60, gameTimer.Interval - 15);
            if (gameMode == GameMode.LevelChallenge)
            {
                Random obsRand = new Random();
                for (int i = 0; i < 6; i++)
                {
                    Point pos;
                    bool isSafe;
                    do
                    {
                        pos = new Point(obsRand.Next(0, maxX), obsRand.Next(0, maxY));
                        isSafe = true;
                        if (pos == snake.Body[0] || pos == food.Position)
                            isSafe = false;
                        foreach (var bodyPt in snake.Body)
                        {
                            if (bodyPt == pos)
                            {
                                isSafe = false;
                                break;
                            }
                        }
                    } while (!isSafe);
                    obstacles.Add(new Obstacle(pos));
                }
            }
        }

        private void TriggerGameOver()
        {
            gameOver = true;
            gameTimer.Stop();
            gameBgmPlayer.Stop();
            Invalidate();
            if (gameOverPanel != null) gameOverPanel.Visible = true;
            try { dieSound.Play(); } catch { }

            // TCP上传分数到本地服务
            ScoreService.UploadScore(_playerName, score);
        }

        private void GameKeyDown(object? sender, KeyEventArgs e)
        {
            if (gameOver) return;
            // 空格键：优先关闭AI自动模式，其次暂停游戏
            if (e.KeyCode == Keys.Space)
            {
                if (_autoDemo)
                {
                    // 一键关闭AI，切换手动操控
                    _autoDemo = false;
                    _aiAgent = null;
                    return;
                }
                paused = !paused;
                if (paused)
                    gameBgmPlayer.Stop();
                else
                    gameBgmPlayer.PlayLooping();
                return;
            }
            if (paused || _autoDemo) return;

            switch (e.KeyCode)
            {
                case Keys.W: if (snake.Direction != Direction.Down) snake.Direction = Direction.Up; break;
                case Keys.S: if (snake.Direction != Direction.Up) snake.Direction = Direction.Down; break;
                case Keys.A: if (snake.Direction != Direction.Right) snake.Direction = Direction.Left; break;
                case Keys.D: if (snake.Direction != Direction.Left) snake.Direction = Direction.Right; break;
            }
        }

        private int GetGameSpeed(int diff)
        {
            return diff switch
            {
                0 => 180,
                1 => 130,
                2 => 90,
                _ => 130
            };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            DrawNebulaBackground(g);
            DrawAllDynamicStars(g);
            DrawThinGrid(g);

            DrawSkinnedSnakeBigEyes(g);
            DrawFood(g);
            DrawObstacleBlocks(g);

            DrawScoreUI(g);
            if (paused && !gameOver) DrawPauseText(g);
        }

        private void DrawNebulaBackground(Graphics g)
        {
            using (LinearGradientBrush grad = new LinearGradientBrush(
                new Point(0, 0),
                new Point(0, ClientSize.Height),
                Color.FromArgb(7, 7, 22),
                Color.FromArgb(0, 0, 4)))
            {
                g.FillRectangle(grad, 0, 0, ClientSize.Width, ClientSize.Height);
            }
        }

        private void DrawAllDynamicStars(Graphics g)
        {
            foreach (var star in starField)
            {
                Color starCol = Color.FromArgb(star.Alpha, 230, 240, 255);
                using (SolidBrush brush = new SolidBrush(starCol))
                {
                    g.FillEllipse(brush, star.X, star.Y, star.Size, star.Size);
                }
            }
        }

        private void DrawThinGrid(Graphics g)
        {
            using (Pen gridPen = new Pen(Color.FromArgb(20, 20, 40)) { Width = 0.35f })
            {
                for (int x = 0; x < maxX; x++)
                    g.DrawLine(gridPen, x * gridSize, 0, x * gridSize, ClientSize.Height);
                for (int y = 0; y < maxY; y++)
                    g.DrawLine(gridPen, 0, y * gridSize, ClientSize.Width, y * gridSize);
            }
        }

        private void DrawSkinnedSnakeBigEyes(Graphics g)
        {
            List<Point> body = snake.Body;
            Color headMain, glowColor;

            switch (useSkin)
            {
                case SkinType.Fire:
                    headMain = Color.FromArgb(255, 40, 30);
                    glowColor = Color.FromArgb(100, 255, 120, 60);
                    break;
                case SkinType.Ice:
                    headMain = Color.FromArgb(30, 200, 255);
                    glowColor = Color.FromArgb(100, 120, 220, 255);
                    break;
                case SkinType.Neon:
                    headMain = Color.FromArgb(160, 40, 220);
                    glowColor = Color.FromArgb(100, 200, 100, 255);
                    break;
                default:
                    headMain = Color.Lime;
                    glowColor = Color.FromArgb(100, 255, 255, 100);
                    break;
            }

            for (int i = 0; i < body.Count; i++)
            {
                Point pos = body[i];
                Rectangle rect = new Rectangle(pos.X * gridSize, pos.Y * gridSize, gridSize - 1, gridSize - 1);

                if (i == 0)
                {
                    using (Pen glowPen = new Pen(glowColor, 3))
                    {
                        g.DrawRectangle(glowPen, rect.X - 1, rect.Y - 1, rect.Width + 2, rect.Height + 2);
                    }
                    using (SolidBrush headBrush = new SolidBrush(headMain))
                    {
                        g.FillRectangle(headBrush, rect);
                    }

                    Size eyeSize = new Size(6, 6);
                    SolidBrush eyeWhite = new SolidBrush(Color.White);
                    SolidBrush eyeBlack = new SolidBrush(Color.Black);
                    Point eye1, eye2;

                    switch (snake.Direction)
                    {
                        case Direction.Up:
                            eye1 = new Point(rect.X + 3, rect.Y + 2);
                            eye2 = new Point(rect.X + rect.Width - 9, rect.Y + 2);
                            break;
                        case Direction.Down:
                            eye1 = new Point(rect.X + 3, rect.Y + rect.Height - 8);
                            eye2 = new Point(rect.X + rect.Width - 9, rect.Y + rect.Height - 8);
                            break;
                        case Direction.Left:
                            eye1 = new Point(rect.X + 2, rect.Y + 3);
                            eye2 = new Point(rect.X + 2, rect.Y + rect.Height - 9);
                            break;
                        default:
                            eye1 = new Point(rect.X + rect.Width - 9, rect.Y + 3);
                            eye2 = new Point(rect.X + rect.Width - 9, rect.Y + rect.Height - 9);
                            break;
                    }

                    g.FillEllipse(eyeWhite, new Rectangle(eye1, eyeSize));
                    g.FillEllipse(eyeBlack, new Rectangle(eye1.X + 2, eye1.Y + 2, 2, 2));
                    g.FillEllipse(eyeWhite, new Rectangle(eye2, eyeSize));
                    g.FillEllipse(eyeBlack, new Rectangle(eye2.X + 2, eye2.Y + 2, 2, 2));

                    eyeWhite.Dispose();
                    eyeBlack.Dispose();
                }
                else
                {
                    float fadeRatio = 1 - (i / (float)body.Count);
                    Color bodyCol;
                    switch (useSkin)
                    {
                        case SkinType.Fire:
                            int redVal = (int)(30 + 200 * fadeRatio);
                            bodyCol = Color.FromArgb(redVal, 20, 10);
                            break;
                        case SkinType.Ice:
                            int blueVal = (int)(40 + 160 * fadeRatio);
                            bodyCol = Color.FromArgb(10, 80, blueVal);
                            break;
                        case SkinType.Neon:
                            int purpVal = (int)(40 + 140 * fadeRatio);
                            bodyCol = Color.FromArgb(60, 10, purpVal);
                            break;
                        default:
                            int greenVal = (int)(40 + 160 * fadeRatio);
                            bodyCol = Color.FromArgb(0, greenVal, 80);
                            break;
                    }
                    using (SolidBrush bodyBrush = new SolidBrush(bodyCol))
                    {
                        g.FillRectangle(bodyBrush, rect);
                    }
                }
            }
        }

        private void DrawFood(Graphics g)
        {
            int dotSize = gridSize - 4;
            Rectangle rect = new Rectangle(food.Position.X * gridSize + 2, food.Position.Y * gridSize + 2, dotSize, dotSize);
            using (SolidBrush foodBrush = new SolidBrush(Color.FromArgb(255, 50, 70)))
            {
                g.FillEllipse(foodBrush, rect);
            }
        }

        private void DrawObstacleBlocks(Graphics g)
        {
            using (SolidBrush obsBrush = new SolidBrush(Color.FromArgb(65, 65, 85)))
            {
                foreach (var obs in obstacles)
                {
                    g.FillRectangle(obsBrush, obs.Position.X * gridSize, obs.Position.Y * gridSize, gridSize, gridSize);
                }
            }
        }

        private void DrawScoreUI(Graphics g)
        {
            Font scoreFont = new Font("Consolas", 14, FontStyle.Bold);
            Font modeFont = new Font("微软雅黑", 13);
            Font tipFont = new Font("微软雅黑", 10);

            string scoreText = $"Score: {score}";
            string levelText = $"Level: {level}";
            string modeText = gameMode == GameMode.Endless ? "无尽模式" : "关卡挑战";
            string aiTip = _autoDemo ? "AI自动运行(按空格关闭)" : "手动操控 WASD";

            int leftMargin = 20;
            int topMargin = 20;
            g.DrawString(modeText, modeFont, Brushes.LightSkyBlue, leftMargin, topMargin);

            int rightMargin = 20;
            SizeF scoreSize = g.MeasureString(scoreText, scoreFont);
            SizeF levelSize = g.MeasureString(scoreText, scoreFont);

            g.DrawString(scoreText, scoreFont, Brushes.Yellow,
                this.ClientSize.Width - rightMargin - scoreSize.Width, topMargin);
            g.DrawString(levelText, scoreFont, Brushes.Yellow,
                this.ClientSize.Width - rightMargin - levelSize.Width, topMargin + 24);
            // AI状态提示文字
            g.DrawString(aiTip, tipFont, Brushes.LightGreen,
                this.ClientSize.Width - rightMargin - scoreSize.Width, topMargin + 50);

            scoreFont.Dispose();
            modeFont.Dispose();
            tipFont.Dispose();
        }

        private void DrawPauseText(Graphics g)
        {
            using (Font pauseFont = new Font("Arial", 30, FontStyle.Bold))
            {
                g.DrawString("PAUSED", pauseFont, Brushes.Yellow, ClientSize.Width / 2 - 80, ClientSize.Height / 2 - 30);
            }
        }
    }
}