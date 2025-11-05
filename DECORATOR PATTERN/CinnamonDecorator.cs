using System;

namespace Lab_Modul08
{
    public class CinnamonDecorator : BeverageDecorator
    {
        public CinnamonDecorator(IBeverage beverage) : base(beverage)
        {
        }

        public override double GetCost()
        {
            return base.GetCost() + 8.0;
        }

        public override string GetDescription()
        {
            return base.GetDescription() + ", Корица";
        }
    }
}