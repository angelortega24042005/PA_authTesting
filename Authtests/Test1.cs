namespace Authtests
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            string result = AuthTesting.Program.Something();
            Assert.AreEqual("Algo", result);
        }
        [TestMethod]
        public void TestLoingTrue()
        {
            bool result = AuthTesting.Program.Loing("Angel", "2404");
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void TestLoingFalse()
        {
            bool result = AuthTesting.Program.Loing("Angel", "2404");
            Assert.IsFalse(result);
        }
    }
}
