namespace InvestigacionComplementaria052430744
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new Ejercicio5());
        }

        
    }
}