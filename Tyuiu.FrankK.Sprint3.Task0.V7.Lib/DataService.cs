using System;
using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.FrankK.Sprint3.Task0.V7.Lib
{
    public class DataService : ISprint3Task0V7
    {
        public double GetSumSeries(double value, int startValue, int stopValue)
        {
            double sum = 0;

            for (int k = startValue; k <= stopValue; k++)
            {
                // a^k
                double pow = Math.Pow(value, k);
                // a^k + 1
                double powPlusOne = pow + 1;
                // cos(k)
                double cos = Math.Cos(k);
                // (a^k + 1) * cos(k)
                double term = powPlusOne * cos;

                sum += term;
            }

            return Math.Round(sum, 3);
        }
    }
}