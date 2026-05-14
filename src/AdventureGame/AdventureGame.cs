using System;
using System.Linq;

namespace AdventureGame
{
    public class AdventureGame
    {
        public readonly string GO_NORTH = "W";
        public readonly string GO_SOUTH = "S";
        public readonly string GO_EAST = "D";
        public readonly string GO_WEST = "A";
        public readonly string GET_LAMP = "L";
        public readonly string GET_KEY = "K";
        public readonly string OPEN_CHEST = "O";
        public readonly string QUIT = "Q";

        private Adventurer adventurer;
        private Room[,] dungeon;

        private int aRow;
        private int aCol;

        private int exitRow;
        private int exitCol;

        private int grueRow;
        private int grueCol;

        private bool isChestOpen;
        private bool isGrueAwake;
        private bool hasPlayerQuit;
        private bool isAdventureAlive;
        private bool hasPlayerWon;

        private string lastDirection;

        public AdventureGame() { }

        public void Start()
        {
            Init();
            ShowGameStartScreen();

            string input;

            do
            {
                ShowScene();

                do
                {
                    ShowInputOptions();
                    input = GetInput();
                }
                while (!IsValidInput(input));

                ProcessInput(input);
                UpdateGameState();

            } while (!IsGameOver());

            ShowGameOverScreen();
        }

        private void Init()
        {
            adventurer = new Adventurer();

            // Load dungeon from file
            dungeon = DungeonLoader.Load("res/DungeonTemplate.txt");

            // Extract special positions from the file
            string[] lines = File.ReadAllLines("res/DungeonTemplate.txt");

            int rows = int.Parse(lines[0]);
            int cols = int.Parse(lines[1]);

            exitRow = int.Parse(lines[2]);
            exitCol = int.Parse(lines[3]);

            int lampRow = int.Parse(lines[4]);
            int lampCol = int.Parse(lines[5]);

            int keyRow = int.Parse(lines[6]);
            int keyCol = int.Parse(lines[7]);

            int chestRow = int.Parse(lines[8]);
            int chestCol = int.Parse(lines[9]);

            grueRow = int.Parse(lines[10]);
            grueCol = int.Parse(lines[11]);

           
            aRow = lampRow;
            aCol = lampCol;

            isChestOpen = false;
            isGrueAwake = false;
            hasPlayerQuit = false;
            isAdventureAlive = true;
            hasPlayerWon = false;

            lastDirection = string.Empty;
        }

        private void ShowGameStartScreen()
        {
            Console.WriteLine("Welcome to Adventure Game!");
            Console.WriteLine("Find the treasure, then escape the dungeon without being caught by the Grue.");
            Console.WriteLine();
        }

        private void ShowScene()
        {
            Room r = dungeon[aRow, aCol];

            if (adventurer.HasLamp() || r.IsLit())
            {
                Console.WriteLine(r.GetDescription());

                if (aRow == exitRow && aCol == exitCol)
                    Console.WriteLine("You see the dungeon exit here.");
            }
            else
            {
                Console.WriteLine("This room is pitch black!");
            }
        }

        private void ShowInputOptions()
        {
            Console.Write(
                $"GO NORTH [{GO_NORTH}] | GO EAST [{GO_EAST}] | GET LAMP [{GET_LAMP}] | OPEN CHEST [{OPEN_CHEST}]\n" +
                $"GO SOUTH [{GO_SOUTH}] | GO WEST [{GO_WEST}] | GET KEY  [{GET_KEY}] | QUIT       [{QUIT}]\n> "
            );
        }

        private string GetInput() => Console.ReadLine()!.ToUpper();

        private bool IsValidInput(string input)
        {
            string[] valid = { GO_NORTH, GO_SOUTH, GO_EAST, GO_WEST, GET_LAMP, GET_KEY, OPEN_CHEST, QUIT };

            if (!valid.Contains(input))
            {
                Console.WriteLine("ERROR: Invalid input.");
                return false;
            }
            return true;
        }

        private void ProcessInput(string input)
        {
            Room r = dungeon[aRow, aCol];

            // Darkness Grue mechanic
            if (!adventurer.HasLamp() && !r.IsLit() && input != lastDirection)
            {
                Console.WriteLine("A Grue devours you in the darkness!");
                isAdventureAlive = false;
                return;
            }

            switch (input)
            { //moving in the dungeon
                case var x when x == GO_NORTH: GoNorth(r); break;
                case var x when x == GO_SOUTH: GoSouth(r); break;
                case var x when x == GO_EAST: GoEast(r); break;
                case var x when x == GO_WEST: GoWest(r); break;
                case var x when x == GET_LAMP: GetLamp(r); break;
                case var x when x == GET_KEY: GetKey(r); break;
                case var x when x == OPEN_CHEST: OpenChest(r); break;
                case var x when x == QUIT: Quit(); break;
            }
        }

        private void UpdateGameState()
        {
            if (!isAdventureAlive || hasPlayerQuit || hasPlayerWon)
                return;

            // Grue starts chasing after chest is opened
            if (isChestOpen)
                isGrueAwake = true;

            if (isGrueAwake)
                MoveGrue();

            // Check if Grue caught the adventurer
            if (grueRow == aRow && grueCol == aCol)
            {
                Console.WriteLine("The Grue catches you and devours you!");
                isAdventureAlive = false;
                return;
            }

            // Win condition: chest opened and reach exit
            if (isChestOpen && aRow == exitRow && aCol == exitCol)
            {
                Console.WriteLine("You escape the dungeon with the treasure!");
                hasPlayerWon = true;
            }
        }

        private bool IsGameOver()
        {
            return hasPlayerQuit || hasPlayerWon || !isAdventureAlive;
        }

        private void ShowGameOverScreen()
        {
            Console.WriteLine("\nGame Over!");

            if (hasPlayerWon)
                Console.WriteLine("Victory! You escaped with the treasure.");
            else if (!isAdventureAlive)
                Console.WriteLine("You have died.");
            else if (hasPlayerQuit)
                Console.WriteLine("You abandoned your quest.");
        }

        private void GoNorth(Room r)
        {
            if (r.HasNorth()) { aRow--; lastDirection = GO_SOUTH; }
            else Console.WriteLine("You cannot go north!");
        }

        private void GoSouth(Room r)
        {
            if (r.HasSouth()) { aRow++; lastDirection = GO_NORTH; }
            else Console.WriteLine("You cannot go south!");
        }

        private void GoEast(Room r)
        {
            if (r.HasEast()) { aCol++; lastDirection = GO_WEST; }
            else Console.WriteLine("You cannot go east!");
        }

        private void GoWest(Room r)
        {
            if (r.HasWest()) { aCol--; lastDirection = GO_EAST; }
            else Console.WriteLine("You cannot go west!");
        }

        private void GetLamp(Room r)
        {
            if (r.HasLamp())
            {
                Console.WriteLine("You pick up the lamp.");
                adventurer.SetLamp(true);
                r.SetLamp(false);
            }
            else Console.WriteLine("There is no lamp here.");
        }

        private void GetKey(Room r)
        {
            if (r.HasKey())
            {
                Console.WriteLine("You pick up the key.");
                adventurer.SetKey(true);
                r.SetKey(false);
            }
            else Console.WriteLine("There is no key here.");
        }

        private void OpenChest(Room r)
        {
            if (!r.HasChest())
            {
                Console.WriteLine("There is no chest here.");
                return;
            }

            if (!adventurer.HasKey())
            {
                Console.WriteLine("You need a key to open the chest.");
                return;
            }

            if (!isChestOpen)
            {
                Console.WriteLine("You open the chest and take the treasure!");
                isChestOpen = true;
            }
            else Console.WriteLine("The chest is already open.");
        }

        private void Quit()
        {
            Console.WriteLine("You quit the game.");
            hasPlayerQuit = true;
        }

        private void MoveGrue()
        { 
            Room r = dungeon[grueRow, grueCol]; //Grue's position 

			//adventurers position relative to grue
            int dRow = aRow - grueRow;
            int dCol = aCol - grueCol;

            // Prefer vertical movement if distance is greater to move closer to player more efficiently, otherwise horizontal. Grue will only move if it can move in that direction (no walls).
            if (Math.Abs(dRow) >= Math.Abs(dCol))
            {
                if (dRow < 0 && r.HasNorth()) { grueRow--; return; }
                if (dRow > 0 && r.HasSouth()) { grueRow++; return; }
                if (dCol > 0 && r.HasEast()) { grueCol++; return; }
                if (dCol < 0 && r.HasWest()) { grueCol--; return; }
            }
            else
            {
                if (dCol > 0 && r.HasEast()) { grueCol++; return; }
                if (dCol < 0 && r.HasWest()) { grueCol--; return; }
                if (dRow < 0 && r.HasNorth()) { grueRow--; return; }
                if (dRow > 0 && r.HasSouth()) { grueRow++; return; }
            }
			//if no condition is met, grue remains in the same position for that turn.
        }
    }
}
