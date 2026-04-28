using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Reflection;
using System.Text;

namespace wpf
{

    class SezarMotoru
    {

        public static string Sifrele(string metin, int kaydirma)
        {
            string sonuc = "";

            foreach (char karakter in metin)
            {
                int harf = (int)karakter;


                int OffSet;
                if (char.IsUpper(karakter) == true)
                {
                    OffSet = 65;
                }
                else if (char.IsLower(karakter) == true)
                {
                    OffSet = 97;
                }
                else
                {
                    sonuc += karakter;
                    continue;
                }
                int sayi = ((harf - OffSet + kaydirma) % 26) + OffSet;
                char sifre = (char)sayi;
                sonuc += sifre;
            }

            return sonuc;
        }
    }

    class AntiSezarMotoru
    {

        public static string AntiSifrele(string metin, int kaydirma)
        {
            string sonuc = "";

            foreach (char karakter in metin)
            {
                int harf = (int)karakter;


                int OffSet;
                if (char.IsUpper(karakter) == true)
                {
                    OffSet = 65;
                }
                else if (char.IsLower(karakter) == true)
                {
                    OffSet = 97;
                }
                else
                {
                    sonuc += karakter;
                    continue;
                }
                int sayi = ((harf - OffSet - kaydirma + 26) % 26) + OffSet;
                char sifre = (char)sayi;
                sonuc += sifre;
            }

            return sonuc;
        }



    }
}
