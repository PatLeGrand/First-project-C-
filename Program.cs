// See https://aka.ms/new-console-template for more information


using Facture;

List<Item> items =new List<Item>();
items.Add(new Item("Clavier",10.99m, 1));
items.Add(new Item("Lunch",7.99m, 1));
items.Add(new Item("Milk",13.99m, 1));

var facture = new Facture.Facture("Patrick", items);

decimal total = facture.SubTotal;
Console.WriteLine("Detail de la facture");
foreach (var item in items)
{
    Console.Write(item.Name);
    Console.Write("  Prix  " + item.Price);
    Console.Write("  Quantité  " + item.Quantity);
    Console.WriteLine();
}
Console.WriteLine($"Total Price: {total}");

