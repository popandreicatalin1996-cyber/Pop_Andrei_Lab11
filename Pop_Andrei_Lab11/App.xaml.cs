using Pop_Andrei_Lab11.Data;

namespace Pop_Andrei_Lab11
{
    public partial class App : Application
    {
        public static ShoppingListDatabase Database { get; private set; }

        public App()
        {
            InitializeComponent();

            Database = new ShoppingListDatabase(new RestService());

            MainPage = new AppShell();
        }
    }
}