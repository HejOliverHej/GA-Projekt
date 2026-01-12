using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gymnasiearbete_bank.Model
{
    internal class AdminInfo
    {
        
            public string Username { get; set; }
            public int AccountCount { get; set; }
            public int TotalBalance { get; set; }
            public List<Account> Accounts { get; set; }
        

    }
}
