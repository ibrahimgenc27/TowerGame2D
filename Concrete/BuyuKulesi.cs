using System;
using System.Collections.Generic;
using System.Linq;
using KuleSavunmaOyunu.Abstract;
using KuleSavunmaOyunu.Entities;
using KuleSavunmaOyunu.Helpers;

namespace KuleSavunmaOyunu.Concrete
{
    public class BuyuKulesi : Kule
    {
        public BuyuKulesi() : base(fiyat: 200, menzil: 120, hasar: 12, atisHizi: 1800)
        {
        }

        public override void Saldir()
        {
            // Logic: Attack nearest 5 enemies
            var hedefler = GameManager.Instance.Dusmanlar
                .Where(d => d.MenzildeMi(this.Konum, this.Menzil))
                .OrderBy(d => d.Mesafe(this.Konum))
                .Take(5)
                .ToList();

            if (hedefler.Count > 0)
            {
                foreach (var dusman in hedefler)
                {
                    dusman.HasarAl(this.Hasar);
                }
                this.SonAtisZamani = DateTime.Now;
                this.SonHedefKonum = hedefler[0].Konum; // Visual target
            }
        }
    }
}
