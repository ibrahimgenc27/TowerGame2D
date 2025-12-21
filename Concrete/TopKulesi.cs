using System;
using System.Collections.Generic;
using System.Linq;
using KuleSavunmaOyunu.Abstract;
using KuleSavunmaOyunu.Entities;
using KuleSavunmaOyunu.Helpers;

namespace KuleSavunmaOyunu.Concrete
{
    public class TopKulesi : Kule
    {
        public TopKulesi() : base(fiyat: 250, menzil: 110, hasar: 25, atisHizi: 3500)
        {
        }

        public override void Saldir()
        {
            // Logic: Attack all enemies in range (Splash Damage)
            var menzildekiDusmanlar = GameManager.Instance.Dusmanlar
                .Where(d => d.MenzildeMi(this.Konum, this.Menzil))
                .ToList();

            if (menzildekiDusmanlar.Count > 0)
            {
                foreach (var dusman in menzildekiDusmanlar)
                {
                    dusman.HasarAl(this.Hasar);
                }
                this.SonAtisZamani = DateTime.Now;
                this.SonHedefKonum = menzildekiDusmanlar[0].Konum; // Visual target
            }
        }
    }
}
