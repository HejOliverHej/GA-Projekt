using System.Collections.ObjectModel;
using System.Text.Json;
using Gymnasiearbete_bank.Model;

namespace Gymnasiearbete_bank.ViewModel
{
    internal class AdminInfoViewModel
    {
        public ObservableCollection<AdminInfo> Users { get; set; } = new();

        public AdminInfoViewModel()
        {
            LoadAllUsers();
        }

        private void LoadAllUsers()
        {
            string json = Preferences.Get("UserList", "");
            if (string.IsNullOrEmpty(json))
                return;

            var allUsers = JsonSerializer.Deserialize<List<User>>(json);

            foreach (var user in allUsers)
            {
                string key = $"Accounts_{user.Username}";
                string accountsJson = Preferences.Get(key, "");

                List<Account> accounts = new();

                if (!string.IsNullOrEmpty(accountsJson))
                    accounts = JsonSerializer.Deserialize<List<Account>>(accountsJson);

                Users.Add(new AdminInfo
                {
                    Username = user.Username,
                    Accounts = accounts,
                    AccountCount = accounts.Count,
                    TotalBalance = accounts.Sum(a => a.Balance)
                });
            }
        }
    }
}
