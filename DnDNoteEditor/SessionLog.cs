namespace DnDNoteEditor
{
    internal class SessionLog ///we created this to represent a session log. This is sort of the shape of the data of a session log. Lines 5-12 are defining the properties, line 14 is the constructor.
                                ///when you create the session log object, you will need to pass in arguments to the properties in line 14. Lines 16-23 are setting the values of properties equal to the argument's values passed in.
                                ///Constructor is contructing the object. (If class is a blueprint, constructor could kind of be thought of as gathering (some of) the actual parts.)
                                ///contructors are typically involved in setting inital values, but can be used for various things
    {
        public string Title;
        public string Date;
        public string Locations;
        public string MajorEvents;
        public string ImportantNPCs;
        public string Enemies;
        public string Loot;
        public string NextGoals;
        public SessionLog(string title, string date, string locations, string majorEvents, string importantNPCs, string enemies, string loot, string nextGoals)
        {
            Title = title;
            Date = date;
            Locations = locations;
            MajorEvents = majorEvents;
            ImportantNPCs = importantNPCs;
            Enemies = enemies;
            Loot = loot;
            NextGoals = nextGoals;
        }
    }
}
