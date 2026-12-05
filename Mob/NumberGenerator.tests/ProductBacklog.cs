using System;

namespace MobProgramming
{
    internal class ProductBacklog
    {
        public ProductBacklog()
        {
        }

        public int NumberOfItems { get; internal set; }

        internal void AddItem(ProductBacklogItem item)
        {
            throw new NotImplementedException();
        }

        internal ProductBacklogItem GetItemAtPosition(int positionInTheBacklog)
        {
            throw new NotImplementedException();
        }

        internal ProductBacklogItem GetTopBacklogItem()
        {
            throw new NotImplementedException();
        }
    }
}