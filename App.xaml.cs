namespace lgavidiaS2
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Arranque en Login
            return new Window(new NavigationPage(new Views.LoginPage()));
        }
    }

}