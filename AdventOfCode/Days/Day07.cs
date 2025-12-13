namespace AdventOfCode.Days;

public class Day07 : ISolution
{
    public string PartOne(IEnumerable<string> input)
    {
        var (grid, start) = ParseGrid(input);
        

        var seenSplitters = new HashSet<Location>();
        var locations = new HashSet<Location> { start };

        var maxY = grid.MaxBy(x => x.Key.y).Key.y;

        for (var y = start.y; y <= maxY; y++)
        {
            var newLocations = new HashSet<Location>();
            foreach (var location in locations)
            {
                Location down = (location.x, location.y + 1);
                var isDownSplitter = grid.ContainsKey(down);

                if (isDownSplitter)
                {
                    seenSplitters.Add(location);
                    newLocations.Add((down.x-1,down.y));
                    newLocations.Add((down.x+1,down.y));
                }
                else
                {
                    newLocations.Add(down);
                }

                locations = newLocations;
            }
        }

        return seenSplitters.Count.ToString();

    }


    public string PartTwo(IEnumerable<string> input)
    {
        var (grid, start) = ParseGrid(input);
        
        var locations = new Dictionary<Location, long> { { start, 1 } };
        var maxY = grid.MaxBy(x => x.Key.y).Key.y;

        for (var y = start.y; y <= maxY; y++)
        {
            var newLocations =  new Dictionary<Location, long>();
            foreach (var location in locations)
            {
                Location down = (location.Key.x, location.Key.y + 1);
                var isDownSplitter = grid.ContainsKey(down);

                if (isDownSplitter)
                {
                    AddOrCombinePaths(newLocations,(down.x-1,down.y),location.Value );
                    AddOrCombinePaths(newLocations,(down.x+1,down.y),location.Value );
                }
                else
                {
                    AddOrCombinePaths(newLocations,down,location.Value );
                }

                locations = newLocations;
            }
        }

        return locations.Values.Sum().ToString();

    }

    private static void AddOrCombinePaths(Dictionary<Location, long> newLocations, Location location, long paths)
    {
        if (!newLocations.TryAdd(location, paths))
        {
            newLocations[location] += paths;
        }
    }

    private static (Dictionary<Location, char> grid, Location start) ParseGrid(IEnumerable<string> input)
    {
        var inputList = input.ToList();
        var start = (0, 0);
        Dictionary<Location, char> locations = [];
        for (var y = 0; y < inputList.Count; y++)
        {
            var xs = inputList[y].ToCharArray();

            for (var x = 0; x < xs.Length; x++)
            {
                if (xs[x] == '^')
                {
                    locations.Add((x, y), xs[x]);
                }
                else if (xs[x] == 'S')
                {
                    start = (x, y);
                }
            }
        }

        return (locations, start);
    }
    
    public int Day => 07;
}
