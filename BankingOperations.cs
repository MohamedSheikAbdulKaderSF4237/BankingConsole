using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace BankingConsole
{
    public class BankingOperations
    {
       
        public static void ViewAllaccounts()
        {
           for(int i = 0;i < Program.accountHolderslist.Count; i++)
            {
                Console.WriteLine($"Account Number: "+Program.accountHolderslist[i].accountNumber);
                Console.WriteLine($"Account Holder Name: "+ Program.accountHolderslist[i].accountHolderName);
                Console.WriteLine($"Account Balance:" +Program.accountHolderslist[i].accountBalance);
                Console.WriteLine("--------------------------------------------------");
            }
        }

        public static void ViewBalance(int accountNumber)
        {
            int flag = 0;
            foreach(var account in Program.accountHolderslist)
            {
                if(account.accountNumber == accountNumber)
                {
                    Console.WriteLine($"Account Balance for Account Number {accountNumber} is {account.accountBalance}");
                    flag = 1;
                }
            }
            if(flag == 0)
            {
                Console.WriteLine("Account not found.");
            }

        }
        public static void TransferMoney(int fromAccount, int toAccount, double amount)
        {
            AccountHolderDetails sender = null;
            AccountHolderDetails receiver = null;

            foreach (var account in Program.accountHolderslist)
            {
                if (account.accountNumber == fromAccount)
                {
                    sender = account;
                }
                else if (account.accountNumber == toAccount)
                {
                    receiver = account;
                }
            }
            if (sender == null)
            {
                Console.WriteLine("Sender account not found.");
            }
            if (receiver == null)
            {
                Console.WriteLine("Receiver account not found.");
            }
            if (sender.accountBalance < amount)
            {
                Console.WriteLine("Insufficient balance in sender's account.");
            }
            sender.accountBalance -= amount;
            receiver.accountBalance += amount;
            Console.WriteLine($"Transfer successfull {amount} moved from {sender.accountHolderName} to {receiver.accountHolderName}.");
        }
    }
}
