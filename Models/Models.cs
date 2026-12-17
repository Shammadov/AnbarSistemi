namespace AnbarSistemi.Models;

public class Product
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int MinQuantity { get; set; }
    public string ImageFile { get; set; } = "";   // Images qovluğundakı şəklin adı

    public override string ToString() => $"{Code} - {Name}";
}

public class StockMovement
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public string Type { get; set; } = "";      // "Mədaxil" və ya "Məxaric"
    public int Quantity { get; set; }
    public DateTime Date { get; set; }
    public string User { get; set; } = "";
}

public class User
{
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "Anbardar";   // "Admin" və ya "Anbardar"
}
