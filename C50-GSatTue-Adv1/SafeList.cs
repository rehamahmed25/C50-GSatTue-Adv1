using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_Adv1
{
    internal class SafeList<T>
    {
          List<T> item = new List<T>();

        public T get(int index)
        {
            if (index < 0 || index >= item.Count)
                return default;
        }
       
    }
}
