using System;

namespace Lab_Modul08
{
    public class VanillaDecorator : BeverageDecorator
    {
        public VanillaDecorator(IBeverage beverage) : base(beverage)
        {
        }

        public override double GetCost()
        {
            return base.GetCost() + 12.0;
        }

        public override string GetDescription()
        {
            return base.GetDescription() + ", Ваниль";
        }
    }
}