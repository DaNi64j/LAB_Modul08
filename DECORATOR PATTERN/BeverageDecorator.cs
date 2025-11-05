using System;

namespace Lab_Modul08
{
    public abstract class BeverageDecorator : IBeverage
    {
        protected IBeverage beverage;

        public BeverageDecorator(IBeverage beverage)
        {
            this.beverage = beverage;
        }

        public virtual double GetCost()
        {
            return beverage.GetCost();
        }

        public virtual string GetDescription()
        {
            return beverage.GetDescription();
        }
    }
}