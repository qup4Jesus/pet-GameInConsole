using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace pet_GameInConsole;

public class Registration
{
    public static async Task Show()
    {
        while (true)
        {
            try
            {
                Console.Clear();
                Console.WriteLine("Registration");

                Console.Write("\nEnter login: ");
                string login = Console.ReadLine();

                if (login.Length < 3)
                {
                    throw new Exception("The login must not consist of less than 3 characters.");
                }

                Console.Write("\nEnter password: ");
                string password = Console.ReadLine();

                if (password.Length < 6)
                {
                    throw new Exception("The password must be at least 6 characters long.");
                }

                Console.Write("\nRepeat the password: ");
                string repeatPassword = Console.ReadLine();

                if (password != repeatPassword)
                {
                    throw new Exception("Passwords don't match.");
                }

                if (!await AccountServices.Registration(login, password))
                {
                    throw new Exception("An account with this login already exists.");
                }

                Console.WriteLine("Successful registration.");
                await Task.Delay(2000);
                await Authorization.Show();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.ReadKey();
            }
        }
    }
}
