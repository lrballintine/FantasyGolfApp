using f26_pa1_lrballintine.Models;

namespace f26_pa1_lrballintine.Data;

// Keeps golfers in two CSV files in the AppData folder:
//   AppData/golfers.csv - golfers available to pick
//   AppData/myteam.csv  - golfers on my team
// Adding a golfer to the team moves their row from golfers.csv to myteam.csv,
// and removing them moves it back.
public class GolferStore
{
    private const string Header = "Id,Name";
    private readonly string _golfersFile;
    private readonly string _teamFile;
    private readonly object _lock = new();

    public GolferStore(IWebHostEnvironment env)
    {
        string dataFolder = Path.Combine(env.ContentRootPath, "AppData");
        Directory.CreateDirectory(dataFolder);

        _golfersFile = Path.Combine(dataFolder, "golfers.csv");
        _teamFile = Path.Combine(dataFolder, "myteam.csv");

        if (!File.Exists(_golfersFile))
        {
            WriteCsv(_golfersFile, SeedGolfers());
        }
        if (!File.Exists(_teamFile))
        {
            WriteCsv(_teamFile, new List<Golfer>());
        }
    }

    public List<Golfer> GetAvailable()
    {
        lock (_lock)
        {
            return ReadCsv(_golfersFile);
        }
    }

    public List<Golfer> GetTeam()
    {
        lock (_lock)
        {
            return ReadCsv(_teamFile);
        }
    }

    // Moves a golfer from golfers.csv to myteam.csv. Returns null if not found.
    public Golfer? AddToTeam(int id)
    {
        lock (_lock)
        {
            return Move(id, _golfersFile, _teamFile);
        }
    }

    // Moves a golfer from myteam.csv back to golfers.csv. Returns null if not found.
    public Golfer? RemoveFromTeam(int id)
    {
        lock (_lock)
        {
            return Move(id, _teamFile, _golfersFile);
        }
    }

    private static Golfer? Move(int id, string fromFile, string toFile)
    {
        List<Golfer> from = ReadCsv(fromFile);
        Golfer? golfer = from.FirstOrDefault(g => g.Id == id);
        if (golfer == null)
        {
            return null;
        }

        List<Golfer> to = ReadCsv(toFile);
        from.Remove(golfer);
        to.Add(golfer);

        WriteCsv(fromFile, from);
        WriteCsv(toFile, to);
        return golfer;
    }

    private static List<Golfer> ReadCsv(string filePath)
    {
        List<Golfer> golfers = new List<Golfer>();
        string[] lines = File.ReadAllLines(filePath);

        // Skip the header row
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (line == "")
            {
                continue;
            }

            // Split on the first comma only, so the name is everything after the Id
            int comma = line.IndexOf(',');
            golfers.Add(new Golfer
            {
                Id = int.Parse(line.Substring(0, comma)),
                Name = line.Substring(comma + 1)
            });
        }

        // Keep golfers in ranking order no matter which file they came back from
        return golfers.OrderBy(g => g.Id).ToList();
    }

    private static void WriteCsv(string filePath, List<Golfer> golfers)
    {
        List<string> lines = new List<string> { Header };
        foreach (Golfer golfer in golfers.OrderBy(g => g.Id))
        {
            lines.Add(golfer.Id + "," + golfer.Name);
        }
        File.WriteAllLines(filePath, lines);
    }

    // Starting list, used only if golfers.csv doesn't exist yet
    private static List<Golfer> SeedGolfers()
    {
        string[] names =
        {
            "Scottie Scheffler",
            "Rory Mcilroy",
            "Cam Young",
            "Matt Fitzpatrick",
            "Wyndham Clark",
            "Russell Henly",
            "Chris Gotterup",
            "Tommy Fleetwood",
            "Sam Burns",
            "Collin Morikowa"
        };

        List<Golfer> golfers = new List<Golfer>();
        for (int i = 0; i < names.Length; i++)
        {
            golfers.Add(new Golfer { Id = i + 1, Name = names[i] });
        }
        return golfers;
    }
}
