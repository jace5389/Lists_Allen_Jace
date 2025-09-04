 using System;
using System.Collections.Generic;

namespace Lists_Allen_Jace
{
    class Program
    {
        static void Main(string[] args)
        {
            //List of different games
            List<string> games = new List<string>
            {
                "CS:GO",
                "Halo 3",
                "Boderland 3",
                "Fifa 22",
                "Minecraft"
            };
            //Other games list
            string[] otherGames = new string[]
            {
                "Tiny Tina's Wonderlands",
                "Farcry 3"
            };
            //For each game in the game list
            foreach(string game in games)
            {
                Console.WriteLine(game);
            }
            //Games in the list
            Console.WriteLine($"\nGames in list: {games.Count}");

            games.AddRange(otherGames);

            Console.WriteLine($"\nGames in list: {games.Count}");
            // If game list contains Halo
            if(games.Contains("Halo"))
            {
                Console.WriteLine("\nMASTER CHIEF IS IN THE HOUSE!!");
            }
            else
            {
                games.Add("Halo");
            }

            int myInt = 6;
            //The number of games in the list
            if(myInt < games.Count)
            {
                games.RemoveAt(myInt);
            }
            else
            {
                Console.WriteLine("Game not found!");
            }
            //All the games in the lists
            Console.WriteLine("\nAll games in the lists:");
            foreach (string game in games)
            {
                Console.WriteLine(game);
            }

            games.Sort();
            //Game list sort
            Console.WriteLine("\nSorted games list:");
            foreach (string game in games)
            {
                Console.WriteLine(game);
            }

            string[] newList = new string[games.Count];

            games.CopyTo(newList);

            games.Clear();
            //New game list
            Console.WriteLine("\nNew List:");
            foreach (string game in newList)
            {
                Console.WriteLine(games);
            }
        }
    }
}
