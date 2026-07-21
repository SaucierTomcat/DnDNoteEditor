namespace DnDNoteEditor
{
    public class App
    {
        private LogFileService _logFileService; ///Standard convention to start private variables with underscore local variable, saying that every app has a _logFileService
        public App()
        {
            _logFileService = new LogFileService(); ///creating a new object of the class, dependency injection, give that app a value on startup
        }
        public int MainMenu()
        {
            int userResponse; ///creates variable, but doesn't initialize it, "?" after string means that variable is nullable or can take a null value

            Console.WriteLine("--D&D Session Journal--");
            Console.WriteLine("1. Create new session log");
            Console.WriteLine("2. View all session logs");
            Console.WriteLine("3. Read a session log");
            Console.WriteLine("4. Delete a session log");
            Console.WriteLine("5. Exit");
            Console.WriteLine("Choose an Option: ");

            userResponse = CheckIfInList(1, 5, "Please select an option", "Pick 1-5 from the list");

            //userResponse = Console.ReadLine();

            //while (string.IsNullOrWhiteSpace(userResponse))
            //{
            //    Console.WriteLine("Please pick an option");
            //    userResponse = Console.ReadLine();
            //}
            return userResponse;
        }

        public void Run()
        {
            int userResponse = MainMenu();
            
            //userResponse = GetAnOption(userResponse);
            switch (userResponse)
            {
                case 1:
                    Console.WriteLine("Create new session log");
                    string filePath = CreateNewLog();
                    Console.WriteLine($@"Log created and saved to {filePath}");
                    break;
                case 2:
                    Console.WriteLine("View all session logs");
                    ViewAllSessionLogs();
                    break;
                case 3:
                    Console.WriteLine("Read a session log");
                    ViewSessionLog();
                    break;
                case 4:
                    Console.WriteLine("Delete a session log");
                    DeleteSessionLog();
                    break;
                case 5:
                    Console.WriteLine("Exit");
                    break;


            }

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

        public void ViewAllSessionLogs()
        {
            List<string> GetAllSessionLogs = _logFileService.GetAllSessionLogs(); /// creating GetSessionLog into a variable to avoid creating new instances each time it is used, saving it to RAM
                                                                                  /// Separates responsibilites to allow App to focus on doing the app stuff and LogFilService can focus on the log stuff
            Console.WriteLine("List of Session Logs:");
            for (int i = 0; i < GetAllSessionLogs.Count; i++)
            {
                Console.WriteLine($@"{i + 1}. {GetAllSessionLogs[i]}");
            }
        }
        public void ViewSessionLog()
        {
            List<string> GetAllSessionLogs = _logFileService.GetAllSessionLogs(); 
                                                                                  
            Console.WriteLine("List of Session Logs:");
            for (int i = 0; i < GetAllSessionLogs.Count; i++)
            {
                Console.WriteLine($@"{i+1}. {GetAllSessionLogs[i]}");
            }
            int desiredSessionNumber = CheckIfInList(1, GetAllSessionLogs.Count, "Which session log would you like to view?", "That number was not in the folder, please pick a number within the list");

            Console.WriteLine(_logFileService.ReadSessionLog(GetAllSessionLogs[desiredSessionNumber - 1]));
        }

        public void DeleteSessionLog()
        {
            List<string> GetAllSessionLogs = _logFileService.GetAllSessionLogs();

            Console.WriteLine("List of Session Logs:");
            for (int i = 0; i < GetAllSessionLogs.Count; i++)
            {
                Console.WriteLine($@"{i + 1}. {GetAllSessionLogs[i]}");
            }
            int desiredSessionNumber = CheckIfInList(1, GetAllSessionLogs.Count, "Which session log would you like to delete?", "That number was not in the folder, please pick a number within the list");

            if (_logFileService.DeleteSessionLog(GetAllSessionLogs[desiredSessionNumber - 1]))
            {
                Console.WriteLine($@"Session {GetAllSessionLogs[desiredSessionNumber - 1]} was successfully deleted!");
            }
            else
            {
                Console.WriteLine("File not found.");
            }
        }

        private int CheckIfInList(int minimum, int maximum, string startMessage, string repeatMessage) ///this method/function is an input validation, it's making sure the user input is in the range
        {
            while (true)
            {
                Console.WriteLine(Environment.NewLine + startMessage);
                string start = Console.ReadLine();
                if (int.TryParse(start, out int startInt)) ///converts to a number if possible
                {
                    if (startInt >= minimum && ///checks if the number is withing the range
                        startInt <= maximum)
                    {
                        Console.WriteLine("");
                        return startInt; ///if the number is in the range, it breaks the loop and returns that number choice
                    }
                }
                Console.WriteLine(repeatMessage);
            }
        }
    }
}
