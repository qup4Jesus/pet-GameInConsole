using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace pet_GameInConsole;

public class ReadDataAccountJson
{
    private static readonly JsonSerializerOptions _options = new JsonSerializerOptions
    {
        ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
        WriteIndented = true
    };

    private static readonly string _standartPath = Path.Combine(Directory.GetCurrentDirectory(), "Config", "Accounts", "accounts.json");

    public static async Task<bool> SaveAccountToJsonAsync(Account account)
    {
        try
        {
            bool check = await CheckingExistRecordAsync(account.Login);

            if (!check)
            {
                throw new Exception("Account already exists.");
            }

            List<Account> accounts = await LoadAllAcountsAsync();
            accounts.Add(account);
            
            string json = JsonSerializer.Serialize(accounts, _options);
            await File.WriteAllTextAsync(_standartPath, json);
            
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return false;
        }
    }

    public static async Task<bool> CheckingExistRecordAsync(string login)
    {
        List<Account> accounts = await LoadAllAcountsAsync();

        if (accounts.Count == 0)
        {
            return true;
        }

        foreach (var account in accounts)
        {
            if (account.Login == login)
            {
                return false;
            }
        }

        return true;
    }

    public static async Task<List<Account>> LoadAllAcountsAsync()
    {
        if (!File.Exists(_standartPath))
        {
            Console.WriteLine("There are no Accounts.");
            return new List<Account>();
        }

        try
        {
            using FileStream stream = File.OpenRead(_standartPath);

            if (stream == null)
            {
                Console.WriteLine("File is empty.");
                return new List<Account>();
            }

            List<Account> accounts = await JsonSerializer.DeserializeAsync<List<Account>>(stream, _options);

            return accounts;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return new List<Account>();
        }
    }

    public static async Task<Account> LoadAccountByLoginAsync(string login)
    {
        List<Account> accounts = await LoadAllAcountsAsync();

        foreach(var account in accounts)
        {
            if (account.Login == login)
            {
                return account;
            }
        }

        return null;
    }

    public static async Task<Account> LoadAccountByIdAsync(Guid id)
    {
        List<Account> accounts = await LoadAllAcountsAsync();

        foreach(var account in accounts)
        {
            if (account.Id == id)
            {
                return account;
            }
        }

        return null;
    }

    public static async Task<bool> UpdateAccountInfoToJson(Account account)
    {
        bool isExists = await CheckingExistRecordAsync(account.Login);

        if (isExists)
        {
            throw new Exception("Account does not exists.");
        }

        List<Account> accounts = await LoadAllAcountsAsync();
        
        foreach (Account account_ in accounts)
        {
            if (account_.Id == account.Id)
            {
                account_.ListPlayer = account.ListPlayer;
            }
        }

        string json = JsonSerializer.Serialize(accounts, _options);
        await File.WriteAllTextAsync(_standartPath, json);

        return true;
    }

    public static async Task DeleteAccountAsync(Guid id)
    {
        List<Account> accounts = await LoadAllAcountsAsync();

        int index = accounts.FindIndex(account => account.Id == id);

        if (index != -1)
        {
            accounts.RemoveAt(index);
        }

        string json = JsonSerializer.Serialize(accounts, _options);
        await File.WriteAllTextAsync(_standartPath, json);
    }
}
