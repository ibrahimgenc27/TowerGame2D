using System;
using System.Drawing;
using System.Windows.Forms;
using KuleSavunmaOyunu.Interfaces;

namespace KuleSavunmaOyunu.Abstract
{
    // "Kule" abstract class definition (10 Points)
    // Implements ISaldirabilir and IYukseltilebilir interfaces
    public abstract class Kule : ISaldirabilir, IYukseltilebilir
    {
        // Encapsulation (5 Points): Private fields and Public properties
        private int _fiyat;
        private int _menzil;
        private int _hasar;
        private int _atisHizi; // Cooldown in milliseconds
        private int _seviye;
        private int _maksimumSeviye = 3;

        public int Fiyat
        {
            get { return _fiyat; }
            protected set { _fiyat = value; }
        }

        public int Menzil
        {
            get { return _menzil; }
            protected set { _menzil = value; }
        }

        public int Hasar
        {
            get { return _hasar; }
            protected set { _hasar = value; }
        }

        public int AtisHizi
        {
            get { return _atisHizi; }
            protected set { _atisHizi = value; }
        }

        // IYukseltilebilir implementation
        public int Seviye
        {
            get { return _seviye; }
            protected set { _seviye = value; }
        }

        public int YukseltmeMaliyeti
        {
            get { return Fiyat * Seviye; } // Her seviye daha pahalı
        }

        public bool YukseltmeYapilabilirMi
        {
            get { return Seviye < _maksimumSeviye; }
        }

        // Visual representation
        public Point Konum { get; set; }
        public Image Gorsel { get; set; }
        public DateTime SonAtisZamani { get; set; }
        public Point? SonHedefKonum { get; set; } // For visual effects

        public Kule(int fiyat, int menzil, int hasar, int atisHizi)
        {
            Fiyat = fiyat;
            Menzil = menzil;
            Hasar = hasar;
            AtisHizi = atisHizi;
            Seviye = 1;
            SonAtisZamani = DateTime.MinValue;
            SonHedefKonum = null;
        }

        // IYukseltilebilir - Yukselt metodu
        public virtual void Yukselt()
        {
            if (YukseltmeYapilabilirMi)
            {
                Seviye++;
                // Her seviyede %20 güçlenme
                Hasar = (int)(Hasar * 1.2);
                Menzil = (int)(Menzil * 1.1);
                AtisHizi = (int)(AtisHizi * 0.9); // Daha hızlı atış
            }
        }

        // Abstract method (10 Points)
        public abstract void Saldir();
    }
}

