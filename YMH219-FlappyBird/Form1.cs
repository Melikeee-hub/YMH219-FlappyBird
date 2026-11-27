using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_FlappyBird
{
    // KUŞ SINIFI (1. adımdakiyle aynı)
    public class Bird
    {
        public const int X = 100;
        public const int Size = 30;
        private const float Gravity = 0.6f;
        private const float JumpPower = -9f;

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
            g.FillEllipse(Brushes.Black, X + 20, (int)Y + 7, 5, 5);
            g.FillRectangle(Brushes.OrangeRed, X + 27, (int)Y + 13, 8, 5);
        }
    }

    // YENİ: BORU SINIFI (üst boru + alt boru = bir engel)
    public class Pipe
    {
        public const int Width = 60;

        public int X { get; set; }            // borunun yatay konumu
        public int GapY { get; set; }         // boşluğun üst kenarı
        public int GapHeight { get; set; }    // boşluğun yüksekliği

        public Pipe(int x, int gapY, int gapHeight)
        {
            X = x;
            GapY = gapY;
            GapHeight = gapHeight;
        }

        // Boruyu sola kaydırır
        public void Move(int speed)
        {
            X -= speed;
        }

        // Üst boru dikdörtgeni (ekranın tepesinden boşluğa kadar)
        public Rectangle TopRect
        {
            get { return new Rectangle(X, 0, Width, GapY); }
        }

        // Alt boru dikdörtgeni (boşluğun altından zemine kadar)
        public Rectangle BottomRect(int groundY)
        {
            int top = GapY + GapHeight;
            return new Rectangle(X, top, Width, groundY - top);
        }

        public void Draw(Graphics g, int groundY)
        {
            Rectangle top = TopRect;
            Rectangle bottom = BottomRect(groundY);
            g.FillRectangle(Brushes.ForestGreen, top);
            g.DrawRectangle(Pens.DarkGreen, top);
            g.FillRectangle(Brushes.ForestGreen, bottom);
            g.DrawRectangle(Pens.DarkGreen, bottom);
        }
    }

    public partial class Form1 : Form
    {
        private const int GroundHeight = 60;   // zemin yüksekliği
        private const int PipeSpacing = 220;   // iki boru arası mesafe
        private const int PipeCount = 3;       // ekranda kaç boru olsun

        private Bird bird;
        private List<Pipe> pipes;
        private System.Windows.Forms.Timer gameTimer;
        private Random rnd = new Random();
        private int speed = 4;                 // boruların hızı

        // Zeminin başladığı yüksekliği hesaplar
        private int GroundY
        {
            get { return ClientSize.Height - GroundHeight; }
        }

        public Form1()
        {
            InitializeComponent();

            Text = "YMH219 - Flappy Bird";
            ClientSize = new Size(480, 640);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;
            KeyPreview = true;
            BackColor = Color.SkyBlue;

            bird = new Bird(ClientSize.Height / 2 - 50);

            // Boruları oluştur: her biri bir öncekinden PipeSpacing kadar sağda
            pipes = new List<Pipe>();
            for (int i = 0; i < PipeCount; i++)
            {
                pipes.Add(CreatePipe(ClientSize.Width + 100 + i * PipeSpacing));
            }

            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 20;
            gameTimer.Tick += GameLoop;
            gameTimer.Start();
        }

        // Rastgele boşluk konumlu yeni boru üretir
        private Pipe CreatePipe(int x)
        {
            int gapHeight = 160;
            int gapY = rnd.Next(60, GroundY - gapHeight - 60);
            return new Pipe(x, gapY, gapHeight);
        }

        private void GameLoop(object sender, EventArgs e)
        {
            bird.Update();

            // Boruları hareket ettir
            foreach (Pipe p in pipes)
            {
                p.Move(speed);
            }

            // Ekranın solundan tamamen çıkan boruyu en sağa taşı
            foreach (Pipe p in pipes)
            {
                if (p.X + Pipe.Width < 0)
                {
                    // En sağdaki borunun konumunu bul
                    int maxX = 0;
                    foreach (Pipe q in pipes)
                    {
                        if (q.X > maxX) maxX = q.X;
                    }

                    Pipe yeni = CreatePipe(maxX + PipeSpacing);
                    p.X = yeni.X;
                    p.GapY = yeni.GapY;   // yeni rastgele boşluk
                }
            }

            // Şimdilik: kuş zemine veya tavana çarpınca durur
            if (bird.Y + Bird.Size > GroundY)
            {
                bird.Y = GroundY - Bird.Size;
                bird.Velocity = 0;
            }
            if (bird.Y < 0)
            {
                bird.Y = 0;
                bird.Velocity = 0;
            }

            Invalidate();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
            {
                bird.Jump();
                e.Handled = true;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            // Önce borular
            foreach (Pipe p in pipes)
            {
                p.Draw(g, GroundY);
            }

            // Zemin
            g.FillRectangle(Brushes.SandyBrown, 0, GroundY, ClientSize.Width, GroundHeight);
            g.DrawLine(Pens.SaddleBrown, 0, GroundY, ClientSize.Width, GroundY);

            // En üstte kuş
            bird.Draw(g);
        }
    }
}
