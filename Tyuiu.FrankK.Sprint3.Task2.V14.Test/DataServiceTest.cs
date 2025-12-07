using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.FrankK.Sprint3.Task2.V14.Lib;

namespace Tyuiu.FrankK.Sprint3.Task2.V14.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMultiplySeries()
        {
            DataService ds = new DataService();
            int x = 5;
            int startValue = 1;
            int stopValue = 6;

            double result = ds.GetMultiplySeries(x, startValue, stopValue);


            double expected = 125 * 15.625 * 4.630 * 1.953 * 1 * 0.579;

            expected = 10220.275;

            Assert.AreEqual(expected, result, 0.001);
        }
    }
}