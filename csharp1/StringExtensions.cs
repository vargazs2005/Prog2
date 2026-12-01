using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Kedd14
{
    public static class StringExtensions
    {
        public static int SzavakSzama(this string s)
        {
            return s.Split(' ',StringSplitOptions.RemoveEmptyEntries).Length; // törli az üres stringeket a StringSplitOptions
        }

        public static string Monogram(this string teljesNev)
        {   //Nagy Kiss Ella
            string[] nevek = teljesNev.Split(' ');
            string eredmeny = "";

            foreach (string nev in nevek)
            {
                //eredmeny += nev[0] + "."; //nincs charAt, hanem indexet adunk meg. nev[2..6] -- másodiktól a hatodikig. nev[..9] elejétől a kilencedikig, nev[5..] ötödiktől a végéig.
                eredmeny += char.ToUpper(nev[0]) + ". ";    // ToUpper hogy biztos nagy legyen.
            }

            return eredmeny;
        }

        public static bool isPalindrom(this string szoveg)
        {
            string tiszta = "";
            foreach (char c in szoveg)
            {
                if (char.IsLetterOrDigit(c)) // Szóközök, whitespace karakterek törlése.
                {
                    tiszta += c;
                }
            }

            for (int i = 0; i < tiszta.Length / 2; i++)     // feléig megyünk
            {
                if (tiszta[i] != tiszta[tiszta.Length - 1 - i])  // i-edig elemtől a hosszának -1 -i eleméig.
                {
                    return false;
                }
            }
            return true;
        }

        public static string Levag(this string s, int maxHossz)
        {
            if(s.Length<=maxHossz)
                return s;   //Ha rövidebb vagy egyenlő, akkor visszaadjuk az eredeti stringet.

            return s[..(maxHossz-1)] + "...";   //maxHossz-1 karakterig megyünk, az index miatt -1.


        }
    }
}
