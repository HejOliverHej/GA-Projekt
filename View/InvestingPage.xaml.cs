using Gymnasiearbete_bank.ViewModel;

namespace Gymnasiearbete_bank;

public partial class InvestingPage : ContentPage
{
	public InvestingPage()
	{
		InitializeComponent();
	}
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is CryptoViewModel vm)
        {
            vm.LoadAccounts();
            vm.LoadInvestments();
            vm.LoadPricesCommand.Execute(null);

            await vm.LoadCryptoPrices();
        }
    }

    private async void OversiktButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//CustomerHomePage");
    }
    private async void SavingsButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//SavingsPage");
    }
    private async void ProfileButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//ProfilePage");
    }

    

}