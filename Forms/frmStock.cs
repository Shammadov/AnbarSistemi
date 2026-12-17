using AnbarSistemi.Data;
using AnbarSistemi.Models;

namespace AnbarSistemi.Forms;

// Həm mədaxil, həm məxaric üçün eyni forma
public class frmStock : Form
{
    readonly DataStore store = DataStore.Instance;
    readonly string type;

    readonly ComboBox cmb = new() { Left = 110, Top = 18, Width = 350, DropDownStyle = ComboBoxStyle.DropDownList };
    readonly NumericUpDown num = new() { Left = 110, Top = 63, Width = 120, Minimum = 1, Maximum = 1000000, Value = 1 };
    readonly Label lblCurrent = new() { Left = 110, Top = 113, Width = 350, Font = UI.BoldFont, ForeColor = UI.Dark };
    readonly Button btn;
    readonly DataGridView grid = UI.Grid();

    public frmStock(string type)
    {
        this.type = type;
        Text = type;
        Font = UI.NormalFont;
        BackColor = UI.Bg;

        btn = type == "Mədaxil"
            ? UI.Btn("Mal qəbul et", UI.Success, 110, 155, 160)
            : UI.Btn("Mal çıxar", UI.Danger, 110, 155, 160);

        var card = UI.Card(210);
        card.Controls.AddRange(new Control[]
        {
            UI.Lbl("Məhsul:", 15, 18), cmb,
            UI.Lbl("Miqdar:", 15, 63), num,
            UI.Lbl("Mövcud:", 15, 108), lblCurrent,
            btn
        });

        var histTitle = new Label { Text = "Son əməliyyatlar", Dock = DockStyle.Top, Height = 32, Font = UI.BoldFont, ForeColor = UI.Dark };

        Controls.Add(grid);
        Controls.Add(histTitle);
        Controls.Add(UI.Gap());
        Controls.Add(card);
        Controls.Add(UI.PageTitle(type == "Mədaxil" ? "Mədaxil (mal qəbulu)" : "Məxaric (mal çıxışı)"));

        cmb.DataSource = store.Products.ToList();
        cmb.SelectedIndexChanged += (s, e) => ShowCurrent();
        btn.Click += (s, e) => Execute();

        ShowCurrent();
        LoadHistory();
    }

    void ShowCurrent()
    {
        lblCurrent.Text = cmb.SelectedItem is Product p ? $"{p.Quantity} ədəd" : "";
    }

    void Execute()
    {
        if (cmb.SelectedItem is not Product p)
        {
            MessageBox.Show("Əvvəlcə məhsul əlavə edin!");
            return;
        }
        try
        {
            store.AddMovement(p, type, (int)num.Value);
            MessageBox.Show("Əməliyyat uğurla yerinə yetirildi.");
            num.Value = 1;
            ShowCurrent();
            LoadHistory();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    void LoadHistory()
    {
        grid.DataSource = store.Movements
            .Where(m => m.Type == type)
            .OrderByDescending(m => m.Date)
            .Take(50)
            .Select(m => new { Tarix = m.Date.ToString("dd.MM.yyyy HH:mm"), Məhsul = m.ProductName, Miqdar = m.Quantity, İstifadəçi = m.User })
            .ToList();
    }
}
