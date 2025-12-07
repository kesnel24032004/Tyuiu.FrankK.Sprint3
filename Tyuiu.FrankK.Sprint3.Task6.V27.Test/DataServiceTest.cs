using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.FrankK.Sprint3.Task6.V27.Lib;

namespace Tyuiu.FrankK.Sprint3.Task6.V27.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckSimpleCalculation()
        {
            DataService ds = new DataService();

            int startValue = 14;
            int stopValue = 14;
            int result = ds.GetSumTheDivisors(startValue, stopValue);

            int expected = 14;

            Assert.AreEqual(expected, result);
        }
    }
}