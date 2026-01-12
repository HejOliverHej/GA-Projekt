using Gymnasiearbete_bank.Model;
using Microcharts;
using Microsoft.Maui.Controls.Shapes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Input;



namespace Gymnasiearbete_bank.ViewModel
{


    internal class AccountsViewModel : IQueryAttributable
    {




        public ObservableCollection<Account> Accounts { get; set; } = new();

        public ICommand MakeAccountCommand { get; }
        public ICommand EditCommand { get; }

        

        private string LoggedInUser => Preferences.Get("LoggedInUser", "");

        public AccountsViewModel()
        {
            MakeAccountCommand = new Command(async () => await MakeAccount());
            EditCommand = new Command<Account>(async (account) => await EditAccount(account));
            LoadAccounts();

        }



        private async Task MakeAccount()
        {
            string name = await Application.Current.MainPage.DisplayPromptAsync("Nytt konto", "Skriv kontonamn:");
            if (!string.IsNullOrEmpty(name))
            {
                var newAccount = new Account(1000, LoggedInUser, name);
                Accounts.Add(newAccount);
                SaveAccounts();
            }
        }

        private async Task EditAccount(Account account)
        {
            await Shell.Current.GoToAsync($"//AccountDetailsPage?name={account.AccountName}");
        }


        private void SaveAccounts()
        {
            if (string.IsNullOrEmpty(LoggedInUser)) return;

            string key = $"Accounts_{LoggedInUser}";
            string json = JsonSerializer.Serialize(Accounts.ToList());
            Preferences.Set(key, json);
        }

        public void LoadAccounts()
        {
            if (string.IsNullOrEmpty(LoggedInUser)) return;

            string key = $"Accounts_{LoggedInUser}";
            string json = Preferences.Get(key, "");
            if (!string.IsNullOrEmpty(json))
            {
                var loaded = JsonSerializer.Deserialize<List<Account>>(json);
                Accounts.Clear();
                foreach (var account in loaded)
                    Accounts.Add(account);
            }
        }
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.ContainsKey("refresh"))
                LoadAccounts();
        }

    }
}
