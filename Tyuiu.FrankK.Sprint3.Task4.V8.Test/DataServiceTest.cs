using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.FrankK.Sprint3.Task4.V8.Lib;

namespace Tyuiu.FrankK.Sprint3.Task4.V8.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckSimpleCalculation()
        {
            DataService ds = new DataService();

            int startValue = 1;
            int stopValue = 3;
            double result = ds.Calculate(startValue, stopValue);

            double expected = 99.171; 

            Assert.AreEqual(expected, result, 0.001);
        }
    }
}