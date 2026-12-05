using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MobProgramming
{
    [TestClass]
    public class ProductBacklogItemSpecs
    {
        //Describe 3 properties of ProductBacklogItems

        [TestMethod]
        public void ProductBacklogItemMustHave_Size()
        {
            //Arrange
            ProductBacklogItem item;

            //Act
            item = new ProductBacklogItem();

            //Assert
            Assert.IsNotNull(item.Size);
        }

        [TestMethod]
        public void ProductBacklogItemMustHave_Decription()
        {
            //Arrange
            ProductBacklogItem item;

            //Act
            item = new ProductBacklogItem();

            //Assert
            Assert.IsNotNull(item.Decription);
        }

        [TestMethod]
        public void ProductBacklogItemMustHave_Order()
        {
            //Arrange
            ProductBacklogItem item;

            //Act
            item = new ProductBacklogItem();

            //Assert
            Assert.IsNotNull(item.Order);
        }

        [TestMethod]
        public void ProductBacklogItemCanBeAddedToTheProductBacklog()
        {
            //Arrange
            ProductBacklogItem item = new ProductBacklogItem();
            ProductBacklog backlog = new ProductBacklog();

            //Act
            backlog.AddItem(item);

            //Assert
            Assert.IsTrue(backlog.NumberOfItems==1);
        }

        [TestMethod]
        public void ProductBacklogConsistsofProductBacklogItems()
        {
            //Arrange
            ProductBacklogItem item = new ProductBacklogItem();
            ProductBacklog backlog = new ProductBacklog();

            //Act
            backlog.AddItem(item);
            Object itemInBacklog = backlog.GetTopBacklogItem();

            //Assert
            Assert.IsInstanceOfType(itemInBacklog,item.GetType());
        }

        [TestMethod]
        public void ProductBacklogItemBePrioritised()
        {
            //Arrange
            ProductBacklogItem item1 = new ProductBacklogItem();
            ProductBacklogItem item2 = new ProductBacklogItem();
            ProductBacklog backlog = new ProductBacklog();

            //Act
            backlog.AddItem(item1);
            backlog.AddItem(item2);

            //Assert
            Assert.IsTrue(item1.Order != item2.Order);
        }

        [TestMethod]
        public void ProductBacklogItemsCanBeIdentifiedByOrder()
        {
            //Arrange
            ProductBacklogItem item1 = new ProductBacklogItem();
            ProductBacklog backlog = new ProductBacklog();

            //Act
            backlog.AddItem(item1);
            ProductBacklogItem item2 = backlog.GetItemAtPosition(1);

            //Assert
            Assert.AreEqual(item1, item2);
        }
    }
}
