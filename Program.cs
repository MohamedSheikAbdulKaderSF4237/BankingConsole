using BankingConsole;
using System;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;


//var bankingOperations = ServiceProvider.GetRequiredService<IBankingOperations>();
/*class Program
{
    static void Main(string[] args)
    {
        var serviceProvider = new ServiceCollection()

        .AddSingleton<IBankingOperations, BankingOperations>()
        .AddSingleton<MainMenu>()
        .BuildServiceProvider();

        var mainMenu = serviceProvider.GetRequiredService<MainMenu>();
        mainMenu.DisplayMenu();
    }
}*/

var serviceProvider = new ServiceCollection()

        .AddSingleton<IBankingOperations, BankingOperations>()
        .AddSingleton<MainMenu>()
        .BuildServiceProvider();

var mainMenu = serviceProvider.GetRequiredService<MainMenu>();
mainMenu.DisplayMenu();