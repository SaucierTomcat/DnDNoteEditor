using System.IO;

namespace DnDNoteEditor
{
    class LogFileService ///classes job to only handle files to avoid errors affecting multiple sections of the code
    {
        private string _folderPath; ///private makes it not reable or writable outside this class, naming convention for private starts with an "_"///creates a string variable "_folderpath" 
        public LogFileService() ///method in the class LogFileService. It is a constructor, you know it is a contructor because it has the same name as the class. 
                                ///Constructors are special because they always run when you create the object out of the class, the program knows to run the constructor
                                ///because of having the same name as the class
        {

            _folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "DndSessionLog");
            ///Path.Combine allows you to name the folder (use the overload function of the Combine function 
            ///{adding "DndSessionLog", it adds /DnDSessionLog to the my documents path we're accessing})
            ///this is getting the path to the my documents folder, then adding DndSessionLog is not creating it, 
            ///we will create code later that will check if "DndSessionLog" exists in MyDocuments, if it doesn't, 
            ///that program will create it and if it does that program will save over it

        }
        public string SaveLog(SessionLog sessionLog) ///object is advanced variable in a way, so object has a class which is an advanced datatype. Defines the function that will be in charge of the log. 
                                                        ///We name the object "sessionLog"
        {
            ///"!" means Not, in this context, it checks if this Directory doesn't exist. Directory = folder
            ///you can use "!" to prevent nested if statements (COMES UP IN INTERVIEWS SOMETIMES!!!)
            if (!Directory.Exists(_folderPath))
            {
                Directory.CreateDirectory(_folderPath);
            }
            string fileName = ValidDnDFileName(sessionLog.Title + sessionLog.Date); ///replaces invalid file path characters in Title and Date before setting that as the property of fileName
                                                                                 ///setting properties of the log before we save it

            string entireFileData =
                $@"{sessionLog.Title} {sessionLog.Date}{Environment.NewLine}{Environment.NewLine}" /// Title and Date
                + $@"Locations:{Environment.NewLine}{sessionLog.Locations}{Environment.NewLine}{Environment.NewLine}"/// $ allows variables in string, @ ignores standard escape characters like /,
                + $@"MajorEvents:{Environment.NewLine}{sessionLog.MajorEvents}{Environment.NewLine}{Environment.NewLine}"
                + $@"ImportantNPCs:{Environment.NewLine}{sessionLog.ImportantNPCs}{Environment.NewLine}{Environment.NewLine}"
                + $@"Enemies:{Environment.NewLine}{sessionLog.Enemies}{Environment.NewLine}{Environment.NewLine}"
                + $@"Loot:{Environment.NewLine}{sessionLog.Loot}{Environment.NewLine}{Environment.NewLine}"
                + $@"NextGoals:{Environment.NewLine}{sessionLog.NextGoals}"; ///combining all data points to create one variable with one long string value containing the multiple data points. Stored in one spot in RAM


            string filePath = (_folderPath + "\\" + fileName + ".txt");
            File.WriteAllText(filePath, entireFileData); ///saves "entireFileData" variable to "_folderPath + fileName" path
            return filePath;
        }
        private string ValidDnDFileName(string text)
        {
            char[] invalidFileChars = Path.GetInvalidFileNameChars(); ///gets an array of invalid characters in a file name
            foreach (char c in invalidFileChars)                    ///loops through each invalid character in the array
            {
                text = text.Replace(c, '-');                        ///checks each character in text and replaces any that match the invalid character in the loop with '-'
            }
            return text;                                            ///returns updated text
            
        }

        public List<string> GetAllSessionLogs()
        {
            string[] sessionLogsInFolderPath = Directory.GetFiles(_folderPath); /// [] after string means we are creating an array of strings
            List<string> sessionLogsInFolder = new List<string>(); /// () are part of the 'new' keyword, like in: string username = new string()
            foreach (string F in sessionLogsInFolderPath)
            {
                sessionLogsInFolder.Add(Path.GetFileNameWithoutExtension(F));
            }
            return sessionLogsInFolder;
        }  

        public string ReadSessionLog(string sessionLogTitle)
        {
            string sessionLogPath = _folderPath + "\\" + sessionLogTitle + ".txt";
            return File.ReadAllText(sessionLogPath);
        }

        public bool DeleteSessionLog(string sessionLogTitle)
        {
            string sessionLogPath = _folderPath + "\\" + sessionLogTitle + ".txt";
            if (File.Exists(sessionLogPath))
            {
                File.Delete(sessionLogPath);
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
