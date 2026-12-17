using AnbarSistemi.Forms;

namespace AnbarSistemi;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        using (var login = new frmLogin())
        {
            if (login.ShowDialog() != DialogResult.OK) return;
        }
        Application.Run(new frmMain());
    }
}
