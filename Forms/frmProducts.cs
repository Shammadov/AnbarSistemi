using AnbarSistemi.Data;
using AnbarSistemi.Models;

namespace AnbarSistemi.Forms;

public class frmProducts : Form
{
    readonly DataStore store = DataStore.Instance;
    readonly DataGridView grid = UI.Grid();

    readonly TextBox txtSearch = new() { Left = 110, Top = 15, Width = 300 };
    readonly ComboBox cmbFilter = new() { Left = 525, Top = 15, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
    readonly TextBox txtCode = new() { Left = 110, Top = 60, Width = 170 };
    readonly TextBox txtName = new() { Left = 405, Top = 60, Width = 170 };
    // Kateqoriya: siyahıdan seçmək və ya yeni ad yazmaq olar
    readonly ComboBox txtCategory = new() { Left = 700, Top = 60, Width = 170, DropDownStyle = ComboBoxStyle.DropDown };
    readonly NumericUpDown numPrice = new() { Left = 110, Top = 105, Width = 170, DecimalPlaces = 2, Maximum = 1000000 };
    readonly NumericUpDown numQty = new() { Left = 405, Top = 105, Width = 170, Maximum = 1000000 };
    readonly NumericUpDown numMin = new() { Left = 700, Top = 105, Width = 170, Maximum = 1000000 };

    readonly PictureBox pic = new()
    {
        Left = 890, Top = 12, Width = 130, Height = 120,
        SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle, BackColor = UI.Hex("#F9FAFB")
    };
    readonly Button btnImage = UI.Btn("Şəkil seç", UI.Dark, 890, 142, 130);

    readonly Button btnAdd = UI.Btn("Əlavə et", UI.Success, 110, 148);
    readonly Button btnUpdate = UI.Btn("Dəyiş", UI.Accent, 230, 148);
    readonly Button btnDelete = UI.Btn("Sil", UI.Danger, 350, 148);
    readonly Button btnClear = UI.Btn("Təmizlə", UI.Gray, 470, 148);

    string? pendingImage;   // seçilib, amma hələ yadda saxlanmayıb
    bool loading;

    public frmProducts()
    {
        Text = "Məhsullar";
        Font = UI.NormalFont;
        BackColor = UI.Bg;

        var card = UI.Card(200);
        card.Controls.AddRange(new Control[]
        {
            UI.Lbl("Axtarış:", 15, 15), txtSearch,
            UI.Lbl("Kateqoriya:", 430, 15), cmbFilter,
            UI.Lbl("Kod:", 15, 60), txtCode,
            UI.Lbl("Ad:", 310, 60), txtName,
            UI.Lbl("Kateqoriya:", 605, 60), txtCategory,
            UI.Lbl("Qiymət:", 15, 105), numPrice,
            UI.Lbl("Miqdar:", 310, 105), numQty,
            UI.Lbl("Minimum:", 605, 105), numMin,
            pic, btnImage,
            btnAdd, btnUpdate, btnDelete, btnClear
        });
        // Şəkil bölməsi həmişə kartın sağ kənarında dursun
        card.Resize += (s, e) => pic.Left = btnImage.Left = Math.Max(890, card.Width - pic.Width - 20);

        Controls.Add(grid);
        Controls.Add(UI.Gap());
        Controls.Add(card);
        Controls.Add(UI.PageTitle("Məhsullar"));

        txtSearch.TextChanged += (s, e) => RefreshGrid();
        cmbFilter.SelectedIndexChanged += (s, e) => RefreshGrid();
        grid.SelectionChanged += (s, e) => FillFields();
        grid.DataBindingComplete += (s, e) => Colorize();
        btnAdd.Click += (s, e) => AddProduct();
        btnUpdate.Click += (s, e) => UpdateProduct();
        btnDelete.Click += (s, e) => DeleteProduct();
        btnClear.Click += (s, e) => ClearFields();
        btnImage.Click += (s, e) => ChooseImage();
        FormClosed += (s, e) => pic.Image?.Dispose();

        // Yalnız admin silə bilər
        btnDelete.Enabled = DataStore.CurrentUser?.Role == "Admin";

        RefreshCategories();
        RefreshGrid();
    }

    // Kateqoriya siyahılarını (filtr + yazma xanası) məhsullardan yenidən yığır
    void RefreshCategories()
    {
        loading = true;
        var cats = store.Categories();

        string current = cmbFilter.SelectedItem as string ?? "Hamısı";
        cmbFilter.Items.Clear();
        cmbFilter.Items.Add("Hamısı");
        cmbFilter.Items.AddRange(cats.Cast<object>().ToArray());
        int i = cmbFilter.Items.IndexOf(current);
        cmbFilter.SelectedIndex = i >= 0 ? i : 0;

        string typed = txtCategory.Text;
        txtCategory.Items.Clear();
        txtCategory.Items.AddRange(cats.Cast<object>().ToArray());
        txtCategory.Text = typed;

        loading = false;
    }

    void RefreshGrid()
    {
        if (loading) return;

        string s = txtSearch.Text.Trim().ToLower();
        string cat = cmbFilter.SelectedIndex > 0 ? (string)cmbFilter.SelectedItem! : "";

        grid.DataSource = store.Products
            .Where(p => cat == "" || p.Category.Equals(cat, StringComparison.OrdinalIgnoreCase))
            .Where(p => p.Name.ToLower().Contains(s) || p.Code.ToLower().Contains(s) || p.Category.ToLower().Contains(s))
            .ToList();

        UI.Headers(grid, ("Id", "№"), ("Code", "Kod"), ("Name", "Ad"), ("Category", "Kateqoriya"),
            ("Price", "Qiymət"), ("Quantity", "Miqdar"), ("MinQuantity", "Minimum"));
        if (grid.Columns.Contains("Id")) grid.Columns["Id"].FillWeight = 30;
        if (grid.Columns.Contains("ImageFile")) grid.Columns["ImageFile"].Visible = false;
    }

    // Qalığı minimum həddə çatan sətirlər açıq qırmızı
    void Colorize()
    {
        foreach (DataGridViewRow row in grid.Rows)
            if (row.DataBoundItem is Product p && p.Quantity <= p.MinQuantity)
                row.DefaultCellStyle.BackColor = UI.Hex("#FEE2E2");
    }

    Product? Selected => grid.CurrentRow?.DataBoundItem as Product;

    void ShowImage(Image? img)
    {
        var old = pic.Image;
        pic.Image = img;
        old?.Dispose();
    }

    void ChooseImage()
    {
        using var dlg = new OpenFileDialog { Filter = "Şəkil faylları|*.jpg;*.jpeg;*.png;*.bmp;*.gif" };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        var img = UI.LoadImage(dlg.FileName);
        if (img == null)
        {
            MessageBox.Show("Şəkil açıla bilmədi!");
            return;
        }
        pendingImage = dlg.FileName;
        ShowImage(img);
    }

    void FillFields()
    {
        if (Selected is not Product p) return;
        txtCode.Text = p.Code;
        txtName.Text = p.Name;
        txtCategory.Text = p.Category;
        numPrice.Value = p.Price;
        numQty.Value = p.Quantity;
        numMin.Value = p.MinQuantity;
        pendingImage = null;
        ShowImage(UI.ProductImage(p.ImageFile));
    }

    void ClearFields()
    {
        txtCode.Clear(); txtName.Clear(); txtCategory.Text = "";
        numPrice.Value = 0; numQty.Value = 0; numMin.Value = 0;
        pendingImage = null;
        ShowImage(null);
        txtCode.Focus();
    }

    bool IsValid(int? ignoreId)
    {
        if (string.IsNullOrWhiteSpace(txtCode.Text) || string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show("Kod və ad boş ola bilməz!");
            return false;
        }
        if (store.Products.Any(p => p.Code.Equals(txtCode.Text.Trim(), StringComparison.OrdinalIgnoreCase) && p.Id != ignoreId))
        {
            MessageBox.Show("Bu kodlu məhsul artıq mövcuddur!");
            return false;
        }
        return true;
    }

    void Apply(Product p)
    {
        p.Code = txtCode.Text.Trim();
        p.Name = txtName.Text.Trim();
        p.Category = store.NormalizeCategory(txtCategory.Text, p.Id);
        p.Price = numPrice.Value;
        p.Quantity = (int)numQty.Value;
        p.MinQuantity = (int)numMin.Value;

        // Yeni şəkil seçilibsə: köhnəni sil, yenisini Images qovluğuna kopyala
        if (pendingImage != null)
        {
            DataStore.DeleteImage(p.ImageFile);
            p.ImageFile = DataStore.SaveImage(pendingImage);
            pendingImage = null;
        }
    }

    void AddProduct()
    {
        if (!IsValid(null)) return;
        var p = new Product { Id = store.NextId() };
        Apply(p);
        store.Products.Add(p);
        store.Save();
        RefreshCategories();
        RefreshGrid();
        ClearFields();
    }

    void UpdateProduct()
    {
        if (Selected is not Product p)
        {
            MessageBox.Show("Cədvəldən məhsul seçin!");
            return;
        }
        if (!IsValid(p.Id)) return;
        Apply(p);
        store.Save();
        RefreshCategories();
        RefreshGrid();
    }

    void DeleteProduct()
    {
        if (Selected is not Product p) return;
        if (MessageBox.Show($"'{p.Name}' silinsin?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        DataStore.DeleteImage(p.ImageFile);
        store.Products.Remove(p);
        store.Save();
        RefreshCategories();
        RefreshGrid();
        ClearFields();
    }
}
