using Microsoft.VisualBasic;

namespace Facture;

public class Facture
{
    private String _sellerName;
    private List<Item> _items;
    public static decimal TPS = 0.5m;
    public static decimal TVQ = 0.9975m;

    public Facture(String sellerName, List<Item> Items)
    {
        _sellerName = sellerName;
        _items = Items;
    }

}