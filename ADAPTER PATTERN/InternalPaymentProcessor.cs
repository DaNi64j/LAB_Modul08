using System;

namespace Lab_Modul08
{
    public class InternalPaymentProcessor : IPaymentProcessor
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Обработка платежа {amount} тг через внутреннюю систему");
        }

        public void RefundPayment(double amount)
        {
            Console.WriteLine($"Возврат {amount} тг через внутреннюю систему");
        }
    }
}