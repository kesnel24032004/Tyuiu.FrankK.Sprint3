using System;
using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.FrankK.Sprint3.Task1.V8.Lib
{
    public class DataService : ISprint3Task1V8
    {
        public double GetSumSeries(double value, int startValue, int stopValue)
        {
            double product = 1.0;
            int k = startValue;

            while (k <= stopValue)
            {
                // cos(k)
                double cosK = Math.Cos(k);
                // x^k
                double powXk = Math.Pow(value, k);
                // знаменатель: cos(k) + x^k
                double denominator = cosK + powXk;
                // 1 / (cos(k) + x^k)
                double fraction = 1.0 / denominator;
                // (1 / (cos(k) + x^k))^k
                double term = Math.Pow(fraction, k);

                product *= term;
                k++;
            }

            return Math.Round(product, 3);
        }
    }
}