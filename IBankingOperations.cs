using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingConsole
{
    public interface IBankingOperations
    {
        void ViewAllaccounts();
        void ViewBalance(int accountNumber);
        void TransferMoney(int fromAccount, int toAccount, double amount);
    }
}
