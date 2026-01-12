using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Input;
using Gymnasiearbete_bank.Model;


namespace Gymnasiearbete_bank.ViewModel
{
    internal class AccountDetailsViewModel : BaseViewModel, IQueryAttributable
    {
        public Account Account { get; private set; }

        private string _originalName;


        public string AccountName
        {
            get => Account?.AccountName ?? "";
            set
            {
                if (Account == null) return;
                Account.AccountName = value;
                OnPropertyChanged(nameof(AccountName));
            }
        }

        public int Balance
        {
            get => Account?.Balance ?? 0;
            set
            {
                if (Account == null) return;
                Account.Balance = value;
                OnPropertyChanged(nameof(Balance));
            }
        }

        public ICommand NewNameCommand { get; }
        public ICommand DepositCommand { get; }
        public ICommand DeleteCommand { get; }

        public ICommand DoneCommand { get; }

        public AccountDetailsViewModel()
        {
            NewNameCommand = new Command(async () => await Rename());
            DepositCommand = new Command(async () => await Deposit());
            DeleteCommand = new Command(async () => await Delete());
            DoneCommand = new Command(async () => await Done());

        }

        public async void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            string name = Uri.UnescapeDataString(query["name"] as string);

            string user = Preferences.Get("LoggedInUser", "");
            string key = $"Accounts_{user}";
            string json = Preferences.Get(key, "");

            if (string.IsNullOrWhiteSpace(json))
            {
                await Application.Current.MainPage.DisplayAlert("Fel", "Kunde inte läsa kontodata.", "OK");
                return;
            }

            var accounts = JsonSerializer.Deserialize<List<Account>>(json);

            if (accounts == null)
            {
                await Application.Current.MainPage.DisplayAlert("Fel", "Kontolistan är tom eller korrupt.", "OK");
                return;
            }

            Account = accounts.FirstOrDefault(a => a.AccountName == name);
            _originalName = Account.AccountName;


            if (Account == null)
            {
                await Application.Current.MainPage.DisplayAlert("Fel", $"Konto '{name}' hittades inte.", "OK");
                return;
            }
            OnPropertyChanged(nameof(AccountName));
            OnPropertyChanged(nameof(Balance));
        }


        private async Task Rename()
        {
            string newName = await Application.Current.MainPage.DisplayPromptAsync("Byt namn", "Nytt kontonamn:");
            if (!string.IsNullOrEmpty(newName))
            {
                Account.AccountName = newName;
                Save();
                OnPropertyChanged(nameof(AccountName));
            }
        }

        private async Task Deposit()
        {
            string input = await Application.Current.MainPage.DisplayPromptAsync("Insättning", "Belopp:");
            if (int.TryParse(input, out int amount))
            {
                Account.Balance += amount;
                Save();
                OnPropertyChanged(nameof(Balance));
            }
        }

        private async Task Delete()
        {
            bool confirm = await Application.Current.MainPage.DisplayAlert("Ta bort konto", "Är du säker?", "Ja", "Nej");
            if (confirm)
            {
                string user = Preferences.Get("LoggedInUser", "");
                string key = $"Accounts_{user}";
                string json = Preferences.Get(key, "");

                var accounts = JsonSerializer.Deserialize<List<Account>>(json);
                accounts.RemoveAll(a => a.AccountName == Account.AccountName & a.CreatedBy == Account.CreatedBy);


                Preferences.Set(key, JsonSerializer.Serialize(accounts));

            //    var testJson = Preferences.Get(key, ""); await Application.Current.MainPage.DisplayAlert("fel", testJson, "OK");

                await Shell.Current.GoToAsync("//CustomerHomePage?refresh=true");

            }
        }

        private void Save()
        {
            string user = Preferences.Get("LoggedInUser", "");
            string key = $"Accounts_{user}";
            string json = Preferences.Get(key, "");

            var accounts = JsonSerializer.Deserialize<List<Account>>(json);

            if (accounts == null || Account == null)
                return;

            var existing = accounts.FirstOrDefault(a =>
                a.CreatedBy == Account.CreatedBy &&
                a.AccountName == _originalName);

            if (existing != null)
            {
                existing.Balance = Account.Balance;
                existing.AccountName = Account.AccountName;
            }

            _originalName = Account.AccountName;

            Preferences.Set(key, JsonSerializer.Serialize(accounts));
        }

        private async Task Done()
        {
            await Shell.Current.GoToAsync($"//CustomerHomePage");
        }

    }

}
