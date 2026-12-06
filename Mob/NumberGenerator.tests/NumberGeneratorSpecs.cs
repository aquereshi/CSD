using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MobProgramming
{
    [TestClass]
    public class NumberGeneratorSpecs
    {
        [TestMethod]
        public void TestMethod()
        {
            //Arrange = Pre Conditions
            NumberGenerator numberGenerator = new NumberGenerator();  //creating, constructing or instantiating
               
            //Act = Test Steps
            int number =  numberGenerator.Generate();

            //Assert = Post Conditions
            Assert.IsTrue(number % 2 == 0);
        }
    }
}