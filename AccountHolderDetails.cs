using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingConsole
{
        public class AccountHolderDetails
    {
        public int accountNumber;
        public string accountHolderName;
        public double accountBalance;

        public AccountHolderDetails(int accountNumber, string accountHolderName, double accountBalance)
        {
            this.accountNumber = accountNumber;
            this.accountHolderName = accountHolderName;
            this.accountBalance = accountBalance;
        }

    }
}
