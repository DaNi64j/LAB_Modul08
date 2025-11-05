using System;

namespace Lab_Modul08
{
    public class PaymentAdapterA : IPaymentProcessor
    {
        private ExternalPaymentSystemA externalSystemA;

        public PaymentAdapterA(ExternalPaymentSystemA externalSystemA)
        {
            this.externalSystemA = externalSystemA;
        }

        public void ProcessPayment(double amount)
        {
            externalSystemA.MakePayment(amount);
        }

        public void RefundPayment(double amount)
        {
            externalSystemA.MakeRefund(amount);
        }
    }
}