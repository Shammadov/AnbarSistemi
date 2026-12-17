using AnbarSistemi.Data;

namespace AnbarSistemi.Forms;

// Rənglər, şriftlər və təkrar istifadə olunan hazır elementlər
public static class UI
{
    public static Color Hex(string h) => ColorTranslator.FromHtml(h);

    public static readonly Color Dark = Hex("#1F2937");
    public static readonly Color Accent = Hex("#2563EB");
    public static readonly Color Bg = Hex("#F3F4F6");
    public static readonly Color Danger = Hex("#DC2626");
    public static readonly Color Success = Hex("#16A34A");
    public static readonly Color Gray = Hex("#6B7280");

    public static readonly Font NormalFont = new("Segoe UI", 10f);
    public static readonly Font BoldFont = new("Segoe UI", 10f, FontStyle.Bold);
    public static readonly Font TitleFont = new("Segoe UI", 18f, FontStyle.Bold);

    public static DataGridView Grid()
    {
        var g = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = Hex("#E5E7EB"),
            RowHeadersVisible = false,
            EnableHeadersVisualStyles = false,
            Font = NormalFont
        };
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = 38;
        g.ColumnHeadersDefaultCellStyle.BackColor = Dark;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font = BoldFont;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Dark;
        g.DefaultCellStyle.SelectionBackColor = Accent;
        g.DefaultCellStyle.SelectionForeColor = Color.White;
        g.AlternatingRowsDefaultCellStyle.BackColor = Hex("#F9FAFB");
        g.RowTemplate.Height = 32;
        return g;
    }

    // Şəkli fayla kilid qoymadan yükləyir (sonra silmək/dəyişmək mümkün olsun)
    public static Image? LoadImage(string path)
    {
        try
        {
            if (!File.Exists(path)) return null;
            using var ms = new MemoryStream(File.ReadAllBytes(path));
            using var img = Image.FromStream(ms);
            return new Bitmap(img);
        }
        catch { return null; }
    }

    public static Image? ProductImage(string fileName) =>
        string.IsNullOrEmpty(fileName) ? null : LoadImage(Path.Combine(DataStore.ImagesDir, fileName));

    public static Label Lbl(string text, int x, int y, int w = 90) =>
        new Label { Text = text, Left = x, Top = y + 5, Width = w, ForeColor = Dark };

    public static Label PageTitle(string text) =>
        new Label { Text = text, Dock = DockStyle.Top, Height = 55, Font = TitleFont, ForeColor = Dark };

    public static Panel Card(int height) =>
        new Panel { Dock = DockStyle.Top, Height = height, BackColor = Color.White };

    public static Panel Gap(int h = 15) =>
        new Panel { Dock = DockStyle.Top, Height = h, BackColor = Bg };

    public static Button Btn(string text, Color color, int x, int y, int w = 110)
    {
        var b = new Button
        {
            Text = text, Left = x, Top = y, Width = w, Height = 36,
            FlatStyle = FlatStyle.Flat, BackColor = color, ForeColor = Color.White,
            Font = BoldFont, Cursor = Cursors.Hand
        };
        b.FlatAppearance.BorderSize = 0;
        return b;
    }

    public static void Headers(DataGridView g, params (string col, string text)[] map)
    {
        foreach (var (col, text) in map)
            if (g.Columns.Contains(col)) g.Columns[col].HeaderText = text;
    }

    public static void ExportCsv(DataGridView g)
    {
        using var dlg = new SaveFileDialog { Filter = "CSV fayl|*.csv", FileName = "hesabat.csv" };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        var sb = new System.Text.StringBuilder();
        sb.AppendLine(string.Join(";", g.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText)));
        foreach (DataGridViewRow row in g.Rows)
            sb.AppendLine(string.Join(";", row.Cells.Cast<DataGridViewCell>()
                .Select(c => (c.Value?.ToString() ?? "").Replace(";", ","))));

        // UTF8 BOM - Excel azərbaycan hərflərini düzgün göstərsin
        File.WriteAllText(dlg.FileName, sb.ToString(), new System.Text.UTF8Encoding(true));
        MessageBox.Show("Fayl yadda saxlanıldı.", "Export");
    }
}
