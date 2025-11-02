namespace TallerS1_Jgualotuna
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Iniciar con Login (sin conflictos)
            MainPage = new NavigationPage(new Views.Login());
        }
    }
}
