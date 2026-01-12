namespace Gymnasiearbete_bank;

public partial class ProfilePage : ContentPage
{
	public ProfilePage()
	{
		InitializeComponent();
	}
    private async void SavingsButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//SavingsPage");
    }
    private async void InvestingButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//InvestingPage");
    }
    private async void OversiktButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//CustomerHomePage");
    }
    private void OnThemeToggled(object sender, ToggledEventArgs e)
    {
        App.Current.UserAppTheme = e.Value ? AppTheme.Light : AppTheme.Dark;
    }
    private async void OnLoggOutButtonClicked(object sender, EventArgs e)
    {

        await Shell.Current.GoToAsync($"//Startside");
    }

}