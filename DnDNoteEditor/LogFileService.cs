using System.IO.Enumeration;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

namespace DnDNoteEditor
{
    class LogFileService
    {
        private string _folderPath; /// private makes it not reable or writable outside this class, naming convention for private starts with an "_"
        public LogFileService()
        {
            ///Path.Combine allows you to name the folder (use the overload function of the Combine function 
            ///{adding "DndSessionLog", it adds /DnDSessionLog to the my documents path we're accessing})
            ///this is getting the path to the my documents folder, then adding DndSessionLog is not creating it, 
            ///we will create code later that will check if "DndSessionLog" exists in MyDocuments, if it doesn't, 
            ///that program will create it and if it does that program will save over it
            _folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "DndSessionLog");


        }
        public string SaveLog(SessionLog sessionlog) ///object is advanced variable in a way, so object has a class which is an advanced datatype
        {
            ///"!" means Not, in this context, it checks if this Directory doesn't exist. Directory = folder
            ///you can use "!" to prevent nested if statements (COMES UP IN INTERVIEWS SOMETIMES!!!)
            if (!Directory.Exists(_folderPath))
            {
                Directory.CreateDirectory(_folderPath);
            }
            public string fileName = SessionLog.Title;
        }
    }
}
