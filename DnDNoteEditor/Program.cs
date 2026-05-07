
using DnDNoteEditor;

public class Program
{
    static void Main()      ///don't have to create an object of the main method, hence static, not public
    {
        App app = new App(); ///creating an object of the app class
        app.Run();        ///calling the object of the MainMenu function
    }
}