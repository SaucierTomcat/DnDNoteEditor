using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DnDNoteEditor
{
    public class App
    {
        private LogFileService _logFileService; ///Standard convention to start private variables with underscore local variable, saying that every app has a _logFileService
        public App()
        {
            _logFileService = new LogFileService(); ///creating a new object of the class, dependency injection, give that app a value on startup
        }
        public string MainMenu()
        {
            string? userResponse; ///creates variable, but doesn't initialize it, "?" after string means that variable is nullable or can take a null value

            Console.WriteLine("--D&D Session Journal--");
            Console.WriteLine("1. Create new session log");
            Console.WriteLine("2. View all session logs");
            Console.WriteLine("3. Read a session log");
            Console.WriteLine("4. Delete a session log");
            Console.WriteLine("5. Exit");
            Console.WriteLine("Choose an Option: ");

            userResponse = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(userResponse))
            {
                Console.WriteLine("Please pick an option");
                userResponse = Console.ReadLine();
            }
            return userResponse;
        }

        public void Run()
        {
            string userResponse = MainMenu();
            userResponse = GetAnOption(userResponse);
            switch (userResponse)
            {
                case "1":
                    Console.WriteLine("Create new session log");
                    string filePath = CreateNewLog();
                    Console.WriteLine($@"Log created and saved to {filePath}");
                    break;
                case "2":
                    Console.WriteLine("View all session logs");
                    break;
                case "3":
                    Console.WriteLine("Read a session log");
                    break;
                case "4":
                    Console.WriteLine("Delete a session log");
                    break;
                case "5":
                    Console.WriteLine("Exit");
                    break;


            }

        }

        public string GetAnOption(string? userResponse)
        {
            while (userResponse != "1" &&
                userResponse != "2" &&
                userResponse != "3" &&
                userResponse != "4" &&
                userResponse != "5")
            {
                Console.WriteLine("Please pick 1-5");
                userResponse = Console.ReadLine();
            }
            return userResponse;
        }

        public string CreateNewLog()
        {
            Console.WriteLine("Write your Session Title: ");
            string sessionTitle = Console.ReadLine();
            Console.WriteLine("Write the Session Date: ");
            string sessionDate = Console.ReadLine();
            Console.WriteLine("Write the Session's Locations: ");
            string sessionLocations = Console.ReadLine();
            Console.WriteLine("Write the Session's Major Events: ");
            string sessionMajorEvents = Console.ReadLine();
            Console.WriteLine("Write the Session's Important NPCs: ");
            string sessionImportantNPCs = Console.ReadLine();
            Console.WriteLine("Write the Session's Enemies: ");
            string sessionEnemies = Console.ReadLine();
            Console.WriteLine("Write the Loot earned during the Session: ");
            string sessionLoot = Console.ReadLine();
            Console.WriteLine("Write the Next Goals after the Session: ");
            string sessionNextGoals = Console.ReadLine();


            SessionLog sessionLog = new SessionLog(
                sessionTitle, 
                sessionDate, 
                sessionLocations, 
                sessionMajorEvents,
                sessionImportantNPCs,
                sessionEnemies,
                sessionLoot,
                sessionNextGoals); ///creating a new object of the SessionLog class utilizing
                                   ///the users input data

            string filePath = _logFileService.SaveLog(sessionLog); ///saves sessionLog data and then assigns what SaveLog returns, which is the filePath from SaveLog
            return filePath;
            
        }
    }
}
