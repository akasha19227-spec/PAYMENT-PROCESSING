using System;
using System.Collections.Generic;
using System.Text;

namespace fsad
{
     class NetBankingPayment : IPayment
    {
        string customerName = "Priya";
        double amount = 3200;
        string bankName = "State Bank";

        public void ProcessPayment()
        {
            Console.WriteLine("Net Banking Payment Processing...");
            Console.WriteLine("Customer Name : " + customerName);
            Console.WriteLine("Amount : ₹" + amount);
            Console.WriteLine("Bank Name : " + bankName);
        }

        public void GenerateReceipt()
        {
            Console.WriteLine("Receipt: Net Banking Payment Successful.");
        }
    }
}
