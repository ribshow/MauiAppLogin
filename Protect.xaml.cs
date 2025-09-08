namespace MauiAppLogin;

public partial class Protect : ContentPage
{
	public Protect()
	{

        string? user_logged = null;

        InitializeComponent();

        Task.Run(async () =>
        {
            user_logged = await SecureStorage.Default.GetAsync("user_logged");
            lbl_welcome.Text = $"Bem-vindo(a) {user_logged}";
        });
	}

    private async void Button_Clicked(object sender, EventArgs e)
    {
        bool confirmation = await DisplayAlert("Tem Certeza?", "Sair do App?", "Sim", "Não");

        if(confirmation)
        {
            SecureStorage.Default.Remove("user_logged");
            App.Current.MainPage = new Login();
        }
    }
}