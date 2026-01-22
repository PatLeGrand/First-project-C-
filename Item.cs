namespace Facture;

public class Item
{
    private string _name;
    private decimal _price;
    private int _quantity;
    public Item(string name, decimal price, int quantity)
    {
        _name = name;
        _price = price;
        _quantity = quantity;
        
    }

    public decimal TotalPrice
    {
        get { return _price * _quantity; }
    }
}