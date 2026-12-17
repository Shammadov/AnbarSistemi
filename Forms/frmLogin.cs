using AnbarSistemi.Data;

namespace AnbarSistemi.Forms;

public class frmLogin : Form
{
    readonly TextBox txtUser = new() { Left = 40, Top = 185, Width = 300, Font = new Font("Segoe UI", 12f) };
    readonly TextBox txtPass = new() { Left = 40, Top = 255, Width = 300, Font = new Font("Segoe UI", 12f), UseSystemPasswordChar = true };
    readonly Button btnLogin = UI.Btn("Daxil ol", UI.Accent, 40, 315, 300);

    public frmLogin()
    {
        Text = "Anbar sistemi - Giriş";
        ClientSize = new Size(380, 420);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.White;
        Font = UI.NormalFont;
        AcceptButton = btnLogin;
        btnLogin.Height = 42;

        var header = new Panel { Dock = DockStyle.Top, Height = 120, BackColor = UI.Dark };
        header.Controls.Add(new Label
        {
            Text = "ANBAR SİSTEMİ", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.White, Font = new Font("Segoe UI", 18f, FontStyle.Bold)
        });

        Controls.AddRange(new Control[]
        {
            header,
            new Label { Text = "İstifadəçi adı", Left = 40, Top = 160, Width = 300, ForeColor = UI.Gray },
            txtUser,
            new Label { Text = "Parol", Left = 40, Top = 230, Width = 300, ForeColor = UI.Gray },
            txtPass,
            btnLogin,
            new Label { Text = "Standart giriş: admin / admin123", Left = 40, Top = 375, Width = 300, ForeColor = UI.Gray, Font = new Font("Segoe UI", 8.5f) }
        });
        btnLogin.Click += (s, e) => DoLogin();
    }

    void DoLogin()
    {
        string hash = DataStore.Hash(txtPass.Text);
        var user = DataStore.Instance.Users.FirstOrDefault(u =>
            u.Username.Equals(txtUser.Text.Trim(), StringComparison.OrdinalIgnoreCase) && u.PasswordHash == hash);

        if (user == null)
        {
            MessageBox.Show("İstifadəçi adı və ya parol səhvdir!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtPass.Clear();
            return;
        }
        DataStore.CurrentUser = user;
        DialogResult = DialogResult.OK;
    }
}
