using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03
{
    internal class PriorityInternationalShipment : InternationalShipment
    {

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine(" sealed inherited report");
        }
    }
}
