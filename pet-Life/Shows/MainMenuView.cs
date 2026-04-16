using System;
using System.Collections.Generic;
using System.Text;

namespace pet_GameInConsole;

public class MainMenuView
{
    public static async Task Show()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Welcome!");

            Console.WriteLine(
                "\nSelect the desired menu item:\n" +
                "1 - Authorization\n" +
                "2 - Registration\n" +
                "0 - EXIT");

            switch (Console.ReadLine())
            {
                case "1":
                    await Authorization.Show();
                    break;
                case "2":
                    await Registration.Show();
                    break;
                case "0":
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Uncorrected value!");
                    Console.ReadKey();
                    break;
            }
        }

    }
}

