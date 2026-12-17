using AnbarSistemi.Data;

namespace AnbarSistemi.Forms;

public class frmReports : Form
{
    readonly DataStore store = DataStore.Instance;
    readonly DataGridView grid = UI.Grid();

    readonly ComboBox cmbType = new() { Left = 100, Top = 14, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
    readonly DateTimePicker dtFrom = new() { Left = 400, Top = 14, Width = 120, Format = DateTimePickerFormat.Short };
    readonly DateTimePicker dtTo = new() { Left = 575, Top = 14, Width = 120, Format = DateTimePickerFormat.Short };
    readonly Button btnShow = UI.Btn("Göstər", UI.Accent, 720, 10, 100);
    readonly Button btnExport = UI.Btn("CSV-yə export", UI.Success, 830, 10, 140);
    readonly Label lblTotal = new()
    {
        Dock = DockStyle.Bottom, Height = 40, TextAlign = ContentAlignment.MiddleLeft,
        Font = UI.BoldFont, ForeColor = UI.Dark, BackColor = Color.White, Padding = new Padding(12, 0, 0, 0)
    };

    public frmReports()
    {
        Text = "Hesabatlar";
        Font = UI.NormalFont;
        BackColor = UI.Bg;

        var card = UI.Card(60);
        card.Controls.AddRange(new Control[]
        {
            UI.Lbl("Hesabat:", 15, 14), cmbType,
            UI.Lbl("Başlanğıc:", 315, 14, 80), dtFrom,
            UI.Lbl("Son:", 535, 14, 40), dtTo,
            btnShow, btnExport
        });

        Controls.Add(grid);
        Controls.Add(lblTotal);
        Controls.Add(UI.Gap());
        Controls.Add(card);
        Controls.Add(UI.PageTitle("Hesabatlar"));

        cmbType.Items.AddRange(new object[] { "Qalıq hesabatı", "Az qalan məhsullar", "Hərəkət hesabatı" });
        cmbType.SelectedIndex = 0;
        dtFrom.Value = DateTime.Today.AddMonths(-1);

        btnShow.Click += (s, e) => LoadReport();
        btnExport.Click += (s, e) => UI.ExportCsv(grid);
        cmbType.SelectedIndexChanged += (s, e) => LoadReport();
        LoadReport();
    }

    void LoadReport()
    {
        bool movement = cmbType.SelectedIndex == 2;
        dtFrom.Enabled = dtTo.Enabled = movement;

        if (!movement)
        {
            var items = store.Products.AsEnumerable();
            if (cmbType.SelectedIndex == 1) items = items.Where(p => p.Quantity <= p.MinQuantity);
            var list = items.ToList();
            grid.DataSource = list.Select(p => new
            {
                Kod = p.Code, Ad = p.Name, Kateqoriya = p.Category, Qiymət = p.Price,
                Miqdar = p.Quantity, Minimum = p.MinQuantity, Dəyər = p.Price * p.Quantity
            }).ToList();
            lblTotal.Text = $"Məhsul sayı: {list.Count}     |     Ümumi dəyər: {list.Sum(p => p.Price * p.Quantity):N2} AZN";
        }
        else
        {
            DateTime from = dtFrom.Value.Date, to = dtTo.Value.Date.AddDays(1);
            var moves = store.Movements
                .Where(m => m.Date >= from && m.Date < to)
                .OrderByDescending(m => m.Date).ToList();
            grid.DataSource = moves.Select(m => new
            {
                Tarix = m.Date.ToString("dd.MM.yyyy HH:mm"), Məhsul = m.ProductName,
                Növ = m.Type, Miqdar = m.Quantity, İstifadəçi = m.User
            }).ToList();
            lblTotal.Text = $"Mədaxil: {moves.Where(m => m.Type == "Mədaxil").Sum(m => m.Quantity)}     |     " +
                            $"Məxaric: {moves.Where(m => m.Type == "Məxaric").Sum(m => m.Quantity)}";
        }
    }
}
