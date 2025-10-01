/*****************************************************************************\
|*                                                                           *|
\*****************************************************************************/

using System;
using System.Collections.Generic;

public class AnyGame
{
   /**************************************************************************\
   |* Game Constants                                                         *|
   \**************************************************************************/

   private const string CommandGoNorth = "GO NORTH";
   private const string CommandGoSouth = "GO SOUTH";
   private const string CommandGoEast = "GO EAST";
   private const string CommandGoWest = "GO WEST";
   private const string CommandGetLamp = "GET LAMP";
   private const string CommandGetKey = "GET KEY";
   private const string CommandOpenChest = "OPEN CHEST";
   private const string CommandQuitGame = "QUIT GAME";

   private static readonly string[] AllCommands =
   {
      CommandGoNorth,
      CommandGoSouth,
      CommandGoEast,
      CommandGoWest,
      CommandGetLamp,
      CommandGetKey,
      CommandOpenChest,
      CommandQuitGame
   };

   /**************************************************************************\
   |* Game State                                                             *|
   \**************************************************************************/

   private Adventurer player = null!;
   private Room initialRoom = null!;
   private Room currentRoom = null!;
   private Room? previousRoom;
   private GameOverState gameOverState;

   /**************************************************************************\
   |* Other Game Data Objects and Components                                 *|
   \**************************************************************************/

   private enum GameOverState
   {
      None,
      Quit,
      Victory,
      Grue
   }

   private sealed class Room
   {
      private bool isLit;
      private bool hasLamp;
      private bool hasKey;
      private bool hasChest;
      private Room? northRoom;
      private Room? eastRoom;
      private Room? southRoom;
      private Room? westRoom;

      public string Name { get; }
      public string Description { get; }

      public Room(string name, string description)
      {
         Name = name;
         Description = description;
      }

      public bool IsLit() => isLit;
      public bool HasLamp() => hasLamp;
      public bool HasKey() => hasKey;
      public bool HasChest() => hasChest;
      public Room? GetNorthRoom() => northRoom;
      public Room? GetEastRoom() => eastRoom;
      public Room? GetSouthRoom() => southRoom;
      public Room? GetWestRoom() => westRoom;

      public void SetLit(bool value) => isLit = value;
      public void SetLamp(bool value) => hasLamp = value;
      public void SetKey(bool value) => hasKey = value;
      public void SetChest(bool value) => hasChest = value;
      public void SetNorthRoom(Room? room) => northRoom = room;
      public void SetEastRoom(Room? room) => eastRoom = room;
      public void SetSouthRoom(Room? room) => southRoom = room;
      public void SetWestRoom(Room? room) => westRoom = room;
   }

   private sealed class Adventurer
   {
      private bool hasLamp;
      private bool hasKey;

      public bool HasLamp() => hasLamp;
      public bool HasKey() => hasKey;

      public void SetLamp(bool value) => hasLamp = value;
      public void SetKey(bool value) => hasKey = value;
   }

   /**************************************************************************\
   |*                                                                        *|
   \**************************************************************************/

   public static void Main(string[] args)
   {
      AnyGame ag = new AnyGame();
      ag.Start();
   }

   /**************************************************************************\
   |*                                                                        *|
   \**************************************************************************/

   public AnyGame()
   {
   }

   /**************************************************************************\
   |*                                                                        *|
   \**************************************************************************/

   public void Start()
   {
      string input;

      Init();                          //  1. Initialize Variables

      ShowGameStartScreen();           //  2. Show Game Start Screen

      do
      {
         ShowBoard();                  //  3. Show Board / Scene / Map

         do
         {
            ShowInputOptions();        //  4. Show Input Options

            input = GetInput();        //  5. Get Input
         }
         while (!IsValidInput(input)); //  6. Validate Input

         ProcessInput(input);          //  7. Process Input

         UpdateGameState();            //  8. Update Game State
      }
      while (!IsGameOver());           //  9. Check for Termination Conditions

      ShowGameOverScreen();            // 10. Show Game Results
   }

   /**************************************************************************\
   |*                                                                        *|
   \**************************************************************************/

   public void Init()
   {
      player = new Adventurer();

      var entryHall = new Room("Entry Hall", "You stand in a wide foyer with walls lit by flickering torches.");
      entryHall.SetLit(true);
      entryHall.SetLamp(true);

      var gallery = new Room("Gallery", "Ancient portraits watch you from cracked frames lining the walls.");
      gallery.SetLit(true);
      gallery.SetKey(true);

      var cavern = new Room("Cavern", "A damp cavern echoes with distant dripping water.");
      cavern.SetLit(false);

      var treasureVault = new Room("Treasure Vault", "The air is thick with the scent of old coins and secrets.");
      treasureVault.SetLit(false);
      treasureVault.SetChest(true);

      entryHall.SetNorthRoom(cavern);
      entryHall.SetEastRoom(gallery);

      gallery.SetWestRoom(entryHall);

      cavern.SetSouthRoom(entryHall);
      cavern.SetEastRoom(treasureVault);

      treasureVault.SetWestRoom(cavern);

      initialRoom = entryHall;
      currentRoom = initialRoom;
      previousRoom = null;
      gameOverState = GameOverState.None;
   }

   /**************************************************************************\
   |*                                                                        *|
   \**************************************************************************/

   public void ShowGameStartScreen()
   {
      PrintSectionHeader("Welcome to the Dungeon of the Grue");
      Console.WriteLine("Explore the rooms, gather useful items, and open the treasure chest.");
      Console.WriteLine("Stay clear of the darkness unless you hold a lamp—the Grue is hungry!");
   }

   /**************************************************************************\
   |*                                                                        *|
   \**************************************************************************/

   public void ShowBoard()
   {
      DescribeCurrentRoom();
      RenderStatusPanel();
   }

   /**************************************************************************\
   |*                                                                        *|
   \**************************************************************************/

   public void ShowInputOptions()
   {
      PrintSectionHeader("Available Commands");
      Console.WriteLine("Type one of the commands below exactly as shown:");
      foreach (string command in AllCommands)
      {
         Console.WriteLine("  - " + command);
      }
      Console.WriteLine("Tip: Use GO + direction to move, and QUIT GAME when you have had enough.");
   }

   /**************************************************************************\
   |*                                                                        *|
   \**************************************************************************/

   public string GetInput()
   {
      Console.Write("\nEnter command: ");
      string? raw = Console.ReadLine();
      return string.IsNullOrWhiteSpace(raw)
         ? string.Empty
         : raw.Trim().ToUpperInvariant();
   }

   /**************************************************************************\
   |*                                                                        *|
   \**************************************************************************/

   public bool IsValidInput(string input)
   {
      if (IsRecognizedCommand(input))
      {
         return true;
      }

      WriteLineColored("I do not understand that command. Try one from the list above.", ConsoleColor.Yellow);
      return false;
   }

   /**************************************************************************\
   |*                                                                        *|
   \**************************************************************************/

   public void ProcessInput(string input)
   {
      if (!CanActSafely(input))
      {
         HandleGrueEncounter();
         return;
      }

      switch (input)
      {
         case CommandGoNorth:
            MoveToRoom(currentRoom.GetNorthRoom(), "north");
            break;
         case CommandGoSouth:
            MoveToRoom(currentRoom.GetSouthRoom(), "south");
            break;
         case CommandGoEast:
            MoveToRoom(currentRoom.GetEastRoom(), "east");
            break;
         case CommandGoWest:
            MoveToRoom(currentRoom.GetWestRoom(), "west");
            break;
         case CommandGetLamp:
            GetLamp();
            break;
         case CommandGetKey:
            GetKey();
            break;
         case CommandOpenChest:
            OpenChest();
            break;
         case CommandQuitGame:
            WriteLineColored("You decide to leave the dungeon behind.", ConsoleColor.Yellow);
            gameOverState = GameOverState.Quit;
            break;
      }
   }

   /**************************************************************************\
   |*                                                                        *|
   \**************************************************************************/

   public void UpdateGameState()
   {
      // Game state is updated during ProcessInput. Method kept for template completeness.
   }

   /**************************************************************************\
   |*                                                                        *|
   \**************************************************************************/

   public bool IsGameOver()
   {
      return gameOverState != GameOverState.None;
   }

   /**************************************************************************\
   |*                                                                        *|
   \**************************************************************************/

   public void ShowGameOverScreen()
   {
      PrintSectionHeader("Adventure Complete");
      switch (gameOverState)
      {
         case GameOverState.Victory:
            WriteLineColored("Victory! The treasure is yours and the dungeon grows silent.", ConsoleColor.Green);
            break;
         case GameOverState.Grue:
            WriteLineColored("The Grue feasts well tonight. Better luck in the next life.", ConsoleColor.Red);
            break;
         case GameOverState.Quit:
            WriteLineColored("You exit safely, carrying only memories of the darkness.", ConsoleColor.Yellow);
            break;
         default:
            Console.WriteLine("Game over.");
            break;
      }
      Console.WriteLine("Thank you for playing!");
   }

   private void DescribeCurrentRoom()
   {
      PrintSectionHeader($"Location: {currentRoom.Name}");

      if (IsRoomDarkForPlayer())
      {
         WriteLineColored("It is pitch black. You sense a creature waiting for a wrong move...", ConsoleColor.DarkRed);
         return;
      }

      Console.WriteLine(currentRoom.Description);

      if (currentRoom.HasLamp() && !player.HasLamp())
      {
         WriteLineColored("You spot a brass lamp resting nearby.", ConsoleColor.Yellow);
      }

      if (currentRoom.HasKey() && !player.HasKey())
      {
         WriteLineColored("A glint of metal reveals a small iron key.", ConsoleColor.Yellow);
      }

      if (currentRoom.HasChest())
      {
         WriteLineColored("A heavy, locked chest is tucked against the far wall.", ConsoleColor.Cyan);
      }

      List<string> exits = CollectAvailableExits();
      if (exits.Count > 0)
      {
         WriteColored("Exits:", ConsoleColor.Gray);
         Console.WriteLine(" " + string.Join(", ", exits).ToUpperInvariant());
      }
   }

   private void RenderStatusPanel()
   {
      PrintSectionHeader("Adventurer Status");
      WriteColored("Lamp: ", ConsoleColor.Gray);
      WriteLineColored(player.HasLamp() ? "Equipped" : "Not yet found", player.HasLamp() ? ConsoleColor.Green : ConsoleColor.DarkGray);

      WriteColored("Key:  ", ConsoleColor.Gray);
      WriteLineColored(player.HasKey() ? "Safely stored" : "Still missing", player.HasKey() ? ConsoleColor.Green : ConsoleColor.DarkGray);

      if (previousRoom != null)
      {
         WriteColored("Last room: ", ConsoleColor.Gray);
         Console.WriteLine(previousRoom.Name);
      }
   }

   private void GetLamp()
   {
      if (!currentRoom.HasLamp())
      {
         WriteLineColored("There is no lamp here to take.", ConsoleColor.Yellow);
         return;
      }

      if (player.HasLamp())
      {
         WriteLineColored("You are already holding the lamp.", ConsoleColor.Yellow);
         return;
      }

      currentRoom.SetLamp(false);
      player.SetLamp(true);
      WriteLineColored("You lift the lamp. Warm light spills across the room.", ConsoleColor.Green);
   }

   private void GetKey()
   {
      if (!currentRoom.HasKey())
      {
         WriteLineColored("There is no key to collect here.", ConsoleColor.Yellow);
         return;
      }

      if (player.HasKey())
      {
         WriteLineColored("You already pocketed the key.", ConsoleColor.Yellow);
         return;
      }

      currentRoom.SetKey(false);
      player.SetKey(true);
      WriteLineColored("You tuck the key safely away.", ConsoleColor.Green);
   }

   private void OpenChest()
   {
      if (!currentRoom.HasChest())
      {
         WriteLineColored("There is no chest in this room.", ConsoleColor.Yellow);
         return;
      }

      if (!player.HasKey())
      {
         WriteLineColored("The chest is locked tight. You will need a key.", ConsoleColor.Yellow);
         return;
      }

      WriteLineColored("The lock clicks open! Inside lies the treasure of the dungeon.", ConsoleColor.Green);
      currentRoom.SetChest(false);
      gameOverState = GameOverState.Victory;
   }

   private void MoveToRoom(Room? nextRoom, string direction)
   {
      if (nextRoom == null)
      {
         WriteLineColored("A solid wall blocks your path.", ConsoleColor.Yellow);
         return;
      }

      previousRoom = currentRoom;
      currentRoom = nextRoom;
      WriteLineColored($"You move {direction}.", ConsoleColor.Cyan);
   }

   private bool CanActSafely(string command)
   {
      if (!IsRoomDarkForPlayer())
      {
         return true;
      }

      if (previousRoom == null || !command.StartsWith("GO ", StringComparison.Ordinal))
      {
         return false;
      }

      Room? intendedRoom = command switch
      {
         CommandGoNorth => currentRoom.GetNorthRoom(),
         CommandGoSouth => currentRoom.GetSouthRoom(),
         CommandGoEast => currentRoom.GetEastRoom(),
         CommandGoWest => currentRoom.GetWestRoom(),
         _ => null
      };

      return intendedRoom != null && intendedRoom == previousRoom;
   }

   private void HandleGrueEncounter()
   {
      WriteLineColored("The darkness swallows you whole as the Grue strikes!", ConsoleColor.Red);
      gameOverState = GameOverState.Grue;
   }

   private bool IsRoomDarkForPlayer()
   {
      return !currentRoom.IsLit() && !player.HasLamp();
   }

   private List<string> CollectAvailableExits()
   {
      var exits = new List<string>();

      if (currentRoom.GetNorthRoom() != null)
      {
         exits.Add("north");
      }

      if (currentRoom.GetSouthRoom() != null)
      {
         exits.Add("south");
      }

      if (currentRoom.GetEastRoom() != null)
      {
         exits.Add("east");
      }

      if (currentRoom.GetWestRoom() != null)
      {
         exits.Add("west");
      }

      return exits;
   }

   private bool IsRecognizedCommand(string input)
   {
      foreach (string command in AllCommands)
      {
         if (command == input)
         {
            return true;
         }
      }

      return false;
   }

   private void PrintSectionHeader(string label)
   {
      Console.WriteLine();
      Console.WriteLine("--------------------------------------------");
      WriteLineColored(label, ConsoleColor.Cyan);
      Console.WriteLine("--------------------------------------------");
   }

   private void WriteLineColored(string text, ConsoleColor color)
   {
      ConsoleColor previous = Console.ForegroundColor;
      Console.ForegroundColor = color;
      Console.WriteLine(text);
      Console.ForegroundColor = previous;
   }

   private void WriteColored(string text, ConsoleColor color)
   {
      ConsoleColor previous = Console.ForegroundColor;
      Console.ForegroundColor = color;
      Console.Write(text);
      Console.ForegroundColor = previous;
   }
}
