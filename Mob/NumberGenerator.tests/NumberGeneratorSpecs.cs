using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MobProgramming
{
    [TestClass]
    public class NumberGeneratorSpecs
    {
        [TestMethod]
        public void EvenNumber()
        {
            //Arrange = Pre Conditions
            NumberGenerator numberGenerator = new NumberGenerator();  //creating, constructing or instantiating
               
            //Act = Test Steps
            int number =  numberGenerator.Generate();

            //Assert = Post Conditions
            Assert.IsTrue(number % 2 == 0);
        }


        //[TestMethod]
        //public void EndsIn2()
        //{
        //    //Arrange = Pre Conditions
        //    NumberGenerator numberGenerator = new NumberGenerator();  //creating, constructing or instantiating

        //    //Act = Test Steps
        //    int number = numberGenerator.Generate();

        //    //Assert = Post Conditions
        //    Assert.IsTrue(number.ToString().EndsWith("2"));    
        //}


        [TestMethod]
        public void GreaterThan9()
        {
            //Arrange = Pre Conditions
            NumberGenerator numberGenerator = new NumberGenerator();  //creating, constructing or instantiating

            //Act = Test Steps
            int number = numberGenerator.Generate();

            //Assert = Post Conditions
            Assert.IsTrue(number > 9);
        }


        [TestMethod]
        public void LessThan100()
        {
            //Arrange = Pre Conditions
            NumberGenerator numberGenerator = new NumberGenerator();  //creating, constructing or instantiating

            //Act = Test Steps
            int number = numberGenerator.Generate();

            //Assert = Post Conditions
            Assert.IsTrue(number < 100);
        }

        [TestMethod]
        public void SumOfBothDigitsIs6()
        {
            //Arrange = Pre Conditions
            NumberGenerator numberGenerator = new NumberGenerator();  

            //Act = Test Steps
            int number = numberGenerator.Generate();
            int firstDigit = number / 10;
            int secondDigit = number % 10;

            //Assert = Post Conditions
            Assert.IsTrue(firstDigit + secondDigit == 6);
        }
    }


}