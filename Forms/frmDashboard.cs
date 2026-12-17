using AnbarSistemi.Data;

namespace AnbarSistemi.Forms;

// Ana səhifə: ümumi statistika və az qalan məhsullar
public class frmDashboard : Form
{
    public frmDashboard()
    {
        Text = "Ana səhifə";
        Font = UI.NormalFont;
        BackColor = UI.Bg;

        var store = DataStore.Instance;
        var low = store.Products.Where(p => p.Quantity <= p.MinQuantity).ToList();

        var cards = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = UI.Bg };
        cards.Controls.Add(StatCard("Məhsul sayı", store.Products.Count.ToString(), UI.Accent, 0));
        cards.Controls.Add(StatCard("Ümumi miqdar", store.Products.Sum(p => p.Quantity).ToString(), UI.Success, 250));
        cards.Controls.Add(StatCard("Az qalan məhsul", low.Count.ToString(), UI.Danger, 500));
        cards.Controls.Add(StatCard("Ümumi dəyər", $"{store.Products.Sum(p => p.Price * p.Quantity):N2} AZN", UI.Dark, 750));

        var grid = UI.Grid();
        // Bütün məhsullar göstərilir, qalığı az olanlar yuxarıda və qırmızıdır
        grid.DataSource = store.Products
            .OrderByDescending(p => p.Quantity <= p.MinQuantity)
            .ThenBy(p => p.Name)
            .Select(p => new { Kod = p.Code, Ad = p.Name, Kateqoriya = p.Category, Miqdar = p.Quantity, Minimum = p.MinQuantity })
            .ToList();
        grid.DataBindingComplete += (s, e) =>
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                if ((int)row.Cells["Miqdar"].Value <= (int)row.Cells["Minimum"].Value)
                {
                    row.DefaultCellStyle.ForeColor = UI.Danger;
                    row.DefaultCellStyle.Font = UI.BoldFont;
                }
            }
        };

        var subtitle = new Label
        {
            Text = low.Count > 0 ? "Diqqət: qırmızı ilə qeyd olunanların qalığı azdır" : "Bütün məhsulların qalığı normaldır",
            Dock = DockStyle.Top, Height = 35, Font = UI.BoldFont, ForeColor = low.Count > 0 ? UI.Danger : UI.Success
        };

        Controls.Add(grid);
        Controls.Add(subtitle);
        Controls.Add(UI.Gap(10));
        Controls.Add(cards);
        Controls.Add(UI.PageTitle("Ana səhifə"));
    }

    static Panel StatCard(string title, string value, Color color, int x)
    {
        var p = new Panel { Left = x, Top = 0, Width = 230, Height = 100, BackColor = Color.White };
        p.Controls.Add(new Panel { Dock = DockStyle.Left, Width = 6, BackColor = color });
        p.Controls.Add(new Label { Text = title, Left = 22, Top = 14, Width = 200, ForeColor = UI.Gray });
        p.Controls.Add(new Label { Text = value, Left = 22, Top = 44, Width = 205, Height = 40, Font = new Font("Segoe UI", 16f, FontStyle.Bold), ForeColor = UI.Dark });
        return p;
    }
}
