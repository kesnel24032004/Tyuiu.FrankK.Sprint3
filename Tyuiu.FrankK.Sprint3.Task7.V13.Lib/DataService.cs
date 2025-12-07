using System;
using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.FrankK.Sprint3.Task7.V13.Lib
{
    public class DataService : ISprint3Task7V13
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int length = stopValue - startValue + 1;
            double[] resultArray = new double[length];

            int count = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = Math.Cos(x) + 1;

                if (Math.Abs(denominator) < 0.0001) 
                {
                    resultArray[count] = 0;
                }
                else
                {
                    double term1 = 3 * x + 2;
                    double term2 = x / denominator;
                    double functionValue = term1 - term2;

                    resultArray[count] = Math.Round(functionValue, 2);
                }

                count++;
            }

            return resultArray;
        }
    }
}