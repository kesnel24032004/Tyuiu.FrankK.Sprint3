using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.FrankK.Sprint3.Task3.V27.Lib;

namespace Tyuiu.FrankK.Sprint3.Task3.V27.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckSimpleConversion()
        {
            DataService ds = new DataService();

            string input = "!bt, g567kid f!";
            int result = ds.ConvertStringToInt(input);

            int expected = 567;

            Assert.AreEqual(expected, result);
        }
    }
}