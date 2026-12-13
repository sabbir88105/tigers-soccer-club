using System;
using System.Collections.Generic;

namespace MyApplication
{
    // CHANGE 2: Player class redesigned - properties, named price constants,
    // a bool for the jersey option and a switch-based price calculation.
    class Player
    {
        private const float KidsFee = 150f;
        private const float KidsJerseyFee = 100f;
        private const float AdultsFee = 230f;
        private const float AdultsJerseyFee = 120f;

        public string Name { get; }
        public string Type { get; }
        public bool WantsJersey { get; }
        public float TotalPrice { get; }

        public Player(string name, string type, bool wantsJersey)
        {
            Name = name;
            Type = type.ToLower();
            WantsJersey = wantsJersey;
            TotalPrice = CalculatePrice();
        }

        private float CalculatePrice()
        {
            switch (Type)
            {
                case "kids":
                    return KidsFee + (WantsJersey ? KidsJerseyFee : 0);
                case "adults":
                    return AdultsFee + (WantsJersey ? AdultsJerseyFee : 0);
                default:
                    return 0;
            }
        }
    }

    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Tigers Soccer Club - Registration System".PadLeft(65));
            int registrations = ReadIntInRange("Enter the total no of registration:", 1, 100);
            int playersPerRegistration = ReadIntInRange("Enter the number of players per registration:", 1, 4);
            PrintLine();

            // CHANGE 3: List<Player> instead of a fixed-size array
            List<Player> players = new List<Player>();
            int totalPlayers = registrations * playersPerRegistration;

            for (int i = 0; i < totalPlayers; i++)
            {
                Console.WriteLine($"Player {i + 1} of {totalPlayers}");
                string name = ReadNonEmpty("Enter player name:");
                string type = ReadChoice("Registration type (kids/adults):", "kids", "adults");
                bool jersey = ReadChoice("Enter yes/no to indicate whether you want a jersey:", "yes", "no") == "yes";
                players.Add(new Player(name, type, jersey));
                PrintLine();
            }

            PrintSummary(players);
            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }

        // CHANGE 1: reusable input-validation functions
        static int ReadIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                Console.WriteLine(prompt);
                if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                    return value;
                Console.WriteLine($"Please enter a whole number between {min} and {max}.");
            }
        }

        static string ReadNonEmpty(string prompt)
        {
            while (true)
            {
                Console.WriteLine(prompt);
                string text = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(text))
                    return text;
                Console.WriteLine("This value cannot be empty.");
            }
        }

        static string ReadChoice(string prompt, params string[] options)
        {
            while (true)
            {
                Console.WriteLine(prompt);
                string answer = (Console.ReadLine() ?? "").Trim().ToLower();
                if (Array.IndexOf(options, answer) >= 0)
                    return answer;
                Console.WriteLine("Please type one of: " + string.Join(" / ", options));
            }
        }

        static void PrintLine()
        {
            Console.WriteLine(new string('-', 60) + "\n");
        }

        // CHANGE 4: summary moved into its own method; min/max now checks
        // every player and names are joined without a trailing comma.
        static void PrintSummary(List<Player> players)
        {
            Console.WriteLine("Summary of Registration".PadLeft(42) + "\n");
            Console.WriteLine($"{"Name",-20}{"Type",-12}{"Jersey",-10}{"Cost",10}");

            float max = players[0].TotalPrice;
            float min = players[0].TotalPrice;
            foreach (Player p in players)
            {
                Console.WriteLine($"{p.Name,-20}{p.Type,-12}{(p.WantsJersey ? "yes" : "no"),-10}{"$" + p.TotalPrice.ToString("0.00"),10}");
                if (p.TotalPrice > max) max = p.TotalPrice;
                if (p.TotalPrice < min) min = p.TotalPrice;
            }
            PrintLine();

            List<string> most = new List<string>();
            List<string> least = new List<string>();
            foreach (Player p in players)
            {
                if (p.TotalPrice == max) most.Add(p.Name);
                if (p.TotalPrice == min) least.Add(p.Name);
            }
            Console.WriteLine($"The player spending most:  {string.Join(", ", most)} (${max:0.00})");
            Console.WriteLine($"The player spending least: {string.Join(", ", least)} (${min:0.00})");

            float total = 0;
            foreach (Player p in players)
                total += p.TotalPrice;
            Console.WriteLine($"Total collected by the club: ${total:0.00}");
            Console.WriteLine($"Average cost per player:     ${total / players.Count:0.00}");
        }
    }
}