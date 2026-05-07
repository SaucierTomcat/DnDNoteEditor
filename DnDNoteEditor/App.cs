namespace DnDNoteEditor
{
    public class App
    {
        public string MainMenu()
        {
            string? userResponse; ///creates variable, but doesn't initialize it, "?" after string means that variable is nullable or can take a null value

            Console.WriteLine("--D&D Session Journal--");
            Console.WriteLine("1. Create new session log");
            Console.WriteLine("2. View all session logs");
            Console.WriteLine("3. Read a session log");
            Console.WriteLine("4. Exit");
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
                    break;
                case "2":
                    Console.WriteLine("View all session logs");
                    break;
                case "3":
                    Console.WriteLine("Read a session log");
                    break;
                case "4":
                    Console.WriteLine("Exit");
                    break;


            }

        }

        public string GetAnOption(string? userResponse)
        {
            while (userResponse != "1" &&
                userResponse != "2" &&
                userResponse != "3" &&
                userResponse != "4")
            {
                Console.WriteLine("Please pick 1-4");
                userResponse = Console.ReadLine();
            }
            return userResponse;
        }
    }
}
