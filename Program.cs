using CasualHockeySim;

Console.WriteLine("Hello, World!");
RosterBase myRosterbase = new RosterBase();
myRosterbase.buildRosters();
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
        else if (ans == "add player")
        {
            Console.WriteLine("Whats the players name");
            string name = Console.ReadLine() ?? "";

            Console.WriteLine("Whats the team id");
            int.TryParse(Console.ReadLine(), out int team);

            Console.WriteLine("Whats the overall");
            int.TryParse(Console.ReadLine(), out int overall);

            myRosterbase.insertPlayer(PlayerImport.CreateDefault(name) with
            {
                TeamId = team,
                Overall = overall
            });
        }
    else if(ans == "read")
        {
            Console.WriteLine("Whats the players name");
            string? name = Console.ReadLine();
            Console.WriteLine(myRosterbase.grabPlayerFromID(name));
        }
    }
