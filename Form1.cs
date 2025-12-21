using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Reflection;
using KuleSavunmaOyunu.Abstract;
using KuleSavunmaOyunu.Concrete;
using KuleSavunmaOyunu.Entities;
using KuleSavunmaOyunu.Helpers;
using Timer = System.Windows.Forms.Timer;

namespace KuleSavunmaOyunu
{
    public class Form1 : Form
    {
        // UI Controls
        private Panel topPanel;
        private Panel gamePanel;
        private Panel bottomPanel;
        
        private Label lblGold;
        private Label lblHealth;
        private Label lblWave;
        private Label lblScore;

        private Button btnOkKulesi;
        private Button btnTopKulesi;
        private Button btnBuyuKulesi;
        private Button btnLazerKulesi;

        // Game Loop
        private Timer gameTimer;
        private Timer spawnerTimer;

        // Selection
        private Kule secilenKule = null;
        private string secilenKuleTipi = "";
        private Kule hoveredKule = null; // Mouse ile üzerinde olunan kule

        private Image imgEnemy;
        private Image imgArrowTower;
        private Image imgCannonTower;
        private Image imgMagicTower;
        private Image imgLaserTower;
        private Image imgBackground;

        private int waveSpawned = 0;

        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 800);
            this.Text = "Kule Savunma Oyunu";
        }

        public Form1()
        {
            InitializeComponent();
            InitializeCustomUI();
            InitializeAssets();
            InitializeGame();
        }

        private void InitializeCustomUI()
        {
            this.Size = new Size(1000, 800);
            this.Text = "Kule Savunma Oyunu";
            this.DoubleBuffered = true;

            // Top Panel (Stats)
            topPanel = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(40, 40, 40) };
            lblGold = CreateLabel("Altın: 500", 20, 15, Color.Gold);
            lblHealth = CreateLabel("Can: 20", 200, 15, Color.Red);
            lblWave = CreateLabel("Dalga: 1", 400, 15, Color.LightBlue);
            lblScore = CreateLabel("Skor: 0", 600, 15, Color.White);
            topPanel.Controls.AddRange(new Control[] { lblGold, lblHealth, lblWave, lblScore });

            // Bottom Panel (Controls)
            bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 120, BackColor = Color.FromArgb(50, 50, 50) };
            
            // Tower Buttons
            btnOkKulesi = CreateTowerButton("Ok Kulesi\n100 Altın", "arrow_tower_icon_1763825034841.png", 20, 10);
            btnOkKulesi.Click += (s, e) => SelectTower("Ok");

            btnTopKulesi = CreateTowerButton("Top Kulesi\n250 Altın", "cannon_tower_icon_1763825474015.png", 140, 10);
            btnTopKulesi.Click += (s, e) => SelectTower("Top");

            btnBuyuKulesi = CreateTowerButton("Büyü Kulesi\n200 Altın", "magic_tower_icon_1763825064234.png", 260, 10);
            btnBuyuKulesi.Click += (s, e) => SelectTower("Buyu");

            btnLazerKulesi = CreateTowerButton("Lazer Kulesi\n350 Altın", "laser_tower_icon_1763825083148.png", 380, 10);
            btnLazerKulesi.Click += (s, e) => SelectTower("Lazer");

            bottomPanel.Controls.AddRange(new Control[] { btnOkKulesi, btnTopKulesi, btnBuyuKulesi, btnLazerKulesi });

            // Game Panel (Map)
            gamePanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(30, 30, 30) };
            gamePanel.Paint += GamePanel_Paint;
            gamePanel.MouseClick += GamePanel_MouseClick;
            gamePanel.MouseMove += GamePanel_MouseMove;
            typeof(Panel).GetProperty("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(gamePanel, true, null);

            this.Controls.Add(gamePanel);
            this.Controls.Add(bottomPanel);
            this.Controls.Add(topPanel);
        }

        private Label CreateLabel(string text, int x, int y, Color color)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                ForeColor = color,
                Font = new Font("Arial", 14, FontStyle.Bold),
                AutoSize = true
            };
        }

        private Button CreateTowerButton(string text, string imageName, int x, int y)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(110, 100),
                TextAlign = ContentAlignment.BottomCenter,
                TextImageRelation = TextImageRelation.ImageAboveText,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 8, FontStyle.Bold)
            };
            btn.FlatAppearance.BorderColor = Color.FromArgb(100, 100, 100);
            btn.FlatAppearance.BorderSize = 2;
            
            try
            {
                // Try multiple paths
                string[] possiblePaths = new string[]
                {
                    System.IO.Path.Combine(Application.StartupPath, "Assets", imageName),
                    System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", imageName),
                    System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "Assets", imageName)
                };

                foreach (var path in possiblePaths)
                {
                    if (System.IO.File.Exists(path))
                    {
                        Image img = Image.FromFile(path);
                        btn.Image = new Bitmap(img, new Size(50, 50));
                        break;
                    }
                }
            }
            catch { }

            return btn;
        }

        private Image LoadAssetImage(string imageName, Size size)
        {
            try
            {
                string[] possiblePaths = new string[]
                {
                    System.IO.Path.Combine(Application.StartupPath, "Assets", imageName),
                    System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", imageName),
                    System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "Assets", imageName)
                };

                foreach (var path in possiblePaths)
                {
                    if (System.IO.File.Exists(path))
                    {
                        Image img = Image.FromFile(path);
                        return new Bitmap(img, size);
                    }
                }
            }
            catch { }
            return null;
        }

        private Image LoadAssetImageRaw(string imageName)
        {
            try
            {
                string[] possiblePaths = new string[]
                {
                    System.IO.Path.Combine(Application.StartupPath, "Assets", imageName),
                    System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", imageName),
                    System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "Assets", imageName)
                };
                foreach (var path in possiblePaths)
                {
                    if (System.IO.File.Exists(path))
                    {
                        return Image.FromFile(path);
                    }
                }
            }
            catch { }
            return null;
        }

        private void InitializeAssets()
        {
            imgArrowTower = LoadAssetImage("arrow_tower_icon_1763825034841.png", new Size(56, 56));
            imgCannonTower = LoadAssetImage("cannon_tower_icon_1763825474015.png", new Size(56, 56));
            imgMagicTower = LoadAssetImage("magic_tower_icon_1763825064234.png", new Size(56, 56));
            imgLaserTower = LoadAssetImage("laser_tower_icon_1763825083148.png", new Size(56, 56));
            imgEnemy = LoadAssetImage("enemy_icon_1763825125545.png", new Size(42, 42));
            imgBackground = LoadAssetImageRaw("uploaded_image_0_1763824908205.png") ?? LoadAssetImageRaw("uploaded_image_1_1763824908205.png");
        }

        private void InitializeGame()
        {
            // Define Path (S-shape-ish)
            // Map size approx 1000x600 (considering panels)
            GameManager.Instance.Yol = new Point[]
            {
                new Point(0, 100),
                new Point(200, 100),
                new Point(200, 400),
                new Point(500, 400),
                new Point(500, 100),
                new Point(800, 100),
                new Point(800, 500),
                new Point(1000, 500)
            };

            gameTimer = new Timer { Interval = 50 }; // 20 FPS (smoother, less CPU)
            gameTimer.Tick += GameLoop;
            gameTimer.Start();

            spawnerTimer = new Timer { Interval = 2000 }; // Spawn every 2 seconds (faster!)
            spawnerTimer.Tick += SpawnerLoop;
            spawnerTimer.Start();
        }

        private void SelectTower(string type)
        {
            secilenKuleTipi = type;
            // Visual feedback for selection could be added here
        }

        private void GamePanel_MouseClick(object sender, MouseEventArgs e)
        {
            // Sağ tık ile kule yükseltme
            if (e.Button == MouseButtons.Right)
            {
                var tiklanankule = GameManager.Instance.Kuleler
                    .FirstOrDefault(k => Distance(k.Konum, e.Location) < 30);
                
                if (tiklanankule != null)
                {
                    if (!tiklanankule.YukseltmeYapilabilirMi)
                    {
                        MessageBox.Show($"Bu kule maksimum seviyede! (Seviye {tiklanankule.Seviye})");
                    }
                    else if (GameManager.Instance.KuleYukselt(tiklanankule))
                    {
                        MessageBox.Show($"Kule yükseltildi! Seviye: {tiklanankule.Seviye}\nHasar: {tiklanankule.Hasar}\nMenzil: {tiklanankule.Menzil}");
                        UpdateStats();
                    }
                    else
                    {
                        MessageBox.Show($"Yetersiz Altın! Yükseltme maliyeti: {tiklanankule.YukseltmeMaliyeti}");
                    }
                }
                return;
            }

            if (string.IsNullOrEmpty(secilenKuleTipi)) return;

            // Check if placement is valid (not on path, enough gold)
            // Simple path collision check
            bool onPath = IsNearPath(e.Location, 40);
            bool overlap = GameManager.Instance.Kuleler.Any(k => Distance(k.Konum, e.Location) < 50);
            if (onPath)
            {
                MessageBox.Show("Yol üzerinde kule yerleştiremezsiniz");
                return;
            }
            if (overlap)
            {
                MessageBox.Show("Kuleler üst üste konulamaz");
                return;
            }
            // A simple check: distance to any path segment
            // For better collision, we can use rectangles. For now, simple distance check to path lines.
            
            // Create tower instance
            Kule yeniKule = null;
            switch (secilenKuleTipi)
            {
                case "Ok": yeniKule = new OkKulesi(); break;
                case "Top": yeniKule = new TopKulesi(); break;
                case "Buyu": yeniKule = new BuyuKulesi(); break;
                case "Lazer": yeniKule = new LazerKulesi(); break;
            }

            if (yeniKule != null)
            {
                yeniKule.Konum = e.Location;
                if (GameManager.Instance.KuleSatinAl(yeniKule))
                {
                    UpdateStats();
                    secilenKuleTipi = ""; // Reset selection
                }
                else
                {
                    MessageBox.Show("Yetersiz Altın!");
                }
            }
        }

        private void GamePanel_MouseMove(object sender, MouseEventArgs e)
        {
            // Mouse altındaki kuleyi bul
            Kule yeniHover = GameManager.Instance.Kuleler
                .FirstOrDefault(k => Distance(k.Konum, e.Location) < 35);
            
            if (yeniHover != hoveredKule)
            {
                hoveredKule = yeniHover;
                gamePanel.Invalidate(); // Yeniden çiz
            }
        }

        private void SpawnerLoop(object sender, EventArgs e)
        {
            if (GameManager.Instance.OyunBitti) return;

            int waveLimit = 5 * GameManager.Instance.Dalga;

            if (waveSpawned < waveLimit)
            {
                var dusman = new Dusman(35 * GameManager.Instance.Dalga + 30, 4 + GameManager.Instance.Dalga, 10 * GameManager.Instance.Dalga);
                dusman.Konum = GameManager.Instance.Yol[0];
                GameManager.Instance.Dusmanlar.Add(dusman);
                waveSpawned++;
            }
            else
            {
                if (GameManager.Instance.Dusmanlar.Count == 0)
                {
                    GameManager.Instance.Dalga++;
                    waveSpawned = 0;
                    UpdateStats();
                }
            }
        }

        private void GameLoop(object sender, EventArgs e)
        {
            if (GameManager.Instance.OyunBitti)
            {
                gameTimer.Stop();
                spawnerTimer.Stop();
                MessageBox.Show("Oyun Bitti! Skor: " + GameManager.Instance.Skor);
                return;
            }

            // Move Enemies
            // We need to iterate backwards to safely remove items
            for (int i = GameManager.Instance.Dusmanlar.Count - 1; i >= 0; i--)
            {
                var dusman = GameManager.Instance.Dusmanlar[i];
                dusman.HareketEt(GameManager.Instance.Yol);

                // Check if reached end
                if (dusman.YolIndeksi >= GameManager.Instance.Yol.Length - 1)
                {
                    GameManager.Instance.DusmanKacti(dusman);
                    UpdateStats();
                }
            }

            // Towers Attack
            foreach (var kule in GameManager.Instance.Kuleler)
            {
                if ((DateTime.Now - kule.SonAtisZamani).TotalMilliseconds >= kule.AtisHizi)
                {
                    kule.Saldir();
                }
            }

            // Cleanup Dead Enemies
            for (int i = GameManager.Instance.Dusmanlar.Count - 1; i >= 0; i--)
            {
                if (GameManager.Instance.Dusmanlar[i].OlduMu)
                {
                    GameManager.Instance.DusmanOldur(GameManager.Instance.Dusmanlar[i]);
                    UpdateStats();
                }
            }

            gamePanel.Invalidate(); // Redraw
        }

        private void UpdateStats()
        {
            lblGold.Text = "Altın: " + GameManager.Instance.Altin;
            lblHealth.Text = "Can: " + GameManager.Instance.Can;
            lblWave.Text = "Dalga: " + GameManager.Instance.Dalga;
            lblScore.Text = "Skor: " + GameManager.Instance.Skor;
        }

        private void GamePanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;

            Rectangle bgRect = gamePanel.ClientRectangle;
            if (imgBackground != null)
            {
                g.DrawImage(imgBackground, bgRect);
            }
            using (System.Drawing.Drawing2D.LinearGradientBrush bgBrush =
                new System.Drawing.Drawing2D.LinearGradientBrush(bgRect, Color.FromArgb(32, 36, 40), Color.FromArgb(20, 22, 24), 90f))
            {
                g.FillRectangle(bgBrush, bgRect);
            }
            for (int x = 0; x < bgRect.Width; x += 40)
            {
                using (Pen p = new Pen(Color.FromArgb(14, 255, 255, 255), 1)) g.DrawLine(p, x, 0, x, bgRect.Height);
            }
            for (int y = 0; y < bgRect.Height; y += 40)
            {
                using (Pen p = new Pen(Color.FromArgb(14, 255, 255, 255), 1)) g.DrawLine(p, 0, y, bgRect.Width, y);
            }

            // Draw Path
            if (GameManager.Instance.Yol != null && GameManager.Instance.Yol.Length > 1)
            {
                using (Pen pathPen = new Pen(Color.FromArgb(60, 60, 60), 40))
                {
                    pathPen.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;
                    g.DrawLines(pathPen, GameManager.Instance.Yol);
                }
                using (Pen centerPen = new Pen(Color.FromArgb(80, 80, 80), 2))
                {
                    centerPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                    g.DrawLines(centerPen, GameManager.Instance.Yol);
                }

                // BAŞLANGIÇ ve BİTİŞ yazıları
                Point baslangic = GameManager.Instance.Yol[0];
                Point bitis = GameManager.Instance.Yol[GameManager.Instance.Yol.Length - 1];

                // Başlangıç yazısı (Yeşil, parlak)
                using (Font f = new Font("Arial", 14, FontStyle.Bold))
                {
                    // Glow efekti
                    using (Brush glowBrush = new SolidBrush(Color.FromArgb(100, 0, 255, 0)))
                    {
                        g.DrawString("BAŞLANGIÇ", f, glowBrush, baslangic.X - 42, baslangic.Y - 50);
                    }
                    using (Brush textBrush = new SolidBrush(Color.LimeGreen))
                    {
                        g.DrawString("BAŞLANGIÇ", f, textBrush, baslangic.X - 40, baslangic.Y - 48);
                    }
                    // Ok işareti
                    using (Pen arrowPen = new Pen(Color.LimeGreen, 3))
                    {
                        g.DrawLine(arrowPen, baslangic.X - 20, baslangic.Y - 20, baslangic.X + 10, baslangic.Y);
                        g.DrawLine(arrowPen, baslangic.X + 10, baslangic.Y, baslangic.X - 5, baslangic.Y + 5);
                    }
                }

                // Bitiş yazısı (Kırmızı, parlak)
                using (Font f = new Font("Arial", 14, FontStyle.Bold))
                {
                    // Glow efekti
                    using (Brush glowBrush = new SolidBrush(Color.FromArgb(100, 255, 0, 0)))
                    {
                        g.DrawString("BİTİŞ", f, glowBrush, bitis.X - 32, bitis.Y - 50);
                    }
                    using (Brush textBrush = new SolidBrush(Color.Red))
                    {
                        g.DrawString("BİTİŞ", f, textBrush, bitis.X - 30, bitis.Y - 48);
                    }
                    // Hedef işareti
                    using (Pen targetPen = new Pen(Color.Red, 2))
                    {
                        g.DrawEllipse(targetPen, bitis.X - 15, bitis.Y - 15, 30, 30);
                        g.DrawEllipse(targetPen, bitis.X - 8, bitis.Y - 8, 16, 16);
                        using (Brush centerBrush = new SolidBrush(Color.Red))
                        {
                            g.FillEllipse(centerBrush, bitis.X - 4, bitis.Y - 4, 8, 8);
                        }
                    }
                }
            }

            // Draw Towers
            foreach (var kule in GameManager.Instance.Kuleler)
            {
        // Menzili sadece mouse üzerindeyken göster
        bool showRange = (hoveredKule == kule);
        
        if (showRange)
        {
            Color rc = GetRangeColor(kule);
            using (Brush rangeBrush = new SolidBrush(Color.FromArgb(60, rc)))
            {
                g.FillEllipse(rangeBrush, kule.Konum.X - kule.Menzil, kule.Konum.Y - kule.Menzil, kule.Menzil * 2, kule.Menzil * 2);
            }
            using (Pen rangePen = new Pen(Color.FromArgb(160, rc), 2))
            {
                rangePen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                g.DrawEllipse(rangePen, kule.Konum.X - kule.Menzil, kule.Konum.Y - kule.Menzil, kule.Menzil * 2, kule.Menzil * 2);
            }
        }
        int towerSize = 56;
        Rectangle baseRect = new Rectangle(kule.Konum.X - towerSize/2, kule.Konum.Y - towerSize/2, towerSize, towerSize);
        Image towerImg = null;
        if (kule is OkKulesi) towerImg = imgArrowTower;
        else if (kule is TopKulesi) towerImg = imgCannonTower;
        else if (kule is BuyuKulesi) towerImg = imgMagicTower;
        else if (kule is LazerKulesi) towerImg = imgLaserTower;

        using (Brush shadowBrush = new SolidBrush(Color.FromArgb(80, 0, 0, 0)))
        {
            g.FillEllipse(shadowBrush, kule.Konum.X - towerSize/2 + 3, kule.Konum.Y + towerSize/2 - 5, towerSize, 10);
        }

        if (towerImg != null)
        {
            g.DrawImage(towerImg, baseRect);
            using (Pen outlinePen = new Pen(Color.White, 1))
            {
                g.DrawEllipse(outlinePen, baseRect);
            }
        }
        else
        {
            Color towerColor = Color.Gray;
            Color towerAccent = Color.White;
            if (kule is OkKulesi)
            {
                towerColor = Color.FromArgb(139, 90, 43);
                towerAccent = Color.FromArgb(205, 133, 63);
            }
            else if (kule is TopKulesi)
            {
                towerColor = Color.FromArgb(70, 70, 70);
                towerAccent = Color.FromArgb(120, 120, 120);
            }
            else if (kule is BuyuKulesi)
            {
                towerColor = Color.FromArgb(128, 0, 128);
                towerAccent = Color.FromArgb(218, 112, 214);
            }
            else if (kule is LazerKulesi)
            {
                towerColor = Color.FromArgb(0, 100, 200);
                towerAccent = Color.FromArgb(100, 180, 255);
            }
            using (System.Drawing.Drawing2D.LinearGradientBrush gradBrush =
                new System.Drawing.Drawing2D.LinearGradientBrush(baseRect, towerAccent, towerColor, 45f))
            {
                g.FillEllipse(gradBrush, baseRect);
            }
            Rectangle topRect = new Rectangle(kule.Konum.X - towerSize/3, kule.Konum.Y - towerSize/3, towerSize*2/3, towerSize*2/3);
            using (Brush b = new SolidBrush(towerAccent))
            {
                g.FillEllipse(b, topRect);
            }
            using (Pen outlinePen = new Pen(Color.White, 2))
            {
                g.DrawEllipse(outlinePen, baseRect);
            }
        }

                // Draw Projectile/Laser
                if (kule.SonHedefKonum.HasValue && (DateTime.Now - kule.SonAtisZamani).TotalMilliseconds < 150)
                {
                    var start = kule.Konum;
                    var end = kule.SonHedefKonum.Value;
                    if (kule is LazerKulesi)
                    {
                        using (Pen p1 = new Pen(Color.FromArgb(60, 0, 255, 255), 6)) g.DrawLine(p1, start, end);
                        using (Pen p2 = new Pen(Color.FromArgb(120, 0, 255, 255), 3)) g.DrawLine(p2, start, end);
                        using (Pen p3 = new Pen(Color.Cyan, 1)) g.DrawLine(p3, start, end);
                        using (Pen ring = new Pen(Color.FromArgb(120, 0, 255, 255), 2)) g.DrawEllipse(ring, end.X - 8, end.Y - 8, 16, 16);
                    }
                    else if (kule is BuyuKulesi)
                    {
                        using (Pen p = new Pen(Color.Purple, 2)) { p.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot; g.DrawLine(p, start, end); }
                        using (Pen glow1 = new Pen(Color.FromArgb(100, 218, 112, 214), 2)) g.DrawEllipse(glow1, end.X - 10, end.Y - 10, 20, 20);
                        using (Pen glow2 = new Pen(Color.FromArgb(60, 218, 112, 214), 4)) g.DrawEllipse(glow2, end.X - 14, end.Y - 14, 28, 28);
                    }
                    else if (kule is TopKulesi)
                    {
                        using (Pen p = new Pen(Color.Orange, 3)) { p.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash; g.DrawLine(p, start, end); }
                        using (Pen boom1 = new Pen(Color.FromArgb(160, 255, 165, 0), 3)) g.DrawEllipse(boom1, end.X - 12, end.Y - 12, 24, 24);
                        using (Pen boom2 = new Pen(Color.FromArgb(100, 255, 69, 0), 6)) g.DrawEllipse(boom2, end.X - 18, end.Y - 18, 36, 36);
                    }
                    else
                    {
                        using (Pen p = new Pen(Color.Yellow, 2)) g.DrawLine(p, start, end);
                        var dx = end.X - start.X; var dy = end.Y - start.Y; double len = Math.Sqrt(dx*dx + dy*dy); if (len > 0)
                        {
                            double ux = dx / len; double uy = dy / len; Point tip = end; Point left = new Point((int)(tip.X - ux*12 - uy*5), (int)(tip.Y - uy*12 + ux*5)); Point right = new Point((int)(tip.X - ux*12 + uy*5), (int)(tip.Y - uy*12 - ux*5));
                            using (Brush b = new SolidBrush(Color.Yellow)) { Point[] tri = new Point[] { tip, left, right }; g.FillPolygon(b, tri); }
                        }
                    }
                }
            // Seviye göstergesi - Yıldızlar
            using (Font starFont = new Font("Arial", 10, FontStyle.Bold))
            {
                string stars = new string('★', kule.Seviye);
                SizeF starSize = g.MeasureString(stars, starFont);
                float starX = kule.Konum.X - starSize.Width / 2;
                float starY = kule.Konum.Y + 28;
                
                // Yıldız gölgesi
                using (Brush shadowBrush = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
                {
                    g.DrawString(stars, starFont, shadowBrush, starX + 1, starY + 1);
                }
                // Yıldız rengi (seviyeye göre)
                Color starColor = kule.Seviye == 1 ? Color.Silver : 
                                  kule.Seviye == 2 ? Color.Gold : Color.Cyan;
                using (Brush starBrush = new SolidBrush(starColor))
                {
                    g.DrawString(stars, starFont, starBrush, starX, starY);
                }
            }
            }

            // Draw Enemies
    foreach (var dusman in GameManager.Instance.Dusmanlar)
    {
        int enemySize = 42;
        Rectangle enemyRect = new Rectangle(dusman.Konum.X - enemySize/2, dusman.Konum.Y - enemySize/2, enemySize, enemySize);
        using (Brush shadowBrush = new SolidBrush(Color.FromArgb(80, 0, 0, 0)))
        {
            g.FillEllipse(shadowBrush, dusman.Konum.X - enemySize/2 + 2, dusman.Konum.Y + enemySize/2 - 3, enemySize, 8);
        }
        if (imgEnemy != null)
        {
            g.DrawImage(imgEnemy, enemyRect);
            using (Pen outlinePen = new Pen(Color.FromArgb(100, 0, 0), 1)) g.DrawEllipse(outlinePen, enemyRect);
        }
        else
        {
            using (System.Drawing.Drawing2D.LinearGradientBrush gradBrush =
                new System.Drawing.Drawing2D.LinearGradientBrush(enemyRect, Color.FromArgb(255, 50, 50), Color.FromArgb(180, 0, 0), 135f))
            {
                g.FillEllipse(gradBrush, enemyRect);
            }
            using (Pen outlinePen = new Pen(Color.FromArgb(100, 0, 0), 2))
            {
                g.DrawEllipse(outlinePen, enemyRect);
            }
        }
        
        // Health Bar background
        int healthBarWidth = 40;
        int healthBarHeight = 6;
        Rectangle healthBg = new Rectangle(dusman.Konum.X - healthBarWidth/2, dusman.Konum.Y - enemySize/2 - 12, healthBarWidth, healthBarHeight);
        g.FillRectangle(Brushes.Black, healthBg);
        
        // Health Bar foreground
        float healthPct = (float)dusman.Can / dusman.MaksimumCan;
        Rectangle healthFg = new Rectangle(dusman.Konum.X - healthBarWidth/2, dusman.Konum.Y - enemySize/2 - 12, (int)(healthBarWidth * healthPct), healthBarHeight);
        
        Color healthColor = healthPct > 0.6f ? Color.LimeGreen : (healthPct > 0.3f ? Color.Orange : Color.Red);
        using (Brush healthBrush = new SolidBrush(healthColor))
        {
            g.FillRectangle(healthBrush, healthFg);
        }
        g.DrawRectangle(Pens.White, healthBg);
    }
    }

        private static double Distance(Point a, Point b)
        {
            int dx = a.X - b.X; int dy = a.Y - b.Y; return Math.Sqrt(dx * dx + dy * dy);
        }

        private bool IsNearPath(Point p, int thickness)
        {
            var yol = GameManager.Instance.Yol;
            if (yol == null || yol.Length < 2) return false;
            for (int i = 0; i < yol.Length - 1; i++)
            {
                if (DistancePointToSegment(p, yol[i], yol[i + 1]) <= thickness / 2 + 5)
                    return true;
            }
            return false;
        }

        private static double DistancePointToSegment(Point p, Point a, Point b)
        {
            double dx = b.X - a.X; double dy = b.Y - a.Y;
            if (dx == 0 && dy == 0) return Math.Sqrt(Math.Pow(p.X - a.X, 2) + Math.Pow(p.Y - a.Y, 2));
            double t = ((p.X - a.X) * dx + (p.Y - a.Y) * dy) / (dx * dx + dy * dy);
            if (t < 0) t = 0; else if (t > 1) t = 1;
            double px = a.X + t * dx; double py = a.Y + t * dy;
            double ddx = p.X - px; double ddy = p.Y - py;
            return Math.Sqrt(ddx * ddx + ddy * ddy);
        }

        private Color GetRangeColor(Kule k)
        {
            if (k is LazerKulesi) return Color.Cyan;
            if (k is BuyuKulesi) return Color.MediumPurple;
            if (k is TopKulesi) return Color.Orange;
            return Color.Yellow;
        }
}
}
