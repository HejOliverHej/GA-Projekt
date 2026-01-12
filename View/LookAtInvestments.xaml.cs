using Gymnasiearbete_bank.ViewModel;

namespace Gymnasiearbete_bank;

public partial class LookAtInvestments : ContentPage
{
	public LookAtInvestments()
	{
		InitializeComponent();
	}
    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is InvestmentViewModel vm)
            vm.LoadInvestments();
    }
}