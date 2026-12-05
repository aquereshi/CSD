using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MobProgramming
{
    [TestClass]
    public class DeveloperAccountabilitiesSpecs
    {
        [TestMethod]
        public void DevelopersCreateTheSprintPlan()
        {
            //Arrange
            Developer developer = new Developer();

            //Act
            SprintPlan sprintPlan = developer.CreateSprintPlan();

            //Assert
            Assert.IsNotNull(sprintPlan);
        }

        [TestMethod]
        public void OnlyDevelopersChangeTheSprintPlan()
        {
            SprintPlan sprintPlan;

            sprintPlan = new SprintPlan();

            Assert.ThrowsException<Exception>(() => sprintPlan.Change(new ScrumMaster()));
        }

        [TestMethod]
        public void OnlyDevelopersAttendTheDailyScrum()
        {
        }

        [TestMethod]
        public void CanSpeakDirectlyToUsers()
        {
        }

        [TestMethod]
        public void CanDefineDefintionOfDone()
        {
        }

        [TestMethod]
        public void CrossFunctional()
        {
        }

        [TestMethod]
        public void CanOnlyBeOn1ProductTeam()
        {
            
        }
    }
}
