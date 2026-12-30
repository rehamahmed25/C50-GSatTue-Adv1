using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_Adv1
{
    //Q4:
    //A method can be generic even if the class is not generic 

    internal class Swap
    {
        public static void Swaps<T>(ref T x, ref T y)
        {
            T temp = x;
            x = y;
            y = temp;
        }
    }
}
