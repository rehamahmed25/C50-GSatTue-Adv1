using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_Adv1
{
    internal class Container<T>
    {
        private T item;
        public void add(T item)
        {
            this.item = item;
        }
        public  T get()
        {
            return item;
         }
    }
}
