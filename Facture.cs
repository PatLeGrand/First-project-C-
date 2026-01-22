using Microsoft.VisualBasic;

namespace Facture;

public class Facture
{
    private String SellerName;
    private List<Item> Items;
    public static double TPS = 0.5;
    public static double TVQ = 0.9975;

    public Facture(String sellerName, List<Item> Items)
    {
        this.SellerName = sellerName;
        this.Items = Items;
    }

}