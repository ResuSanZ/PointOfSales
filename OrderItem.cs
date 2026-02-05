public class OrderItem
{
    public int ProductID { get; set; }  // Add this line
    public string Name { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }

    public OrderItem(int productId, string name, double price, int quantity)
    {
        ProductID = productId;  // Assign ProductID
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    public double GetTotal()
    {
        return Price * Quantity;
    }
}
