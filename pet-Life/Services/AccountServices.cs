using System;
using System.Collections.Generic;
using System.Text;

namespace pet_GameInConsole;

public class AccountServices
{
    public static async Task<bool> Authorization(string login, string password)
    {
        Account account = await ReadDataAccountJson.LoadAccountByLoginAsync(login);

        if (account == null)
        {
            Console.WriteLine("Invalid login or password.");
            return false;
        }

        if (!account.VerifiPassword(password))
        {
            Console.WriteLine("Invalid login or password.");
            return false;
        }

        return true;
    }

    public static async Task<bool> Registration(string login, string password)
    {
        Account account = new Account(login, password);

        if (!await ReadDataAccountJson.SaveAccountToJsonAsync(account))
        {
            Console.WriteLine("Failed to create account.");
            return false;
        }

        return true;
    }

    public static async Task<Account> LoadAccount(string login)
    {
        Account account = await ReadDataAccountJson.LoadAccountByLoginAsync(login);

        return account;
    }

    public static async Task DeleteAccount(Guid id)
    {
        await ReadDataAccountJson.DeleteAccountAsync(id);
    }
}
