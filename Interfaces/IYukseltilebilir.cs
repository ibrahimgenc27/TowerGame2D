using System;

namespace KuleSavunmaOyunu.Interfaces
{
    // "IYukseltilebilir" interface definition as per requirements (NDP - Interface)
    // Allows towers to be upgraded to increase their stats
    public interface IYukseltilebilir
    {
        int Seviye { get; }
        int YukseltmeMaliyeti { get; }
        bool YukseltmeYapilabilirMi { get; }
        void Yukselt();
    }
}
