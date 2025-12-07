using System;
using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.FrankK.Sprint3.Task4.V8.Lib
{
    public class DataService : ISprint3Task4V8
    {
        public double Calculate(int startValue, int stopValue)
        {
            double product = 1.0;

            for (int x = startValue; x <= stopValue; x++)
            {
                if (x == 0)
                {
                    break;
                }

                double sinX = Math.Sin(x);

                if (Math.Abs(sinX) < 0.0001)
                {
                    continue; 
                }

                double y = (x / sinX) + 0.5;

                product *= y;
            }

            return Math.Round(product, 3);
        }
    }
}