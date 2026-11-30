using System;
using Soup.Core.API;
using Soup.Core.Libraries;

namespace Soup.Core;

public class Soup
{
    public Player Player;
    public DataManager DataManager;
    public Soup()
    {
        Console.WriteLine("Initializing the Soup Core!");
        DataManager = new DataManager();

        Player = new Player();
    }
}