
namespace AlexandriaLaws
{
    public abstract class InventoryItem
    {
        public int ProductID { get; protected set; }
        public string Name { get; protected set; }

        protected InventoryItem(int productID, string name)
        {
            ProductID = productID;
            Name = name;
        }

        public abstract string GetDisplayText();
    }
}
