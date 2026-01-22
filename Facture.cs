namespace Facture;

public class Facture
{
    private String _sellerName;
    private List<Item> _items;
    public static decimal TPS = 0.05m;
    public static decimal TVQ = 0.09975m;

    public Facture(String sellerName, List<Item> Items)
    {
        _sellerName = sellerName;
        _items = Items;
    }
    public decimal SubTotal
    {
        get
        {
            decimal sum = 0m;
            foreach (var item in _items)
            {
                sum += item.TotalPrice;
            }
            return sum;
        }
    }

}