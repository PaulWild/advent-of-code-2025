using AdventOfCode.Common;

namespace AdventOfCode.Days;

public class Day04 : ISolution
{
    public string PartOne(IEnumerable<string> input)
    {
        var locations = ParseGrid(input);

        return locations.Count(kvp => locations.AllNeighbours(kvp.Key).Count() < 4).ToString();
    }
    
    public string PartTwo(IEnumerable<string> input)
    {
        var locations = ParseGrid(input);

        var removed = 0;
        while (true)
        {
            var accessibleLocations = locations.Where(kvp => locations.AllNeighbours(kvp.Key).Count() < 4).ToList();
            if (accessibleLocations.Count == 0) break;

            foreach (var location in accessibleLocations)
            {
                locations.Remove(location.Key);
                removed++;
            }
            
        }

        return removed.ToString();
    }
    
    private static Dictionary<Location, char> ParseGrid(IEnumerable<string> input)
    {
        var inputList = input.ToList();
        Dictionary<Location, char> locations = [];
        for (var y = 0; y < inputList.Count; y++)
        {
            var xs = inputList[y].ToCharArray();

            for (var x = 0; x < xs.Length; x++)
            {
                if (xs[x] == '@')
                {
                    locations.Add((x, y), '@');
                }
            }
        }

        return locations;
    }


    public int Day => 04;
}
