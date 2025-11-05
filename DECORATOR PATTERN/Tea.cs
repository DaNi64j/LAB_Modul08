using System;

namespace Lab_Modul08
{
    public class Tea : IBeverage
    {
        public double GetCost()
        {
            return 40.0;
        }

        public string GetDescription()
        {
            return "Чай";
        }
    }
}