
namespace MauiAppLogin
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            string? user_logged = null;

            MainPage = new Login();

            Task.Run(async () =>
            {
                user_logged = await SecureStorage.Default.GetAsync("user_logged");

                if(user_logged == null)
                {
                    MainPage = new Login();
                }
                else
                {
                    MainPage = new Protect();
                }
            });
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = base.CreateWindow(activationState);

            window.Width = 400;
            window.Height = 600;

            return window;
        }
    }
}
