using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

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


        [TestMethod]
        public void TestMethod2()
        {
            //Arrange = Pre Conditions
            NumberGenerator numberGenerator = new NumberGenerator();  //creating, constructing or instantiating

            //Act = Test Steps
            int number = numberGenerator.Generate();

            //Assert = Post Conditions
            Assert.IsTrue(number.ToString().EndsWith("2"));    
        }


        [TestMethod]
        public void TestMethod3()
        {
            //Arrange = Pre Conditions
            NumberGenerator numberGenerator = new NumberGenerator();  //creating, constructing or instantiating

            //Act = Test Steps
            int number = numberGenerator.Generate();

            //Assert = Post Conditions
            Assert.IsTrue(number > 9);
        }
    }


}