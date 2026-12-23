namespace Memory_Management.DemoClasses;

public class Product
{
    int _stock;

    public string Code { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Stock
    {
        get => _stock;
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("Stock cannot be negative.");
            }
            _stock = value;
        }
    }

    public Product(string code, string name, decimal price, int stock)
    {
        Code = code;
        Name = name;
        Price = price;
        Stock = stock;
    }

    public override string ToString()
    {
        return $"{Code}: {Name}, {Price} kr, saldo: {Stock}";
    }
}
