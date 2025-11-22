using System;
using System.Drawing;
using System.Windows.Forms;
using KuleSavunmaOyunu.Interfaces;

namespace KuleSavunmaOyunu.Abstract
{
    // "Kule" abstract class definition (10 Points)
    // Implements ISaldirabilir interface
    public abstract class Kule : ISaldirabilir
    {
        // Encapsulation (5 Points): Private fields and Public properties
        private int _fiyat;
        private int _menzil;
        private int _hasar;
        private int _atisHizi; // Cooldown in milliseconds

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
            SonAtisZamani = DateTime.MinValue;
            SonHedefKonum = null;
        }

        // Abstract method (10 Points)
        public abstract void Saldir();
    }
}
