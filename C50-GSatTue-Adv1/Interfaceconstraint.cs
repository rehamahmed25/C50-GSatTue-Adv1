using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_Adv1
{
    //Q10:
    // constraint specifies that the generic type must implement a specific interface.
    internal class Interfaceconstraint<T>where T : IRepository<T>
    {

    }
}
