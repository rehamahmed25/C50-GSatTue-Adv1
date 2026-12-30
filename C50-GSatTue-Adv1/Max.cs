using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_Adv1
{
    internal class Max<T> 
    {
      public static T FindMax<T>(ref T x , ref T y) where T : IComparable<T>
        {
            if (x.CompareTo(y) > 0)


                return x;
            else
                return y;
        }
    }
}
