// Robert Montgomery
// Assignment 1: Linked List Video Game Library Navigation  Date: 5.24.26

using System;
using System.Collections.Generic;

class Program
{
    // Linked list that stores all of the video games
    static LinkedList<string> games = new LinkedList<string>();

    // Keeps track of the current game the user is viewing
    static LinkedListNode<string> currentGame;

    static void Main()
    {
        Console.WriteLine("Robert Montgomery - Linked List Game Library");

        // Load the starter games into the linked list
        LoadGames();

        // Start at the first game in the list
        currentGame = games.First;

        bool running = true;

        // Main program loop
        while (running)
        {
            Console.WriteLine("\n--- Video Game Library Menu ---");
            Console.WriteLine("1. Display game list");
            Console.WriteLine("2. Go forward to next game");
            Console.WriteLine("3. Go backward to previous game");
            Console.WriteLine("4. Add a game");
            Console.WriteLine("5. Delete a game");
            Console.WriteLine("6. Find a game");
            Console.WriteLine("7. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();

            // Check which menu option the user selected
            switch (choice)
            {
                case "1":
                    DisplayList();
                    break;

                case "2":
                    GoForward();
                    break;

                case "3":
                    GoBackward();
                    break;

                case "4":
                    AddGame();
                    break;

                case "5":
                    DeleteGame();
                    break;

                case "6":
                    FindGame();
                    break;

                case "7":
                    running = false;
                    Console.WriteLine("Exiting program.");
                    break;

                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
        }
    }

    // Added 20 starter games into the linked list
    static void LoadGames()
    {
        games.AddLast("The Legend of Zelda: Breath of the Wild");
        games.AddLast("Elden Ring");
        games.AddLast("Minecraft");
        games.AddLast("Stardew Valley");
        games.AddLast("Halo Infinite");
        games.AddLast("God of War");
        games.AddLast("Final Fantasy IX");
        games.AddLast("Skyrim");
        games.AddLast("Baldur's Gate 3");
        games.AddLast("Super Mario Odyssey");
        games.AddLast("Terraria");
        games.AddLast("Hades");
        games.AddLast("Portal 2");
        games.AddLast("Hollow Knight");
        games.AddLast("Undertale");
        games.AddLast("Cyberpunk 2077");
        games.AddLast("Red Dead Redemption 2");
        games.AddLast("Resident Evil 4");
        games.AddLast("Monster Hunter World");
        games.AddLast("Dark Souls III");
    }

    // Displays every game in the linked list
    static void DisplayList()
    {
        Console.WriteLine("\n--- Game List ---");

        foreach (string game in games)
        {
            Console.WriteLine(game);
        }
    }

    // Moves forward in the linked list
    static void GoForward()
    {
        // Check if there is another game ahead
        if (currentGame.Next != null)
        {
            currentGame = currentGame.Next;
            Console.WriteLine("Current game: " + currentGame.Value);
        }
        else
        {
            Console.WriteLine("You are at the end of the game list.");
        }
    }

    // Moves backward in the linked list
    static void GoBackward()
    {
        // Check if there is a previous game
        if (currentGame.Previous != null)
        {
            currentGame = currentGame.Previous;
            Console.WriteLine("Current game: " + currentGame.Value);
        }
        else
        {
            Console.WriteLine("You are at the beginning of the game list.");
        }
    }

    // Adds a new game to the end of the list
    static void AddGame()
    {
        Console.Write("Enter the game title to add: ");

        string newGame = Console.ReadLine();

        games.AddLast(newGame);

        Console.WriteLine("Game added: " + newGame);
    }

    // Deletes a game from the linked list
    static void DeleteGame()
    {
        Console.Write("Enter the game title to delete: ");

        string gameToDelete = Console.ReadLine();

        // Check if the game exists in the list
        if (games.Contains(gameToDelete))
        {
            // If deleting the current game,
            // move back to the first game
            if (currentGame.Value == gameToDelete)
            {
                currentGame = games.First;
            }

            games.Remove(gameToDelete);

            Console.WriteLine("Game deleted: " + gameToDelete);
        }
        else
        {
            Console.WriteLine("Game not found.");
        }
    }

    // Searches for a game in the linked list
    static void FindGame()
    {
        Console.Write("Enter the game title to find: ");

        string gameToFind = Console.ReadLine();

        // Check if the game exists
        if (games.Contains(gameToFind))
        {
            Console.WriteLine("Game found: " + gameToFind);
        }
        else
        {
            Console.WriteLine("Game not found.");
        }
    }
}