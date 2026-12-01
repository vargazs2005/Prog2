using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Kedd14
{
    internal static class IntegerExtension
    {
        public static bool isPrim(this int szam)
        {
            if (szam<2)
                return false;
            
            for(int oszto = 2; oszto <= Math.Sqrt(szam); oszto++)
            {
                if (szam % oszto == 0)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
