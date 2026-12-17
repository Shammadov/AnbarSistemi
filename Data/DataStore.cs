using System.ComponentModel;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AnbarSistemi.Models;

namespace AnbarSistemi.Data;

public class DataStore
{
    static readonly string FilePath = Path.Combine(AppContext.BaseDirectory, "data.json");
    public static readonly string ImagesDir = Path.Combine(AppContext.BaseDirectory, "Images");

    // Bütün formalar eyni obyektdən istifadə edir
    public static DataStore Instance { get; } = Load();
    public static User? CurrentUser { get; set; }

    public List<User> Users { get; set; } = new();
    public BindingList<Product> Products { get; set; } = new();
    public List<StockMovement> Movements { get; set; } = new();

    static DataStore Load()
    {
        DataStore store;
        try
        {
            store = File.Exists(FilePath)
                ? JsonSerializer.Deserialize<DataStore>(File.ReadAllText(FilePath)) ?? new DataStore()
                : new DataStore();
        }
        catch
        {
            store = new DataStore();
        }

        if (store.Users.Count == 0)
        {
            store.Users.Add(new User { Username = "admin", PasswordHash = Hash("admin123"), Role = "Admin" });
            store.Users.Add(new User { Username = "anbardar", PasswordHash = Hash("1234"), Role = "Anbardar" });
            store.Save();
        }
        return store;
    }

    public void Save()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(FilePath, JsonSerializer.Serialize(this, options));
    }

    public static string Hash(string password)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }

    // Mövcud kateqoriyaların siyahısı (təkrarsız, əlifba sırası ilə)
    public List<string> Categories() => Products
        .Select(p => p.Category.Trim())
        .Where(c => c.Length > 0)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .OrderBy(c => c, StringComparer.CurrentCultureIgnoreCase)
        .ToList();

    // "ərzaq" yazılsa belə, artıq mövcud olan "Ərzaq" yazılışı istifadə olunur
    public string NormalizeCategory(string category, int ignoreId)
    {
        category = category.Trim();
        var existing = Products
            .Where(p => p.Id != ignoreId)
            .Select(p => p.Category.Trim())
            .FirstOrDefault(c => c.Equals(category, StringComparison.OrdinalIgnoreCase));
        return existing ?? category;
    }

    // Seçilmiş şəkli Images qovluğuna kopyalayır, fayl adını qaytarır
    public static string SaveImage(string sourcePath)
    {
        Directory.CreateDirectory(ImagesDir);
        string name = Guid.NewGuid().ToString("N") + Path.GetExtension(sourcePath).ToLower();
        File.Copy(sourcePath, Path.Combine(ImagesDir, name));
        return name;
    }

    public static void DeleteImage(string fileName)
    {
        if (string.IsNullOrEmpty(fileName)) return;
        try { File.Delete(Path.Combine(ImagesDir, fileName)); } catch { }
    }

    public int NextId() => Products.Count == 0 ? 1 : Products.Max(p => p.Id) + 1;

    public void AddMovement(Product p, string type, int qty)
    {
        if (qty <= 0) throw new Exception("Miqdar 0-dan böyük olmalıdır!");
        if (type == "Məxaric" && p.Quantity < qty)
            throw new Exception($"Anbarda kifayət qədər mal yoxdur! Mövcud: {p.Quantity}");

        p.Quantity += type == "Mədaxil" ? qty : -qty;
        Movements.Add(new StockMovement
        {
            ProductId = p.Id,
            ProductName = p.Name,
            Type = type,
            Quantity = qty,
            Date = DateTime.Now,
            User = CurrentUser?.Username ?? ""
        });
        Save();
    }
}
