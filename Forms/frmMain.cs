using AnbarSistemi.Data;

namespace AnbarSistemi.Forms;

public class frmMain : Form
{
    readonly Panel host = new() { Dock = DockStyle.Fill, BackColor = UI.Bg, Padding = new Padding(25) };
    readonly List<Button> navButtons = new();

    public frmMain()
    {
        Text = "Anbar İdarəetmə Sistemi";
        Font = UI.NormalFont;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1100, 650);

        var sidebar = new Panel { Dock = DockStyle.Left, Width = 210, BackColor = UI.Dark };

        var pages = new (string text, Func<Form> create)[]
        {
            ("Ana səhifə", () => new frmDashboard()),
            ("Məhsullar", () => new frmProducts()),
            ("Kataloq (kateqoriyalar)", () => new frmCatalog()),
            ("Mədaxil (daxil olan)", () => new frmStock("Mədaxil")),
            ("Məxaric (çıxan)", () => new frmStock("Məxaric")),
            ("Hesabatlar", () => new frmReports())
        };

        // Aşağı hissə
        var lblUser = new Label
        {
            Dock = DockStyle.Bottom, Height = 45, ForeColor = Color.Silver, TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(20, 0, 0, 0),
            Text = $"{DataStore.CurrentUser?.Username} ({DataStore.CurrentUser?.Role})"
        };
        var exit = NavButton("Çıxış");
        exit.Dock = DockStyle.Bottom;
        exit.Click += (s, e) => Close();
        sidebar.Controls.Add(lblUser);
        sidebar.Controls.Add(exit);

        // Menyu düymələri (əks ardıcıllıqla əlavə olunur ki, yuxarıdan aşağı düzgün çıxsın)
        foreach (var (text, create) in pages.Reverse())
        {
            var b = NavButton(text);
            b.Click += (s, e) => Open(create(), b);
            sidebar.Controls.Add(b);
            navButtons.Insert(0, b);
        }

        sidebar.Controls.Add(new Label
        {
            Text = "ANBAR", Dock = DockStyle.Top, Height = 80, ForeColor = Color.White,
            Font = new Font("Segoe UI", 18f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter
        });

        Controls.Add(host);
        Controls.Add(sidebar);

        Load += (s, e) => navButtons[0].PerformClick();
    }

    static Button NavButton(string text)
    {
        var b = new Button
        {
            Text = text, Dock = DockStyle.Top, Height = 48, FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White, BackColor = UI.Dark, TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(18, 0, 0, 0), Font = UI.NormalFont, Cursor = Cursors.Hand
        };
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = UI.Hex("#374151");
        return b;
    }

    // Formanı sağ paneldə göstərir
    void Open(Form f, Button active)
    {
        foreach (var old in host.Controls.OfType<Form>().ToList())
        {
            old.Close();
            host.Controls.Remove(old);
        }
        foreach (var b in navButtons) b.BackColor = UI.Dark;
        active.BackColor = UI.Accent;

        f.TopLevel = false;
        f.FormBorderStyle = FormBorderStyle.None;
        f.Dock = DockStyle.Fill;
        host.Controls.Add(f);
        f.Show();
    }
}
