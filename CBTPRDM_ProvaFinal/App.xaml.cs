// Autores: Adriano Junior de Souza Almeida e Arthur Lanzilotti Farjanes

using CBTPRDM_ProvaFinal.Data;

namespace CBTPRDM_ProvaFinal
{
    public partial class App : Application
    {
        private static LivroDatabase? _database;

        public static LivroDatabase Database => _database ??= new LivroDatabase();

        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new MainPage())
            {
                BarBackgroundColor = Color.FromArgb("#1E3A8A"),
                BarTextColor = Colors.White
            };
        }
    }
}