using BankingConsole;
using System;
using System.Security.Cryptography.X509Certificates;
class Program
{
    public static List<AccountHolderDetails> accountHolderslist = new List<AccountHolderDetails>();
    public static void Main(string[] args)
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
                        BankingOperations.ViewAllaccounts();
                        break;
                    }
                case 2:
                    {
                        Console.WriteLine("Enter Account Number:");
                        int accountNumber = Convert.ToInt32(Console.ReadLine());
                        BankingOperations.ViewBalance(accountNumber);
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
                        BankingOperations.TransferMoney(fromAccount, toAccount, amount);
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