namespace CasualHockeySim;

using Dapper;
using Microsoft.Data.Sqlite;
using System;
using System.IO;
using System.Text.Json;

public record TeamImport(long Id, string Name, string City);
public record PlayerImport(
    int Id,
    string FirstName,
    string LastName,
    int TeamId,
    int Overall,
    string Height,
    int Weight,
    string Birthplace,
    // Skating
    int Speed,
    int Acceleration,
    int Agility,
    int Stopping,
    int BackwardsSpeed,
    int BackwardsAgility,
    // Shooting
    int WristShotPower,
    int WristShotAccuracy,
    int SlapShotPower,
    int SlapShotAccuracy,
    int Deception,
    // Hands / Passing
    int StickHandling,
    int Deking,
    int PassingAccuracy,
    int Receiving,
    int PassingPower,
    // Physical
    int Strength,
    int BodyChecking,
    int BoardBattles,
    int Fighting,
    int Reactions,
    // Hockey IQ
    int DefAwareness,
    int OffAwareness,
    int Vision
)
{
    public PlayerImport() : this(
        0, "", "", 0, 0, "", 0, "",
        0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0,
        0, 0, 0, 0, 0,
        0, 0, 0, 0, 0,
        0, 0, 0
    )
    { }
    public static PlayerImport CreateDefault(string fullName)
    {
        string trimmed = fullName.Trim();
        string[] parts = trimmed.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);

        string firstName = parts.Length > 0 ? parts[0] : "";
        string lastName = parts.Length > 1 ? parts[1] : "";

        return new PlayerImport
        {
            Id = 0,
            FirstName = firstName,
            LastName = lastName,
            TeamId = 0,
            Overall = 70,
            Height = "6'0\"",
            Weight = 190,
            Birthplace = "Unknown",
            Speed = 70,
            Acceleration = 70,
            Agility = 70,
            Stopping = 70,
            BackwardsSpeed = 70,
            BackwardsAgility = 70,
            WristShotPower = 70,
            WristShotAccuracy = 70,
            SlapShotPower = 70,
            SlapShotAccuracy = 70,
            Deception = 70,
            StickHandling = 70,
            Deking = 70,
            PassingAccuracy = 70,
            Receiving = 70,
            PassingPower = 70,
            Strength = 70,
            BodyChecking = 70,
            BoardBattles = 70,
            Fighting = 50,
            Reactions = 70,
            DefAwareness = 70,
            OffAwareness = 70,
            Vision = 70
        };
    }
}
public partial class RosterBase(string teamsFilePath = "Data/defaultTeams.json", string playersFilePath = "Data/defaultPlayers.json")
{
    private readonly string _teamsFilePath = string.IsNullOrWhiteSpace(teamsFilePath)
            ? "Data/defaultTeams.json"
            : teamsFilePath;

    private readonly string _playersFilePath = string.IsNullOrWhiteSpace(playersFilePath)
        ? "Data/defaultPlayers.json"
        : playersFilePath;
    private readonly string _connectionString = $"Data Source=league.db";
    private SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        connection.Execute("PRAGMA journal_mode = WAL; PRAGMA foreign_keys = ON;");
        return connection;
    }
    public void buildRosters()
        {
            // making database schema

            using var connection = OpenConnection();

        connection.Execute("""
            CREATE TABLE IF NOT EXISTS Teams (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL UNIQUE,
                City TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Players (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                FirstName TEXT NOT NULL,
                LastName TEXT NOT NULL,
                TeamId INTEGER,
                Overall INTEGER,
                Height TEXT,
                Weight INTEGER,
                Birthplace TEXT,
                Speed INTEGER,
                Acceleration INTEGER,
                Agility INTEGER,
                Stopping INTEGER,
                BackwardsSpeed INTEGER,
                BackwardsAgility INTEGER,
                WristShotPower INTEGER,
                WristShotAccuracy INTEGER,
                SlapShotPower INTEGER,
                SlapShotAccuracy INTEGER,
                Deception INTEGER,
                StickHandling INTEGER,
                Deking INTEGER,
                PassingAccuracy INTEGER,
                Receiving INTEGER,
                PassingPower INTEGER,
                Strength INTEGER,
                BodyChecking INTEGER,
                BoardBattles INTEGER,
                Fighting INTEGER,
                Reactions INTEGER,
                DefAwareness INTEGER,
                OffAwareness INTEGER,
                Vision INTEGER,
                FOREIGN KEY (TeamId) REFERENCES Teams(Id)
            );

            CREATE INDEX IF NOT EXISTS idx_players_teamid ON Players(TeamId);
            """);
        if (!File.Exists(_teamsFilePath))
            {
                throw new FileNotFoundException($"Team File not Found at: {Path.GetFullPath(_teamsFilePath)}");
            }
            if (!File.Exists(_playersFilePath))
            {
                throw new FileNotFoundException($"Player File not Found at: {Path.GetFullPath(_playersFilePath)}");
            }
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            using FileStream teamStream = File.OpenRead(_teamsFilePath);
            var teams = JsonSerializer.Deserialize<List<TeamImport>>(teamStream, options) ?? [];

            using FileStream playerStream = File.OpenRead(_playersFilePath);
            var players = JsonSerializer.Deserialize<List<PlayerImport>>(playerStream, options) ?? [];

            using var transaction = connection.BeginTransaction();

            try
            {
                // insert teams
                connection.Execute("""
                INSERT INTO Teams (Id, Name, City) VALUES (@Id, @Name, @City)
                ON CONFLICT(Id) DO UPDATE SET Name = excluded.Name;
                """,
                    teams,
                    transaction
                );

            // insert players
            connection.Execute("""
                INSERT INTO Players (
                    Id, FirstName, LastName, TeamId, Overall, Height, Weight, Birthplace,
                    Speed, Acceleration, Agility, Stopping, BackwardsSpeed, BackwardsAgility,
                    WristShotPower, WristShotAccuracy, SlapShotPower, SlapShotAccuracy, Deception,
                    StickHandling, Deking, PassingAccuracy, Receiving, PassingPower,
                    Strength, BodyChecking, BoardBattles, Fighting, Reactions,
                    DefAwareness, OffAwareness, Vision
                ) VALUES (
                    @Id, @FirstName, @LastName, @TeamId, @Overall, @Height, @Weight, @Birthplace,
                    @Speed, @Acceleration, @Agility, @Stopping, @BackwardsSpeed, @BackwardsAgility,
                    @WristShotPower, @WristShotAccuracy, @SlapShotPower, @SlapShotAccuracy, @Deception,
                    @StickHandling, @Deking, @PassingAccuracy, @Receiving, @PassingPower,
                    @Strength, @BodyChecking, @BoardBattles, @Fighting, @Reactions,
                    @DefAwareness, @OffAwareness, @Vision
                )
                ON CONFLICT(Id) DO UPDATE SET
                    FirstName = excluded.FirstName,
                    LastName = excluded.LastName,
                    TeamId = excluded.TeamId,
                    Overall = excluded.Overall,
                    Height = excluded.Height,
                    Weight = excluded.Weight,
                    Birthplace = excluded.Birthplace,
                    Speed = excluded.Speed,
                    Acceleration = excluded.Acceleration,
                    Agility = excluded.Agility,
                    Stopping = excluded.Stopping,
                    BackwardsSpeed = excluded.BackwardsSpeed,
                    BackwardsAgility = excluded.BackwardsAgility,
                    WristShotPower = excluded.WristShotPower,
                    WristShotAccuracy = excluded.WristShotAccuracy,
                    SlapShotPower = excluded.SlapShotPower,
                    SlapShotAccuracy = excluded.SlapShotAccuracy,
                    Deception = excluded.Deception,
                    StickHandling = excluded.StickHandling,
                    Deking = excluded.Deking,
                    PassingAccuracy = excluded.PassingAccuracy,
                    Receiving = excluded.Receiving,
                    PassingPower = excluded.PassingPower,
                    Strength = excluded.Strength,
                    BodyChecking = excluded.BodyChecking,
                    BoardBattles = excluded.BoardBattles,
                    Fighting = excluded.Fighting,
                    Reactions = excluded.Reactions,
                    DefAwareness = excluded.DefAwareness,
                    OffAwareness = excluded.OffAwareness,
                    Vision = excluded.Vision;
                """,
            players,
            transaction
            );

            transaction.Commit();
                Console.WriteLine($"Imported {teams.Count} teams and {players.Count} players.");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Console.WriteLine($"Import failed: {ex.Message}");
            }
        connection.Close();
        }
    public void SaveDatabase(string saveName)
    {
        if (string.IsNullOrWhiteSpace(saveName) || saveName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            throw new ArgumentException("Invalid save name.", nameof(saveName));
        }
        string destinationPath = Path.Combine("Saves", $"{saveName}.db");
        Directory.CreateDirectory("Saves");

        using var connection = OpenConnection();
        using var destination = new SqliteConnection($"Data Source={destinationPath};Pooling=False;");
        destination.Open();

        connection.BackupDatabase(destination);
        Console.WriteLine($"Saved to: {Path.GetFullPath(destinationPath)}");
    }

    public void loadSave(string saveName)
    {
        string savePath = Path.Combine("Saves", $"{saveName}.db");
        Directory.CreateDirectory("Saves");
        using var connection = OpenConnection();
        using var destination = new SqliteConnection($"Data Source={savePath}");
        destination.Open();
        destination.BackupDatabase(connection);
    }
    public PlayerImport grabPlayerFromID(string id)
    {
        using var connection = OpenConnection();
        return connection.QuerySingleOrDefault<PlayerImport>("SELECT * FROM Players WHERE Id = @Id;", new { Id = id });
    }
    public long insertPlayer(PlayerImport player)
    {
        using var connection = OpenConnection();
        return connection.ExecuteScalar<long>("""
        INSERT INTO Players (
            FirstName, LastName, TeamId, Overall, Height, Weight, Birthplace,
            Speed, Acceleration, Agility, Stopping, BackwardsSpeed, BackwardsAgility,
            WristShotPower, WristShotAccuracy, SlapShotPower, SlapShotAccuracy, Deception,
            StickHandling, Deking, PassingAccuracy, Receiving, PassingPower,
            Strength, BodyChecking, BoardBattles, Fighting, Reactions,
            DefAwareness, OffAwareness, Vision
        ) VALUES (
            @FirstName, @LastName, @TeamId, @Overall, @Height, @Weight, @Birthplace,
            @Speed, @Acceleration, @Agility, @Stopping, @BackwardsSpeed, @BackwardsAgility,
            @WristShotPower, @WristShotAccuracy, @SlapShotPower, @SlapShotAccuracy, @Deception,
            @StickHandling, @Deking, @PassingAccuracy, @Receiving, @PassingPower,
            @Strength, @BodyChecking, @BoardBattles, @Fighting, @Reactions,
            @DefAwareness, @OffAwareness, @Vision
        );
        SELECT last_insert_rowid();
        """,
            player
        );
    }
}
