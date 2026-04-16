using System;
using System.Collections.Generic;
using System.Security.Policy;
using System.Text;

namespace pet_GameInConsole;

public class Authorization
{
    public static async Task Show()
    {
        while (true)
        {
            try
            {
                Console.Clear();
                Console.WriteLine("Log in to your account");

                Console.Write("\nEnter login: ");
                string login = Console.ReadLine();

                if (login.Length < 3)
                {
                    throw new Exception("Login can't be empty.");
                }
                    
                Console.Write("\nEnter password: ");
                string password = EnterPasswordView.ReadPasswordWithMask();

                if (password.Length < 6)
                {
                    throw new Exception("The password must be at least 6 characters long.");
                }

                if (!await AccountServices.Authorization(login, password))
                {
                    throw new Exception("Login error: invalid username or password.");
                }

                Account account = await AccountServices.LoadAccount(login);
                Console.WriteLine("Successful login.");
                await Task.Delay(2000);
                await AccountInfoShow.Show(account);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.ReadKey();
            }
            
        }
    }
}
