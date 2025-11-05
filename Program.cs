using System;

namespace Lab_Modul08
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\nВЫБЕРИТЕ ЗАДАНИЕ:");
                Console.WriteLine("1. Decorator (Кафе)");
                Console.WriteLine("2. Adapter (Платежи)");
                Console.WriteLine("0. Выход");
                Console.Write("\nВаш выбор: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        TestLabDecorator();
                        break;
                    case "2":
                        TestLabAdapter();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор");
                        break;
                }
            }
        }

        static void TestLabDecorator()
        {
            Console.WriteLine("\n=== DECORATOR (КАФЕ) ===");

            IBeverage beverage = new Coffee();
            Console.WriteLine($"{beverage.GetDescription()} : {beverage.GetCost()} тг");

            beverage = new MilkDecorator(beverage);
            Console.WriteLine($"{beverage.GetDescription()} : {beverage.GetCost()} тг");

            beverage = new SugarDecorator(beverage);
            Console.WriteLine($"{beverage.GetDescription()} : {beverage.GetCost()} тг");

            beverage = new ChocolateDecorator(beverage);
            Console.WriteLine($"{beverage.GetDescription()} : {beverage.GetCost()} тг");

            Console.WriteLine("\nЧай с ванилью и корицей:");
            IBeverage tea = new Tea();
            tea = new VanillaDecorator(tea);
            tea = new CinnamonDecorator(tea);
            Console.WriteLine($"{tea.GetDescription()} : {tea.GetCost()} тг");

            Console.WriteLine("\nПремиум кофе:");
            IBeverage premium = new Coffee();
            premium = new MilkDecorator(premium);
            premium = new SugarDecorator(premium);
            premium = new ChocolateDecorator(premium);
            premium = new VanillaDecorator(premium);
            premium = new CinnamonDecorator(premium);
            Console.WriteLine($"{premium.GetDescription()} : {premium.GetCost()} тг");

            Console.WriteLine("\nНажмите Enter...");
            Console.ReadLine();
        }

        static void TestLabAdapter()
        {
            Console.WriteLine("\n=== ADAPTER (ПЛАТЕЖИ) ===");

            double amount = 1000.0;

            Console.WriteLine("\n--- Внутренняя платежная система ---");
            IPaymentProcessor internalProcessor = new InternalPaymentProcessor();
            internalProcessor.ProcessPayment(amount);
            internalProcessor.RefundPayment(amount / 2);

            Console.WriteLine("\n--- Внешняя платежная система A ---");
            ExternalPaymentSystemA externalSystemA = new ExternalPaymentSystemA();
            IPaymentProcessor adapterA = new PaymentAdapterA(externalSystemA);
            adapterA.ProcessPayment(amount);
            adapterA.RefundPayment(amount / 2);

            Console.WriteLine("\n--- Внешняя платежная система B ---");
            ExternalPaymentSystemB externalSystemB = new ExternalPaymentSystemB();
            IPaymentProcessor adapterB = new PaymentAdapterB(externalSystemB);
            adapterB.ProcessPayment(amount);
            adapterB.RefundPayment(amount / 2);

            Console.WriteLine("\n--- Выбор системы по региону ---");
            Console.WriteLine("Регион: KZ - внутренняя система");
            IPaymentProcessor kzProcessor = new InternalPaymentProcessor();
            kzProcessor.ProcessPayment(500);

            Console.WriteLine("\nРегион: USA - внешняя система A");
            IPaymentProcessor usaProcessor = new PaymentAdapterA(new ExternalPaymentSystemA());
            usaProcessor.ProcessPayment(500);

            Console.WriteLine("\nНажмите Enter...");
            Console.ReadLine();
        }
    }
}