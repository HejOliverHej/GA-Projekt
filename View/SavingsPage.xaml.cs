namespace Gymnasiearbete_bank;

public partial class SavingsPage : ContentPage
{
	public SavingsPage()
	{
		InitializeComponent();
	}
    private async void OversiktButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//CustomerHomePage");
    }
    private async void InvestingButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//InvestingPage");
    }
    private async void ProfileButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//ProfilePage");
    }
}