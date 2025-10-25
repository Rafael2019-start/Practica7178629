namespace Practica7178629
{
    public partial class App : Application
    {
        public App(AppShell appShell)  // ✅ Inyectar AppShell
        {
            InitializeComponent();
            MainPage = appShell;
        }
    }
}
