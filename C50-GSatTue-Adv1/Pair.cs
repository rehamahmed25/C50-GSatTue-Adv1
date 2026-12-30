using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_Adv1
{
    class Pair<TKey, TValue>
    {

        //Q3:
        //    Ageneric class can have more than one type parameter


        public TKey Key { get; set; }
        public TValue Value { get; set; }

          public Pair(TKey key, TValue value)
        {
           this.Key = key;
            this.Value = value;
        }



    }
}
