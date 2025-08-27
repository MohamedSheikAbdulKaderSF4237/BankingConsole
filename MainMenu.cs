using BankingConsole;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingConsole
{ 

    public class MainMenu
    {
        private readonly IBankingOperations _bankingOperations;

        public MainMenu(IBankingOperations bankingOperations)
        {
            _bankingOperations = bankingOperations;
        }

        
        public static List<AccountHolderDetails> accountHolderslist = new List<AccountHolderDetails>();
        public void DisplayMenu()
        {
            accountHolderslist.Add(new AccountHolderDetails(1001, "Alice", 5000));
            accountHolderslist.Add(new AccountHolderDetails(1002, "Bob", 3000));
            accountHolderslist.Add(new AccountHolderDetails(1003, "Charlie", 7000));

            int menuChoice = 0;

            Console.WriteLine("=====Payment Service=====");
            do
            {
                Console.WriteLine("1. View All Accounts");
                Console.WriteLine("2. View Balance");
                Console.WriteLine("3. Transfer Money");
                Console.WriteLine("4. Exit");

                menuChoice = Convert.ToInt32(Console.ReadLine());

                switch (menuChoice)
                {
                    case 1:
                        {
                            _bankingOperations.ViewAllaccounts();
                            break;
                        }
                    case 2:
                        {
                            Console.WriteLine("Enter Account Number:");
                            int accountNumber = Convert.ToInt32(Console.ReadLine());

                            _bankingOperations.ViewBalance(accountNumber);
                            break;
                        }
                    case 3:
                        {
                            Console.WriteLine("Enter from account:");
                            int fromAccount = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Enter to account:");
                            int toAccount = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Enter Amount:");
                            double amount = Convert.ToDouble(Console.ReadLine());
                           _bankingOperations.TransferMoney(fromAccount, toAccount, amount);
                            break;
                        }
                    case 4:
                        {
                            Console.WriteLine("Thank you");
                            break;
                        }

                }
            }
            while (menuChoice != 4);

        }
    }
}
