using System;
using System.Collections.Generic;
using System.Linq;
using KuleSavunmaOyunu.Abstract;
using KuleSavunmaOyunu.Entities;
using KuleSavunmaOyunu.Helpers;

namespace KuleSavunmaOyunu.Concrete
{
    public class LazerKulesi : Kule
    {
        public LazerKulesi() : base(fiyat: 350, menzil: 200, hasar: 80, atisHizi: 500)
        {
        }

        public override void Saldir()
        {
            // Logic: High damage single target, very fast
            var enYakinDusman = GameManager.Instance.Dusmanlar
                .Where(d => d.MenzildeMi(this.Konum, this.Menzil))
                .OrderBy(d => d.Mesafe(this.Konum))
                .FirstOrDefault();

            if (enYakinDusman != null)
            {
                enYakinDusman.HasarAl(this.Hasar);
                this.SonAtisZamani = DateTime.Now;
                this.SonHedefKonum = enYakinDusman.Konum;
            }
        }
    }
}
