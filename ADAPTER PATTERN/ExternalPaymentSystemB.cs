using System;

namespace Lab_Modul08
{
    public class ExternalPaymentSystemB
    {
        public void SendPayment(double amount)
        {
            Console.WriteLine($"Отправка платежа {amount} тг через внешнюю систему B");
        }

        public void ProcessRefund(double amount)
        {
            Console.WriteLine($"Обработка возврата {amount} тг через внешнюю систему B");
        }
    }
}