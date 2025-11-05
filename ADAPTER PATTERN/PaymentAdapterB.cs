using System;

namespace Lab_Modul08
{
    public class PaymentAdapterB : IPaymentProcessor
    {
        private ExternalPaymentSystemB externalSystemB;

        public PaymentAdapterB(ExternalPaymentSystemB externalSystemB)
        {
            this.externalSystemB = externalSystemB;
        }

        public void ProcessPayment(double amount)
        {
            externalSystemB.SendPayment(amount);
        }

        public void RefundPayment(double amount)
        {
            externalSystemB.ProcessRefund(amount);
        }
    }
}