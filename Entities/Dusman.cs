using System;
using System.Drawing;

namespace KuleSavunmaOyunu.Entities
{
    public class Dusman
    {
        public int Can { get; set; }
        public int MaksimumCan { get; set; }
        public int Hiz { get; set; }
        public int Odul { get; set; }
        public Point Konum { get; set; }
        public int YolIndeksi { get; set; } // Current index in the path
        public bool OlduMu { get; private set; }

        public Dusman(int can, int hiz, int odul)
        {
            Can = can;
            MaksimumCan = can;
            Hiz = hiz;
            Odul = odul;
            YolIndeksi = 0;
            OlduMu = false;
        }

        public void HasarAl(int hasar)
        {
            Can -= hasar;
            if (Can <= 0)
            {
                Can = 0;
                OlduMu = true;
            }
        }

        public void HareketEt(Point[] yol)
        {
            if (YolIndeksi < yol.Length - 1)
            {
                // Simple movement logic: Move towards next point
                // For smoother movement, we might need vector math, but for now let's just snap or move linearly
                // This will be called by the timer
                
                Point hedef = yol[YolIndeksi + 1];
                int dx = hedef.X - Konum.X;
                int dy = hedef.Y - Konum.Y;
                
                double mesafe = Math.Sqrt(dx*dx + dy*dy);
                
                if (mesafe <= Hiz)
                {
                    Konum = hedef;
                    YolIndeksi++;
                }
                else
                {
                    // Normalize and move
                    double ratio = Hiz / mesafe;
                    Konum = new Point((int)(Konum.X + dx * ratio), (int)(Konum.Y + dy * ratio));
                }
            }
        }

        public double Mesafe(Point hedef)
        {
            return Math.Sqrt(Math.Pow(Konum.X - hedef.X, 2) + Math.Pow(Konum.Y - hedef.Y, 2));
        }

        public bool MenzildeMi(Point merkez, int menzil)
        {
            return Mesafe(merkez) <= menzil;
        }
    }
}
