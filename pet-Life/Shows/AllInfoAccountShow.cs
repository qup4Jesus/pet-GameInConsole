using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Text;

namespace pet_GameInConsole;

public class AllInfoAccountShow
{
    public static async Task Show(Account account)
    {
        Console.Clear();
        Console.WriteLine("All information about the characters: ");

        Console.WriteLine(
            $"\nID - {account.Id}\n" +
            $"Login - {account.Login}\n" +
            $"Password - {account.Secret_Password}");

        if (account.ListPlayer.Count < 1)
        {
            Console.WriteLine("Characters not found.");
        }
        else
        {
            foreach (var player in account.ListPlayer)
            {
                Console.WriteLine(
                    $"\nCharacter ID - {player.Id}\n" +
                    $"Name - {player.Name}\n" +
                    $"Level - {player.Level}");
            }
        }

        Console.ReadKey();
    }
}
