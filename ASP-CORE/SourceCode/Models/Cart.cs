namespace MvcMovie_Core.Models;
public class Cart
{
    public List<CartItem> Items { get; set; } = new();
    public int Count => Items.Sum(x => x.Quantity);
    public decimal Total => Items.Sum(x => x.Quantity * x.Price);
}
public class CartItem
{
    public int MovieID { get; set; }
    public string Title { get; set; }
    public string PicturePath { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}
