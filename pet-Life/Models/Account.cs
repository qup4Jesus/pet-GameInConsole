using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Json;

namespace pet_GameInConsole;

public class Account
{
    private Guid _id;
    private string _login;
    private string _password;
    private List<Player> _listPlayers;
    
    public Guid Id { get { return _id; } set { _id = value; } }
    public string Login { get { return _login; } set { _login = value; } }
    public string Secret_Password { get { return _password; } set { _password = value; } }
    public List<Player> ListPlayer { get { return _listPlayers; } set { _listPlayers = value; } }

    public Account(string login, string password)
    {
        _id = Guid.NewGuid();

        _login = login;
        _password = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);

        _listPlayers = new List<Player>();
    }

    public Account()
    {
        _listPlayers = new List<Player>();
    }

    public bool VerifiPassword(string password)
    {
        return BCrypt.Net.BCrypt.Verify(password, _password);
    }
}
