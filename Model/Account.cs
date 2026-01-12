using Gymnasiearbete_bank.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gymnasiearbete_bank.Model
{
    class Account : BaseViewModel
    {

        private int balance;
        private string createdBy = string.Empty;
        private string accountName = string.Empty;
        


        public Account(int balance, string createdBy, string accountName)
        {
            Balance = balance;
            CreatedBy = createdBy;
            AccountName = accountName;
        }

        
        public int Balance
        {
            get { return balance; }

            set { balance = value; OnPropertyChanged(nameof(Balance)); }
        }
        
        public string CreatedBy
        {
            get { return createdBy; }

            set { createdBy = value; }
        }
        public string AccountName
        {
            get { return accountName; }

            set { accountName = value; OnPropertyChanged(nameof(AccountName)); }
        }
        public override string ToString() { return $"{AccountName} ({Balance:N0} kr)"; }
    }
}
