using System;
using System.Collections.Generic;
using System.Text;

namespace pet_GameInConsole;

public class CreateCharacterShow
{
    public static async Task Show(Account account)
    {
        Console.Clear();
        Console.WriteLine("Create character: ");

        Console.Write("Enter the character's name: ");
        string name = Console.ReadLine();

        if (name.Length < 3)
        {
            Console.WriteLine("The name must consist of at least 3 characters.");
        }

        Console.WriteLine(
            "Choose a character class: \n" +
            "1 - Warrior\n" +
            "2 - Magician");

        int @class = 0;
        switch (Console.ReadLine())
        {
            case "1":
                @class = 1;
                break;
            case "2":
                @class = 2;
                break;
            default:
                Console.WriteLine("Uncorrected value!");
                break;
        }

        bool result = await CharacterServices.AddCharacter(account, name, @class);

        if (!result)
        {
            Console.WriteLine("Something went wrong.");
        }
        else
        {
            Console.WriteLine("Successful character creation.");
        }

        await Task.Delay(2000);
    }
}
