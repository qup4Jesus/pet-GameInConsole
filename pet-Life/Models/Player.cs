using System;
using System.Collections.Generic;
using System.Text;

namespace pet_GameInConsole;

public class Player
{
    // The usual information
    private Guid _id;
    private string _name;

    // Info about the characteristics
    private int _health;
    private int _mana;
    private int _power;
    private int _magic;
    private int _armor;
    private int _experience;
    private int _level;

    // Info about the economy
    private int _money;

    public Guid Id { get { return _id; } set { _id = value;  } }
    public string Name { get { return _name; } set { _name = value; } }
    public int Health { get { return _health; } set { _health = value; } }
    public int Mana { get { return _mana; } set { _mana = value; } }
    public int Power { get { return _power; } set { _power = value; } }
    public int Magic { get { return _magic; } set { _magic = value;  }}
    public int Armor { get { return _armor; } set { _armor = value; } }
    public int Experience { get { return _experience; } set { _experience = value; } } 
    public int Money { get { return _money; } set { _money = value; } }
    public int Level { get { return _level; } set { _level = value; } }

    public Player(string name, int health, int mana, int power, int magic)
    {
        _id = Guid.NewGuid();

        _name = name;
        _health = health;
        _mana = mana;
        _power = power;
        _magic = magic;

        _armor = 0;
        _experience = 0;
        _level = 1;
        _money = 0;
    }

    public Player() { }
}
