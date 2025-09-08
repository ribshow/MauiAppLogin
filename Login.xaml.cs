namespace MauiAppLogin;

public partial class Login : ContentPage
{
	public Login()
	{
		InitializeComponent();
	}

    private async void Button_Clicked(object sender, EventArgs e)
    {
		try
		{
			List<UserData> list_users = new()
			{
				new UserData()
				{
					User = "heryson",
					Password = "1234",
				},
				new UserData()
				{
					User = "paula",
					Password = "12345"
				}
			};

			UserData typed_data = new()
			{
				User = txt_user.Text,
				Password = txt_password.Text
			};

			// LINQ
			if (list_users.Any(i => (typed_data.User == i.User && typed_data.Password == i.Password)))
			{
				await SecureStorage.Default.SetAsync("user_logged", typed_data.User);

				App.Current.MainPage = new Protect();
			}
			else
			{
				throw new Exception("Usuário ou senha incorretos.");
			}
		}
		catch (Exception ex)
		{
			await DisplayAlert("Ops", ex.Message, "Fechar");
		}
    }
}