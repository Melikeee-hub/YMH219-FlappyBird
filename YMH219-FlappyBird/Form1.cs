using System;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_FlappyBird
{
    // KUŞ SINIFI: kuşa ait her şey burada (konum, hız, zıplama, çizim)
    public class Bird
    {
        public const int X = 100;              // kuş yatayda hep aynı yerde
        public const int Size = 30;            // kuşun boyutu
        private const float Gravity = 0.6f;    // yer çekimi (her turda hızı artırır)
        private const float JumpPower = -9f;   // zıplama (eksi = yukarı)

        public float Y { get; set; }           // dikey konum
        public float Velocity { get; set; }    // dikey hız

        public Bird(float startY)
        {
            Y = startY;
            Velocity = 0;
        }

        // Her timer turunda çağrılır: yer çekimi hızı artırır, hız konumu değiştirir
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
            g.FillEllipse(Brushes.Black, X + 20, (int)Y + 7, 5, 5);        // göz
            g.FillRectangle(Brushes.OrangeRed, X + 27, (int)Y + 13, 8, 5); // gaga
        }
    }

    // ANA FORM
    public partial class Form1 : Form
    {
        private Bird bird;
        private System.Windows.Forms.Timer gameTimer;

        public Form1()
        {
            InitializeComponent();

            // Pencere ayarları
            Text = "YMH219 - Flappy Bird";
            ClientSize = new Size(480, 640);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;   // çizimde titremeyi önler
            KeyPreview = true;
            BackColor = Color.SkyBlue;

            // Kuşu oluştur
            bird = new Bird(ClientSize.Height / 2);

            // Oyun döngüsü: her 20 ms'de GameLoop çalışır
            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 20;
            gameTimer.Tick += GameLoop;
            gameTimer.Start();
        }

        private void GameLoop(object sender, EventArgs e)
        {
            bird.Update();

            // Şimdilik: kuş zemine veya tavana çarpınca durdur
            if (bird.Y + Bird.Size > ClientSize.Height)
            {
                bird.Y = ClientSize.Height - Bird.Size;
                bird.Velocity = 0;
            }
            if (bird.Y < 0)
            {
                bird.Y = 0;
                bird.Velocity = 0;
            }

            Invalidate();   // ekranı yeniden çiz (OnPaint çalışır)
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
            bird.Draw(e.Graphics);
        }
    }
}
