using System;
using System.Collections.Generic;
using System.Text;

namespace fsad
{
     interface IPayment
    {
        void ProcessPayment();
        void GenerateReceipt();
    }
}
