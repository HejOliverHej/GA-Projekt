namespace Gymnasiearbete_bank;

public partial class Startside : ContentPage
{
	public Startside()
	{
		InitializeComponent();
	}
    private async void OnButtonClicked(object sender, EventArgs e)
	{
        if (sender is Button button)
        {
            string userType = button.Text; 
            await Shell.Current.GoToAsync($"//Logginside?typ={userType}");
        }
    }
}