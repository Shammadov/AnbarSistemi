using AnbarSistemi.Data;
using AnbarSistemi.Models;

namespace AnbarSistemi.Forms;

// Kataloq: məhsullar şəkilləri ilə, kateqoriyalar üzrə ayrılmış şəkildə
public class frmCatalog : Form
{
    readonly DataStore store = DataStore.Instance;

    readonly TextBox txtSearch = new() { Left = 110, Top = 15, Width = 300 };
    readonly FlowLayoutPanel chips = new()
    {
        Dock = DockStyle.Top, Height = 90, BackColor = Color.White,
        Padding = new Padding(10, 12, 10, 0), AutoScroll = true
    };
    readonly FlowLayoutPanel flow = new()
    {
        Dock = DockStyle.Fill, AutoScroll = true, BackColor = UI.Bg, Padding = new Padding(0, 10, 0, 0)
    };
    readonly List<Image> images = new();   // yaddaşı təmizləmək üçün
    string selectedCategory = "";          // "" = bütün kateqoriyalar

    public frmCatalog()
    {
        Text = "Kataloq";
        Font = UI.NormalFont;
        BackColor = UI.Bg;

        var searchCard = UI.Card(56);
        searchCard.Controls.AddRange(new Control[] { UI.Lbl("Axtarış:", 15, 10), txtSearch });

        Controls.Add(flow);
        Controls.Add(UI.Gap(10));
        Controls.Add(chips);
        Controls.Add(searchCard);
        Controls.Add(UI.PageTitle("Kataloq (kateqoriyalar üzrə)"));

        txtSearch.TextChanged += (s, e) => ShowProducts();
        FormClosed += (s, e) => ClearCards();

        BuildChips();
        ShowProducts();
    }

    // Kateqoriya düymələri: "Hamısı (12)", "Ərzaq (5)" ...
    void BuildChips()
    {
        AddChip("Hamısı", "", store.Products.Count);
        foreach (var c in store.Categories())
            AddChip(c, c, store.Products.Count(p => p.Category.Equals(c, StringComparison.OrdinalIgnoreCase)));
        Highlight();
    }

    void AddChip(string text, string value, int count)
    {
        string caption = $"{text} ({count})";
        var b = UI.Btn(caption, UI.Gray, 0, 0, TextRenderer.MeasureText(caption, UI.BoldFont).Width + 30);
        b.Margin = new Padding(0, 0, 10, 8);
        b.Tag = value;
        b.Click += (s, e) =>
        {
            selectedCategory = value;
            Highlight();
            ShowProducts();
        };
        chips.Controls.Add(b);
    }

    // Seçilmiş kateqoriya mavi, qalanları boz
    void Highlight()
    {
        foreach (Button b in chips.Controls.OfType<Button>())
            b.BackColor = (string)b.Tag! == selectedCategory ? UI.Accent : UI.Gray;
    }

    void ShowProducts()
    {
        string q = txtSearch.Text.Trim().ToLower();
        var list = store.Products
            .Where(p => selectedCategory == "" || p.Category.Equals(selectedCategory, StringComparison.OrdinalIgnoreCase))
            .Where(p => p.Name.ToLower().Contains(q) || p.Code.ToLower().Contains(q))
            .ToList();

        flow.SuspendLayout();
        ClearCards();
        foreach (var p in list) flow.Controls.Add(MakeCard(p));
        if (list.Count == 0)
            flow.Controls.Add(new Label { Text = "Məhsul tapılmadı", AutoSize = true, ForeColor = UI.Gray, Margin = new Padding(10) });
        flow.ResumeLayout();
    }

    void ClearCards()
    {
        foreach (var c in flow.Controls.Cast<Control>().ToList()) c.Dispose();
        foreach (var i in images) i.Dispose();
        images.Clear();
    }

    Panel MakeCard(Product p)
    {
        bool low = p.Quantity <= p.MinQuantity;
        var card = new Panel { Width = 200, Height = 240, BackColor = Color.White, Margin = new Padding(0, 0, 15, 15) };

        var pic = new PictureBox
        {
            Left = 10, Top = 10, Width = 180, Height = 120,
            SizeMode = PictureBoxSizeMode.Zoom, BackColor = UI.Hex("#F3F4F6")
        };
        var img = UI.ProductImage(p.ImageFile);
        if (img != null)
        {
            images.Add(img);
            pic.Image = img;
        }
        else
        {
            pic.Controls.Add(new Label
            {
                Text = "Şəkil yoxdur", Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter, ForeColor = UI.Gray
            });
        }

        card.Controls.Add(pic);
        card.Controls.Add(new Label { Text = p.Name, Left = 10, Top = 138, Width = 180, Height = 24, Font = UI.BoldFont, ForeColor = UI.Dark, AutoEllipsis = true });
        card.Controls.Add(new Label { Text = p.Category, Left = 10, Top = 163, Width = 180, ForeColor = UI.Gray, AutoEllipsis = true });
        card.Controls.Add(new Label { Text = $"{p.Price:N2} AZN", Left = 10, Top = 188, Width = 180, Font = UI.BoldFont, ForeColor = UI.Accent });
        card.Controls.Add(new Label
        {
            Text = low ? $"Az qalıb: {p.Quantity} ədəd" : $"Qalıq: {p.Quantity} ədəd",
            Left = 10, Top = 211, Width = 180, ForeColor = low ? UI.Danger : UI.Success
        });
        return card;
    }
}
