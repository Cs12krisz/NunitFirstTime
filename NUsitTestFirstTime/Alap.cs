using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NUsitTestFirstTime
{
    public class Alap
    {
        public string NagyBetuveTegye(string szoveg, int index)
        {
            if (index >= szoveg.Length || index < 0)
            {
                throw new ArgumentOutOfRangeException();
            }
            else if (index == null)
            {
                throw new ArgumentNullException();
            }

                string ujSzoveg = "";
            for (int i = 0; i < szoveg.Length; i++)
            {

                if (i == index)
                {
                    string betu = szoveg[i].ToString().ToUpper();
                    ujSzoveg += betu;

                }
                else
                {
                    ujSzoveg += szoveg[i];
                }

            }
            return ujSzoveg;
        }
    }
}
