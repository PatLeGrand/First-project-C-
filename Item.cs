namespace Facture;

public class Item
{
    private string _name;
    private decimal _price;
    private int _quantity;
    public Item(string name, string price, int quantity)
    {
        _name = name;
        _price = decimal.Parse(price);
        _quantity = quantity;
        
    }
}