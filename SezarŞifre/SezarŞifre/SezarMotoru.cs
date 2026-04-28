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
                if (karakter >= 'A' && karakter <= 'Z')
                {
                    OffSet = 65;
                }
                else if (karakter >= 'a' && karakter <= 'z')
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
                if (karakter >= 'A' && karakter <= 'Z')
                {
                    OffSet = 65;
                }
                else if (karakter >= 'a' && karakter <= 'z')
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
