using System;
using System.Collections.Generic;
using System.Text;

namespace fsad
{
     class UPIPayment : IPayment
    {
        string customerName = "Rahul";
        double amount = 1800;
        string upiId = "rahul@upi";

        public void ProcessPayment()
        {
            Console.WriteLine("UPI Payment Processing...");
            Console.WriteLine("Customer Name : " + customerName);
            Console.WriteLine("Amount : ₹" + amount);
            Console.WriteLine("UPI ID : " + upiId);
        }

        public void GenerateReceipt()
        {
            Console.WriteLine("Receipt: UPI Payment Successful.");
        }
    }
}
