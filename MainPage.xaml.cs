namespace HelloMAUIApp;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

	private void OnSayHelloClicked(object sender, EventArgs e)
	{
		string userName = NameEntry.Text;

		if (string.IsNullOrWhiteSpace(userName))
		{
			HelloLabel.Text = "Please enter your name!";
		}
		else
		{
			HelloLabel.Text = $"Hello {userName}!";
		}
	}
}
