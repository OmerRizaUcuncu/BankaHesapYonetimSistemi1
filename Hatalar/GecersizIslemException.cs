using System;

namespace BankaHesapYonetimSistemi.Hatalar
{
    public class GecersizIslemException : Exception
    {
        public GecersizIslemException(string mesaj) : base(mesaj)
        {
        }
    }
}