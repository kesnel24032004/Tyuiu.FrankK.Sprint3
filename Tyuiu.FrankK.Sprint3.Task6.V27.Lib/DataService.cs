using System;
using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.FrankK.Sprint3.Task6.V27.Lib
{
    public class DataService : ISprint3Task6V27
    {
        public int GetSumTheDivisors(int startValue, int stopValue)
        {
            int sum = 0;

            for (int num = startValue; num <= stopValue; num++)
            {
                // Ищем делители от 10 до num (т.к. нужны делители > 9)
                for (int div = 10; div <= num; div++)
                {
                    if (num % div == 0)
                    {
                        sum += div;
                    }
                }
            }

            return sum;
        }
    }
}