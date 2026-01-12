using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gymnasiearbete_bank.Model
{
    public class Investment : INotifyPropertyChanged
    {




        public string coin;
        public int amountInvested;  
        public double priceAtPurchase;
        public DateTime date;
        public string accountName;


        public Investment(string coin, int amountInvested, double priceAtPurchase, DateTime date, string accountName)
        {
            Coin = coin;
            AmountInvested = amountInvested;
            PriceAtPurchase = priceAtPurchase;
            Date = date;
            AccountName = accountName;
        }
        public string Coin
        {
            get { return coin; }
            set { coin = value; }
        }
        public int AmountInvested
        {
            get { return amountInvested; }
            set { amountInvested = value; }
        }
        public double PriceAtPurchase
        {
            get { return priceAtPurchase; }
            set { priceAtPurchase = value; }
        }
        public DateTime Date
        {
            get { return date; }
            set { date = value; }
        }
        public string AccountName
        {
            get { return accountName; }
            set { accountName = value; }
        }
        private double _profitPercent; 
        public double ProfitPercent 
        { 
            get => _profitPercent; 
            set 
            { 
                _profitPercent = value;
                OnPropertyChanged(nameof(ProfitPercent));
            }
        }
        private double _sellPriceNow;
        public double SellPriceNow
        {
            get => _sellPriceNow;
            set
            {
                _sellPriceNow = value;
                OnPropertyChanged(nameof(SellPriceNow));
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }


}
