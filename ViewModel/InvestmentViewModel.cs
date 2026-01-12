
using Gymnasiearbete_bank.Model;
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
    public class InvestmentViewModel : BaseViewModel
    {
        public ObservableCollection<Investment> Investments { get; set; }

        private readonly HttpClient _httpClient = new HttpClient();


        public ICommand SellCommand { get; }

        public ICommand BackToCryptoCommand { get; }

        private double _currentPrice;
        public double CurrentPrice
        {
            get => _currentPrice;
            set
            {
                _currentPrice = value;
                OnPropertyChanged(nameof(CurrentPrice));
            }
        }
        private double _profitPerUnit;
        public double ProfitPerUnit
        {
            get => _profitPerUnit;
            set
            {
                _profitPerUnit = value;
                OnPropertyChanged(nameof(ProfitPerUnit));
            }
        }

        public InvestmentViewModel()
        {

            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("GymnasiearbeteBankApp/1.0");

            LoadInvestments();

            _ = InitializeAsync();

           // Task.Run(async () => await CalculateAllProfits());

            SellCommand = new Command<Investment>(async (inv) => await SellInvestment(inv));

            BackToCryptoCommand = new Command(async () => await BackToCryptoCommands());


        }

        private async Task InitializeAsync() 
        { 
           try 
            { 
                await CalculateAllProfits(); 
            } 
            catch (Exception ex) { 
                await Application.Current.MainPage.DisplayAlert("Fel", $"Kunde inte beräkna vinster: {ex.Message}", "OK");
            }
        }
        
        
        
        
        public void LoadInvestments()
        {
            string user = Preferences.Get("LoggedInUser", "");
            string key = $"Investments_{user}";
            string json = Preferences.Get(key, "");

            if (!string.IsNullOrEmpty(json))
            {
                var list = JsonSerializer.Deserialize<List<Investment>>(json);
                Investments = new ObservableCollection<Investment>(list);
            }
            else
            {
                Investments = new ObservableCollection<Investment>();
            }
            OnPropertyChanged(nameof(Investments));


        }

        private async Task SellInvestment(Investment inv)
        {
            if (inv == null)
                return;

            string user = Preferences.Get("LoggedInUser", "");
            string accountKey = $"Accounts_{user}";
            string investmentsKey = $"Investments_{user}";

            string accountsJson = Preferences.Get(accountKey, "");
            var accounts = JsonSerializer.Deserialize<List<Account>>(accountsJson);

            var account = accounts.FirstOrDefault(a => a.AccountName == inv.AccountName);
            if (account == null)
            {
                await Application.Current.MainPage.DisplayAlert("Fel", "Konto hittades inte.", "OK");
                return;
            }

            double currentPrice = await LoadCurrentPrice(inv.Coin);

            double profitPerUnit = currentPrice / inv.PriceAtPurchase;
            double totalProfit = profitPerUnit * inv.AmountInvested;

            int roundedProfit = (int)Math.Round(totalProfit);

            account.Balance += roundedProfit;

            Preferences.Set(accountKey, JsonSerializer.Serialize(accounts));

            Investments.Remove(inv);
            Preferences.Set(investmentsKey, JsonSerializer.Serialize(Investments.ToList()));

            string resultText = profitPerUnit >= 0
                ? $"Du tjänade {totalProfit:N0} kr!"
                : $"Du förlorade {Math.Abs(totalProfit):N0} kr.";

            await Application.Current.MainPage.DisplayAlert(
                "Försäljning genomförd",
                $"{resultText}\nDu fick tillbaka {roundedProfit:N0} kr till kontot {account.AccountName}.",
                "OK"
            );
        }

        private async Task LoadProfits(Investment inv)
        {
            double currentPrice = await LoadCurrentPrice(inv.Coin);
            double profitPerUnit = currentPrice - inv.PriceAtPurchase;
            double totalProfit = profitPerUnit * inv.AmountInvested;


            inv.ProfitPercent = ((currentPrice - inv.PriceAtPurchase) / inv.PriceAtPurchase) * 100;
            inv.SellPriceNow = currentPrice;

        }
        private async Task CalculateAllProfits() {

            if (Investments == null || Investments.Count == 0) return;

            
            foreach (var inv in Investments)
            {
                try
                {
                    await LoadProfits(inv);
                }
                catch { }
                
            }
            OnPropertyChanged(nameof(Investments));
        }


        private async Task<double> LoadCurrentPrice(string coin)
        {
            string url = $"https://api.coingecko.com/api/v3/simple/price?ids={coin}&vs_currencies=sek";

            try
            {
                var response = await _httpClient.GetStringAsync(url);

                var json = JsonDocument.Parse(response);

                if (json.RootElement.TryGetProperty("status", out var status))
                {
                    var errorMessage = status.GetProperty("error_message").GetString();
                    await Application.Current.MainPage.DisplayAlert("API-fel", errorMessage, "OK");
                    return 0;
                }

                return json.RootElement.GetProperty(coin).GetProperty("sek").GetDouble();
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Fel", $"Kunde inte hämta pris: {ex.Message}", "OK");
                return 0;
            }
        }


        public async Task BackToCryptoCommands()
        {
            await Shell.Current.GoToAsync($"//InvestingPage");

        }
    }
}
