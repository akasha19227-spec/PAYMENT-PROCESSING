using System;
using System.Collections.Generic;
using System.Text;

namespace fsad
{
   class CreditCardPayment : IPayment
    {
        string customerName = "Akash";
        double amount = 2500;
        string cardNumber = "XXXX-XXXX-XXXX-1234";

        public void ProcessPayment()
        {
            Console.WriteLine("Credit Card Payment Processing...");
            Console.WriteLine("Customer Name : " + customerName);
            Console.WriteLine("Amount : ₹" + amount);
            Console.WriteLine("Card Number : " + cardNumber);
        }

        public void GenerateReceipt()
        {
            Console.WriteLine("Receipt: Credit Card Payment Successful.");
        }
    }
}
