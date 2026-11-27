using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_FlappyBird
{
    // ---------- OYUNCU (KUŞ) SINIFI ----------
    public class Bird
    {
        public const int X = 100;          // Kuş yatayda sabit
        public const int Size = 30;
        private const float Gravity = 0.6f;    // Yer çekimi
        private const float JumpPower = -9f;   // Zıplama gücü

        public float Y { get; set; }
        public float Velocity { get; set; }

        public Bird(float startY)
        {
            Y = startY;
            Velocity = 0;
        }

        public void Update()
        {
            Velocity += Gravity;
            Y += Velocity;
        }

        public void Jump()
        {
            Velocity = JumpPower;
        }

        public Rectangle Bounds
        {
            get { return new Rectangle(X, (int)Y, Size, Size); }
        }

        public void Draw(Graphics g)
        {
            g.FillEllipse(Brushes.Gold, Bounds);
            g.DrawEllipse(Pens.Black, Bounds);
            g.FillEllipse(Brushes.Black, X + 20, (int)Y + 7, 5, 5);   // göz
            g.FillRectangle(Brushes.OrangeRed, X + 27, (int)Y + 13, 8, 5); // gaga
        }
    }

    // ---------- ENGEL (BORU) SINIFI ----------
    public class Pipe
    {
        public const int Width = 60;
        public int X { get; set; }
        public int GapY { get; set; }        // Boşluğun üst kenarı
        public int GapHeight { get; set; }
        public bool Passed { get; set; }

        public Pipe(int x, int gapY, int gapHeight)
        {
            X = x;
            GapY = gapY;
            GapHeight = gapHeight;
            Passed = false;
        }

        public void Move(int speed)
        {
            X -= speed;
        }

        public Rectangle TopRect
        {
            get { return new Rectangle(X, 0, Width, GapY); }
        }

        public Rectangle BottomRect(int groundY)
        {
            int top = GapY + GapHeight;
            return new Rectangle(X, top, Width, groundY - top);
        }

        public void Draw(Graphics g, int groundY)
        {
            g.FillRectangle(Brushes.ForestGreen, TopRect);
            g.DrawRectangle(Pens.DarkGreen, TopRect);
            Rectangle b = BottomRect(groundY);
            g.FillRectangle(Brushes.ForestGreen, b);
            g.DrawRectangle(Pens.DarkGreen, b);
        }
    }

    // ---------- ANA FORM (OYUN YÖNETİMİ) ----------
    public partial class Form1 : Form
    {
        private const int GroundHeight = 60;
        private const int PipeSpacing = 220;
        private const int PipeCount = 3;

        private Bird bird;
        private List<Pipe> pipes;
        private System.Windows.Forms.Timer gameTimer;
        private Button btnRestart;
        private Random rnd = new Random();

        private int score;
        private int speed;
        private bool isGameOver;
        private bool isStarted;

        private int GroundY
        {
            get { return ClientSize.Height - GroundHeight; }
        }

        public Form1()
        {
            InitializeComponent();

            // Pencere ayarları
            Text = "YMH219 - Flappy Bird";
            ClientSize = new Size(480, 640);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;   // titremeyi önler
            KeyPreview = true;       // tuşları form yakalasın
            BackColor = Color.SkyBlue;

            // Yeni Oyun butonu
            btnRestart = new Button();
            btnRestart.Text = "Yeni Oyun (R)";
            btnRestart.Size = new Size(110, 30);
            btnRestart.Location = new Point(10, 10);
            btnRestart.TabStop = false;
            btnRestart.Click += (s, e) =>
            {
                NewGame();
                ActiveControl = null; // odağı forma geri ver (Space çalışsın)
            };
            Controls.Add(btnRestart);

            // Oyun döngüsü
            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 20; // ~50 FPS
            gameTimer.Tick += GameLoop;

            NewGame();
            gameTimer.Start();
        }

        private void NewGame()
        {
            bird = new Bird(ClientSize.Height / 2 - 50);
            pipes = new List<Pipe>();
            for (int i = 0; i < PipeCount; i++)
            {
                pipes.Add(CreatePipe(ClientSize.Width + 100 + i * PipeSpacing));
            }
            score = 0;
            speed = 4;
            isGameOver = false;
            isStarted = false;
            Invalidate();
        }

        private Pipe CreatePipe(int x)
        {
            int gapHeight = 160;
            int gapY = rnd.Next(60, GroundY - gapHeight - 60);
            return new Pipe(x, gapY, gapHeight);
        }

        private void GameLoop(object sender, EventArgs e)
        {
            if (!isStarted || isGameOver)
            {
                Invalidate();
                return;
            }

            bird.Update();

            foreach (Pipe p in pipes)
            {
                p.Move(speed);

                // Skor: boruyu geçtiyse
                if (!p.Passed && p.X + Pipe.Width < Bird.X)
                {
                    p.Passed = true;
                    score++;
                    // Her 5 skorda hız artsın
                    if (score % 5 == 0) speed++;
                }

                // Çarpışma: boru
                if (bird.Bounds.IntersectsWith(p.TopRect) ||
                    bird.Bounds.IntersectsWith(p.BottomRect(GroundY)))
                {
                    GameOver();
                }
            }

            // Ekran dışına çıkan boruyu yeniden konumlandır
            foreach (Pipe p in pipes)
            {
                if (p.X + Pipe.Width < 0)
                {
                    int maxX = 0;
                    foreach (Pipe q in pipes) if (q.X > maxX) maxX = q.X;
                    Pipe yeni = CreatePipe(maxX + PipeSpacing);
                    p.X = yeni.X;
                    p.GapY = yeni.GapY;
                    p.Passed = false;
                }
            }

            // Çarpışma: zemin veya tavan
            if (bird.Y + Bird.Size >= GroundY || bird.Y < 0)
            {
                GameOver();
            }

            Invalidate();
        }

        private void GameOver()
        {
            isGameOver = true;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
            {
                if (isGameOver) return;
                isStarted = true;
                bird.Jump();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.R)
            {
                NewGame();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            foreach (Pipe p in pipes) p.Draw(g, GroundY);

            // Zemin
            g.FillRectangle(Brushes.SandyBrown, 0, GroundY, ClientSize.Width, GroundHeight);
            g.DrawLine(Pens.SaddleBrown, 0, GroundY, ClientSize.Width, GroundY);

            bird.Draw(g);

            // Skor
            using (Font big = new Font("Arial", 28, FontStyle.Bold))
            {
                string s = score.ToString();
                SizeF size = g.MeasureString(s, big);
                g.DrawString(s, big, Brushes.White, (ClientSize.Width - size.Width) / 2, 50);
            }

            using (Font small = new Font("Arial", 11, FontStyle.Bold))
            {
                g.DrawString("Hız: " + speed, small, Brushes.Black, ClientSize.Width - 80, 15);
            }

            // Bilgi yazıları
            using (Font msg = new Font("Arial", 18, FontStyle.Bold))
            {
                if (!isStarted && !isGameOver)
                {
                    DrawCentered(g, "Başlamak için SPACE'e bas", msg, Brushes.Black, 300);
                }
                if (isGameOver)
                {
                    DrawCentered(g, "GAME OVER", new Font("Arial", 36, FontStyle.Bold), Brushes.Red, 230);
                    DrawCentered(g, "Skor: " + score, msg, Brushes.Black, 295);
                    DrawCentered(g, "Yeniden başlamak için R'ye bas", msg, Brushes.Black, 335);
                }
            }
        }

        private void DrawCentered(Graphics g, string text, Font font, Brush brush, int y)
        {
            SizeF size = g.MeasureString(text, font);
            g.DrawString(text, font, brush, (ClientSize.Width - size.Width) / 2, y);
        }
    }
}
