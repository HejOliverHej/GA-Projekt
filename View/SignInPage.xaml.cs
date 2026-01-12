using Gymnasiearbete_bank.Model;
using System.Text.Json;

namespace Gymnasiearbete_bank;

public partial class SignInPage : ContentPage
{
	public SignInPage()
	{
		InitializeComponent();
	}

    private async void SignInbtn_Clicked(object sender, EventArgs e)
    {
        string Username = UsernameEntry.Text;
        string Password = PasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            await DisplayAlert("Fel", "Fyll i både användarnamn och lösenord.", "OK");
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


        bool usernameExists = false;

        foreach (User user in users)
        {
            if (user.Username == Username)
            {
                usernameExists = true;
                break; 
            }
        }

        if (usernameExists)
        {
            await DisplayAlert("Fel", "Användarnamnet är redan registrerat.", "OK");
            return;
        }

        users.Add(new User(Username, Password));
        


        string json = JsonSerializer.Serialize(users);
        Preferences.Set("UserList", json);

        await DisplayAlert("Konto skapat", $"Välkommen {Username}!", "OK");
        await Shell.Current.GoToAsync("//Logginside");
    }
    private async void Onbackbuttonclicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//Logginside");
    }

}