using System;
using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.FrankK.Sprint3.Task3.V27.Lib
{
    public class DataService : ISprint3Task3V27
    {
        public int ConvertStringToInt(string value)
        {
            string digits = "";

            foreach (char symbol in value)
            {
                if (char.IsDigit(symbol))
                {
                    digits += symbol;
                }
            }

            if (digits.Length > 0)
            {
                return int.Parse(digits);
            }
            else
            {
                return 0;
            }
        }
    }
}