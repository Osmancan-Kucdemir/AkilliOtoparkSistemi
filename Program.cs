namespace AkilliOtoparkSistemi;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
        {
            MessageBox.Show(
                $"Beklenmeyen bir uygulama hatası oluştu:\n\n{e.Exception.Message}",
                "Uygulama Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        };

        ApplicationConfiguration.Initialize();
        Application.Run(new GirisForm());
    }
}
