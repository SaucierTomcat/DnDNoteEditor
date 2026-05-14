namespace DnDNoteEditor
{
    internal class SessionLog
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
