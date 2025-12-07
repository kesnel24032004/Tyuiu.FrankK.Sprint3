using System;
using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.FrankK.Sprint3.Task2.V14.Lib
{
    public class DataService : ISprint3Task2V14
    {
        public double GetMultiplySeries(int value, int startValue, int stopValue)
        {
            double product = 1.0;
            int k = startValue;

            do
            {
                // (x / k)
                double fraction = (double)value / k;
                // (x / k)^3
                double term = Math.Pow(fraction, 3);

                product *= term;
                k++;
            }
            while (k <= stopValue);

            return Math.Round(product, 3);
        }
    }
}