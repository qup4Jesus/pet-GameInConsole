using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection.Metadata;
using System.Text;

namespace pet_GameInConsole;

public class CharacterServices
{
    public static async Task<bool> AddCharacter(Account account, string name, int @class)
    {
        Player player = CreateCharacter(name, @class);

        account.ListPlayer.Add(player);

        bool result = await ReadDataAccountJson.UpdateAccountInfoToJson(account);

        return result;
    }

    private static Player CreateCharacter(string name, int @class)
    {
        int[] specifiations = ClassSelect(@class);
        Player newPlayer = new Player(name, specifiations[0], specifiations[1], specifiations[2], specifiations[3]);

        return newPlayer;
    }

    private static int[] ClassSelect(int @class)
    {
        int[] specifiations;

        switch (@class)
        {
            case 1:
                specifiations = new int[]
                {
                    100,    // health
                    1,      // mana
                    5,      // power
                    2       // magic
                };
                return specifiations;
            case 2:
                specifiations = new int[]
                {
                    100,    // health
                    1,      // mana
                    5,      // power
                    2       // magic
                };
                return specifiations;
            default:
                throw new Exception("Invalid value passed.");
        }
    }
}
