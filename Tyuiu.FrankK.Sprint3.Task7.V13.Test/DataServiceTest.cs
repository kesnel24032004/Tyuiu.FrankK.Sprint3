using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.FrankK.Sprint3.Task7.V13.Lib;

namespace Tyuiu.FrankK.Sprint3.Task7.V13.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckCalculation()
        {
            DataService ds = new DataService();

            int startValue = 0;
            int stopValue = 0;
            double[] result = ds.GetMassFunction(startValue, stopValue);

            double expected = 2.0;

            Assert.AreEqual(expected, result[0]);
        }
    }
}