using CasualHockeySim;

Console.WriteLine("Hello, World!");
RosterBase myRosterbase = new RosterBase();
string ans = " ";
while (ans != "exit")
    {
        Console.WriteLine("exit, save, load, add player, read");
        ans = Console.ReadLine();
        if(ans == "save")
        {
            Console.WriteLine("What save name");
            string? saveName = Console.ReadLine();
            myRosterbase.SaveDatabase(saveName);
        }
        else if (ans == "load")
        {
            Console.WriteLine("Load what save");
            string? saveName = Console.ReadLine();
            myRosterbase.loadSave(saveName);
        }
        else if(ans == "add player")
        {
            Console.WriteLine("Whats the players name");
            string? name = Console.ReadLine();
            Console.WriteLine("Whats the team id");

            long.TryParse(Console.ReadLine(), out long team);
            Console.WriteLine("Whats the overall");
            long.TryParse(Console.ReadLine(), out long overall);
            myRosterbase.insertPlayer(name, team, overall);
        }
        else if(ans == "read")
        {
            Console.WriteLine("Whats the players name");
            string? name = Console.ReadLine();
            Console.WriteLine(myRosterbase.grabPlayerFromID(name));
        }
    }
