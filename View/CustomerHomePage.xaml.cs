using Gymnasiearbete_bank.Model;
using Gymnasiearbete_bank.ViewModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;

namespace Gymnasiearbete_bank;

public partial class CustomerHomePage : ContentPage
{
    public CustomerHomePage()
    {
        InitializeComponent();
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is AccountsViewModel vm)
            vm.LoadAccounts();
    }


    private async void SavingsButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//SavingsPage");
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