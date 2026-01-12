using Gymnasiearbete_bank.Model;
using System.Text.Json;

namespace Gymnasiearbete_bank;
[QueryProperty(nameof(Användartyp), "typ")]

public partial class Logginside : ContentPage
{
    public string Användartyp
    {
        get => _användartyp;
        set
        {
            _användartyp = value;
            loginLabel.Text = $"Logga in som {value}";
        }
    }

    private string _användartyp;
    public Logginside()
	{
		InitializeComponent();
	}
    protected override void OnAppearing()
    {
        base.OnAppearing();
        loginLabel.Text = $"Logga in som {Användartyp}";
    }
    private async void Logginbtn_Clicked(object sender, EventArgs e)
    {
        string username = UsernameEntry.Text;
        string password = PasswordEntry.Text;
        PasswordEntry.Text = string.Empty;
        UsernameEntry.Text = string.Empty;

        if(Användartyp == "Admin" || username == "nimda" || password == "nimda")
        {
            await Shell.Current.GoToAsync("//AdminHomePage");
            return;
        }
        string existingList = Preferences.Get("UserList", string.Empty);

        List<User> users;

        if (string.IsNullOrEmpty(existingList))
        {
            users = new List<User>();
        }
        else
        {
            users = JsonSerializer.Deserialize<List<User>>(existingList);
        }


        User match = null;

        foreach (User user in users)
        {
            if (user.Username == username && user.Password == password)
            {
                match = user;
                break; 
            }
        }

        if (match != null)
        {
            Preferences.Set("LoggedInUser", username);
            await DisplayAlert("Inloggad", $"Välkommen tillbaka, {username}!", "OK");
            await Shell.Current.GoToAsync("//CustomerHomePage"); 
        }
        else
        {
            await DisplayAlert("Fel", "Fel användarnamn eller lösenord.", "OK");
        }

    }

    private async void Onbackbuttonclicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//Startside");
    }
    private async void SignInbtn(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//SignInPage");
    }
}