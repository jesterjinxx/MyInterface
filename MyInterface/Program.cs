namespace MyInterface
{
    interface Iinventory
    {
        int Id { get; set; }
        int quantity { get; set; }
        string itemName { get; set; }

        string GetItemDetails();
    }
    internal class Program
    {
        class February : Iinventory
        {
            public int Id { get; set; }
            public int quantity { get; set; }
            public string itemName { get; set; }
            
            public string section { get; set; }
            public double price { get; set; }

            public February()
            {
                Id = 0;
                quantity = 0;
                itemName = "";
                section = "";
                price = 0;
            }
            public February(int id, int quantity, string itemName, string section, int price)
            {
                this.Id = id;
                this.quantity = quantity;
                this.itemName = itemName;
                this.section = section;
                this.price = price;
            }
            public string GetItemDetails()
            {
                return "==Item Details==\n" +
                       $"   ID: {Id}\n" +
                       $"   Quantity: {quantity}\n" +
                       $"   Item Name: {itemName}\n" +
                       $"   Section: {section}\n" +
                       $"   Price: {price:C}";
            }
        }
        static void Main(string[] args)
        {
            February item1 = new February(1, 10, "Laptop", "Electronics", 999);
            February item2 = new February(2, 5, "Chair", "Furniture", 199);

            Console.WriteLine(item1.GetItemDetails());
            Console.WriteLine(item2.GetItemDetails());

            Console.ReadLine();

        }
    }
}
