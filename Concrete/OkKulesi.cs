using System;
using System.Collections.Generic;
using System.Linq;
using KuleSavunmaOyunu.Abstract;
using KuleSavunmaOyunu.Entities;
using KuleSavunmaOyunu.Helpers;

namespace KuleSavunmaOyunu.Concrete
{
    // Inheritance (10 Points)
    public class OkKulesi : Kule
    {
        public OkKulesi() : base(fiyat: 100, menzil: 150, hasar: 10, atisHizi: 1000)
        {
            // Image assignment will be handled in the UI layer or constructor with path
        }

        // Polymorphism (10 Points): Override Saldir method
        public override void Saldir()
        {
            // Logic: Attack the nearest enemy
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
