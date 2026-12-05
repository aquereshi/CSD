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
            //Arrange (pre conditions)
            EvenNumberGenerator evenNumberGenerator = new EvenNumberGenerator();

            //Act (test steps)
            int number = evenNumberGenerator.getEven();

            //Assert
            Assert.IsTrue(number % 2 == 0);
        }

        [TestMethod]
        public void EndsWithTwo()
        {
            //Arrange (pre conditions)
            NumberGenerator numberGenerator = new NumberGenerator();

            //Act (test steps)
            int someNumber = numberGenerator.GetNumber();

            //Assert
            Assert.IsTrue(someNumber.ToString().EndsWith("2"));
        }

        [TestMethod]
        public void GreaterThan9()
        {
            //Arrange (pre conditions)
            NumberGenerator numberGenerator = new NumberGenerator();

            //Act (test steps)
            int someNumber = numberGenerator.GetNumber();

            //Assert
            Assert.IsTrue(someNumber > 9);
        }

        [TestMethod]
        public void LessThan100()
        {
            //Arrange (pre conditions)
            NumberGenerator numberGenerator = new NumberGenerator();

            //Act (test steps)
            int someNumber = numberGenerator.GetNumber();

            //Assert
            Assert.IsTrue(someNumber < 100);
        }

        [TestMethod]
        public void SumOfBothDigitsIsEqualTo6()
        {
            //Arrange (pre conditions)
            NumberGenerator numberGenerator = new NumberGenerator();

            //Act (test steps)
            int someNumber = numberGenerator.GetNumber();
            string firstDigitString = someNumber.ToString().Substring(0, 1);
            string secondDigitString = someNumber.ToString().Substring(1, 1);
            int firstDigit = System.Int32.Parse(firstDigitString);
            int secondDigit = System.Int32.Parse(secondDigitString);

            //Assert
            Assert.IsTrue(6 == firstDigit + secondDigit);
        }
    }
}