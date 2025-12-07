using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.FrankK.Sprint3.Task0.V7.Lib;

namespace Tyuiu.FrankK.Sprint3.Task0.V7.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetSumSeries()
        {
            DataService ds = new DataService();
            double a = 0.75;
            int startValue = 1;
            int stopValue = 20;

            double result = ds.GetSumSeries(a, startValue, stopValue);
            double expected = 0.333; 

            Assert.AreEqual(expected, result, 0.001);
        }
    }
}