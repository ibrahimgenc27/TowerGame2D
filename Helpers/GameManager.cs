using System;
using System.Collections.Generic;
using System.Drawing;
using KuleSavunmaOyunu.Abstract;
using KuleSavunmaOyunu.Entities;

namespace KuleSavunmaOyunu.Helpers
{
    public class GameManager
    {
        private static GameManager _instance;
        public static GameManager Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new GameManager();
                return _instance;
            }
        }

        public int Altin { get; set; }
        public int Can { get; set; }
        public int Dalga { get; set; }
        public int Skor { get; set; }
        public bool OyunBitti { get; set; }

        public List<Dusman> Dusmanlar { get; set; }
        public List<Kule> Kuleler { get; set; }
        public Point[] Yol { get; set; } // Path coordinates

        private GameManager()
        {
            Reset();
        }

        public void Reset()
        {
            Altin = 500; // Starting gold
            Can = 20;    // Starting health
            Dalga = 1;
            Skor = 0;
            OyunBitti = false;
            Dusmanlar = new List<Dusman>();
            Kuleler = new List<Kule>();
            // Path will be defined in Form1 or here
        }

        public void DusmanOldur(Dusman dusman)
        {
            Altin += dusman.Odul;
            Skor += dusman.Odul; // Score logic
            Dusmanlar.Remove(dusman);
        }

        public void DusmanKacti(Dusman dusman)
        {
            Can -= 1; // Or damage based on enemy type
            if (Can <= 0)
            {
                Can = 0;
                OyunBitti = true;
            }
            Dusmanlar.Remove(dusman);
        }

        public bool KuleSatinAl(Kule kule)
        {
            if (Altin >= kule.Fiyat)
            {
                Altin -= kule.Fiyat;
                Kuleler.Add(kule);
                return true;
            }
            return false;
        }

        public bool KuleYukselt(Kule kule)
        {
            if (kule.YukseltmeYapilabilirMi && Altin >= kule.YukseltmeMaliyeti)
            {
                Altin -= kule.YukseltmeMaliyeti;
                kule.Yukselt();
                return true;
            }
            return false;
        }
    }
}
