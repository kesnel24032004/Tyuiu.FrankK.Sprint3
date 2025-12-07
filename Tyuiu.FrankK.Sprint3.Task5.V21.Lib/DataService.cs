using System;
using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.FrankK.Sprint3.Task5.V21.Lib
{
    public class DataService : ISprint3Task5V21
    {
        public double GetSumSumSeries(int x, int startValue1, int startValue2, int stopValue1, int stopValue2)
        {
            double totalSum = 0;

            for (int i = startValue1; i <= stopValue1; i++)
            {
                double sumForI = 0;

                for (int k = startValue2; k <= stopValue2; k++)
                {
                    // x^3
                    double xCubed = Math.Pow(x, 3);
                    // cos(k)
                    double cosK = Math.Cos(k);
                    // x^3 * cos(k) + 2
                    double term = xCubed * cosK + 2;

                    sumForI += term;
                }

                totalSum += sumForI;
            }

            return Math.Round(totalSum, 3);
        }
    }
}