using System;

namespace Lab_Modul08
{
    public class ExternalPaymentSystemA
    {
        public void MakePayment(double amount)
        {
            Console.WriteLine($"Оплата {amount} тг через внешнюю систему A");
        }

        public void MakeRefund(double amount)
        {
            Console.WriteLine($"Возврат {amount} тг через внешнюю систему A");
        }
    }
}