namespace fsad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IPayment payment;

            payment = new CreditCardPayment();
            payment.ProcessPayment();
            payment.GenerateReceipt();
             
            Console.WriteLine();

            payment = new UPIPayment();
            payment.ProcessPayment();
            payment.GenerateReceipt();

            Console.WriteLine();

            payment = new NetBankingPayment();
            payment.ProcessPayment();
            payment.GenerateReceipt();

            Console.ReadLine();
        }
    }
}
