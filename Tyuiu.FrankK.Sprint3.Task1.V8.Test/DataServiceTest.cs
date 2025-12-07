using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.FrankK.Sprint3.Task1.V8.Lib;

namespace Tyuiu.FrankK.Sprint3.Task1.V8.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetSumSeries()
        {
            DataService ds = new DataService();
            double x = 0.25;
            int startValue = 1;
            int stopValue = 7;

            double result = ds.GetSumSeries(x, startValue, stopValue);
            double expected = -302185.684; 

            Assert.AreEqual(expected, result, 0.001);
        }
    }
}