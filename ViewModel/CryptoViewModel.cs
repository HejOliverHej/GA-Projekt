

using Gymnasiearbete_bank.Model;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows.Input;

namespace Gymnasiearbete_bank.ViewModel
{
    class CryptoViewModel : BaseViewModel
    {

        string user = Preferences.Get("LoggedInUser", "");

        private readonly HttpClient _httpClient = new HttpClient();

        private CancellationTokenSource _cts;



        public ObservableCollection<Account> AccountsList { get; set; } = new();

        public ObservableCollection<Investment> Investments { get; set; } = new();







        private string _investingAmount;
        public string InvestingAmount
        {
            get => _investingAmount;
            set
            {                
                    _investingAmount = value;
                    OnPropertyChanged(nameof(InvestingAmount));
            }
        }


        private Account _selectedAccount;
        
        public Account SelectedAccount 
        { 
            get => _selectedAccount; 
            set {
                _selectedAccount = value; 
                OnPropertyChanged(nameof(SelectedAccount)); 
                OnPropertyChanged(nameof(Balance)); 
            } 
        }


        public double Balance => SelectedAccount?.Balance ?? 0;

        private string _buyLabelText;
        public string BuyLabelText
        {
            get => _buyLabelText;
            set
            {
                _buyLabelText = value;
                OnPropertyChanged(nameof(BuyLabelText));
            }
        }

        private string _sellLabelText;
        public string SellLabelText
        {
            get => _sellLabelText;
            set
            {
                _sellLabelText = value;
                OnPropertyChanged(nameof(SellLabelText));
            }
        }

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


        private string _investName = "Investera i bitcoin";

        public string InvestName
        {
            get => _investName;
            set
            {
                _investName = value;
                OnPropertyChanged(nameof(InvestName));
            }
        }

        

        public ICommand LoadPricesCommand { get; }

        public List<int> DaysOptions { get; } = new() { 1, 7, 30, 90, 180, 365 };

        private int _selectedDays = 7;
        public int SelectedDays
        {
            get => _selectedDays;
            set
            {
                _selectedDays = value;
                OnPropertyChanged(nameof(SelectedDays));
                LoadPricesCommand.Execute(null);
            }
        }

        public List<string> CoinOptions { get; } = new() {"bitcoin", "ethereum", "pax-gold"};

        private string _selectedCoin = "bitcoin";
        public string SelectedCoin
        {
            get => _selectedCoin;
            set
            {
                _selectedCoin = value;
                OnPropertyChanged(nameof(SelectedCoin));
                LoadPricesCommand.Execute(null);
                
            }
        }

        private IEnumerable<ISeries> _series;

        public IEnumerable<ISeries> Series
        {
            get => _series;
            set
            {
                _series = value;
                OnPropertyChanged(nameof(Series));
            }
        }

        private IEnumerable<Axis> _xAxes;

        public IEnumerable<Axis> XAxes
        {
            get => _xAxes;
            set
            {
                _xAxes = value;
                OnPropertyChanged(nameof(XAxes));
            }
        }

        private IEnumerable<Axis> _yAxes;
        

        public IEnumerable<Axis> YAxes
        {
            get => _yAxes;
            set
            {
                _yAxes = value;
                OnPropertyChanged(nameof(YAxes));
            }
        }

        public ICommand InvestingButtonCommand { get; }

        public ICommand LookAtInvestmentsButtonCommand { get; }

        public CryptoViewModel()
        {
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("GymnasiearbeteBankApp/1.0");

            LoadAccounts();
            SelectedAccount = AccountsList.FirstOrDefault();

            LoadPricesCommand = new Command(async () => await LoadCryptoPrices());
            Task.Run(async () => await LoadCryptoPrices());

            InvestingButtonCommand = new Command(async () => await InvestCommand());

            LookAtInvestmentsButtonCommand = new Command( async () => await LookAtInvestmentsCommand());

            LoadInvestments();
        }

        public async Task LoadCryptoPrices()
        {


            _cts?.Cancel();
            _cts = new CancellationTokenSource();

            try
            {
                await Task.Delay(1000, _cts.Token);
            }
            catch
            {
                return;
            }
            string url = $"https://api.coingecko.com/api/v3/coins/{SelectedCoin}/market_chart?vs_currency=sek&days={SelectedDays}";
            var httpResponse = await _httpClient.GetAsync(url);

            if (httpResponse.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "För många förfrågningar",
                    "Du hämtar data för snabbt. Vänta några sekunder och försök igen.",
                    "OK"
                );
                return;
            }

            var response = await httpResponse.Content.ReadAsStringAsync();
         //  await Application.Current.MainPage.DisplayAlert("fel", $"{response}", "ok");
            var jsonDoc = JsonDocument.Parse(response);
            var prices = jsonDoc.RootElement.GetProperty("prices");

            


            var values = new List<double>();
            var dates = new List<string>();

            foreach (var pricePoint in prices.EnumerateArray())
            {
                long timestamp = pricePoint[0].GetInt64();
                double price = pricePoint[1].GetDouble();

                var date = DateTimeOffset.FromUnixTimeMilliseconds(timestamp).DateTime;

                values.Add(price);
                if (SelectedDays == 1)
                    dates.Add(date.ToString("HH:mm"));
                else
                    dates.Add(date.ToString("dd MMM"));


            }
            var roundedValues = new List<double>();

            foreach(var v in values)
            {
                roundedValues.Add(Math.Round(v));
            }


            Series = new ISeries[]
            {
                new LineSeries<double>
                {
                    Values = roundedValues,
                    Name = "Bitcoin",
                    Stroke = new SolidColorPaint(SKColors.Green) { StrokeThickness = 2 },
                    Fill = null


                }
            };

            XAxes = new Axis[]
            {
                new Axis
                {
                    Labels = dates.ToArray(),
                    Name = "Datum",
                    
                }
            };

            YAxes = new Axis[]
            {
                new Axis
                {
                    Name = "Pris (SEK)",
                    Labeler = value => value.ToString("N0") + " kr"
                }
            };

            

            switch (SelectedCoin)
            {
                case "bitcoin":
                    InvestName = "Investera i Bitcoin: ";
                    break;

                case "ethereum":
                    InvestName = "Invester i Ethereum: ";
                    break;
                case "pax-gold":
                    InvestName = "Investera i Pax-Gold: ";
                    break;
            }

            await LoadCurrentPrice();


        }

        public async Task LoadCurrentPrice()
        {
            string url = $"https://api.coingecko.com/api/v3/simple/price?ids={SelectedCoin}&vs_currencies=sek";


            try
            {
                var response = await _httpClient.GetStringAsync(url);

                var json = JsonDocument.Parse(response);

                // Kontrollera om API:t returnerar ett fel
                if (json.RootElement.TryGetProperty("status", out var status))
                {
                    var errorMessage = status.GetProperty("error_message").GetString();
                    await Application.Current.MainPage.DisplayAlert("API-fel", errorMessage, "OK");
                    return;
                }



                CurrentPrice = json.RootElement.GetProperty(SelectedCoin).GetProperty("sek").GetDouble();

                BuyLabelText = $"Köp: {CurrentPrice} kr";
                SellLabelText = $"Sälj: {CurrentPrice} kr";
                OnPropertyChanged(nameof(Balance));
            }
            catch (Exception ex)
            {
                
                await Application.Current.MainPage.DisplayAlert("Fel", $"Kunde inte hämta pris: {ex.Message}", "OK");
            }
            

        }
        public void LoadAccounts()
        {
            if (string.IsNullOrEmpty(user)) return;

            string key = $"Accounts_{user}";
            string json = Preferences.Get(key, "");

            if (!string.IsNullOrEmpty(json))
            {
                var loaded = JsonSerializer.Deserialize<List<Account>>(json);
                AccountsList.Clear();
                foreach (var acc in loaded)
                    AccountsList.Add(acc);


                if (SelectedAccount == null)
                    SelectedAccount = AccountsList.FirstOrDefault();
            }
        }

        private async Task InvestCommand()
        {
            if (!int.TryParse(InvestingAmount, out int amount) || amount <= 0)
            {
                await ShowError("Något blev fel med valet av belopp");
                return;
            }
            if(amount > SelectedAccount.Balance)
            {
               await ShowError("Du kan inte investera mer än vad du har på kontot, om du vill investera mer kan du överföra mer pengar till det valda kontot");
                return;
            }
            else { SelectedAccount.Balance -= amount; }
               
            SaveAccounts();

            var investment = new Investment ( SelectedCoin, amount, CurrentPrice, DateTime.Now, SelectedAccount.AccountName );
            
            Investments.Add(investment); 
            SaveInvestments();

            OnPropertyChanged(nameof(Balance));
            InvestingAmount = string.Empty;
            await Application.Current.MainPage.DisplayAlert("Du Investerade",$"Du investerade {amount:N0} kr från {SelectedAccount.AccountName}.","ok");


        }

        public async Task ShowError(string message)
        {
            await Application.Current.MainPage.DisplayAlert("Fel", message, "OK");
        }

        private void SaveAccounts()
        {
            if (string.IsNullOrEmpty(user)) return;

            string key = $"Accounts_{user}";
            string json = JsonSerializer.Serialize(AccountsList.ToList());
            Preferences.Set(key, json);
        }

        public async Task LookAtInvestmentsCommand()
        {

            await Shell.Current.GoToAsync($"//LookAtInvestments");
        }
        private void SaveInvestments()
        {
            string user = Preferences.Get("LoggedInUser", "");
            string key = $"Investments_{user}";
            string json = JsonSerializer.Serialize(Investments.ToList());
            Preferences.Set(key, json);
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
        }



    }
}
