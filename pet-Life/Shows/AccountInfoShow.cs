using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace pet_GameInConsole;

public class AccountInfoShow
{
    public static async Task Show(Account account)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Account Information");

            Console.WriteLine(
                "\nSelect the desired menu item:\n" +
                "1 - All account info\n" +
                "2 - CREATE a character\n" +
                "3 - DELETE a character\n" +
                "4 - DELETE a account\n" +
                "0 - EXIT to main menu");

            switch (Console.ReadLine())
            {
                case "1":
                    await AllInfoAccountShow.Show(account);
                    break;
                case "2":
                    await CreateCharacterShow.Show(account);
                    break;
                case "3":
                    Console.WriteLine("Empty");
                    break;
                case "4":
                    await AccountServices.DeleteAccount(account.Id);
                    break;
                case "0":
                    await MainMenuView.Show();
                    break;
                default:
                    Console.WriteLine("Uncorrected value!");
                    Console.ReadKey();
                    break;
            }
        }
    }
}
