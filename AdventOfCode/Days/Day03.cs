namespace AdventOfCode.Days;

public class Day03 : ISolution
{
    private static (int max, int maxAt) FindLargetAt(int[] ints, int start, int end)
    {
        var subList = ints.Skip(start).Take(end - start).ToArray();
        var max = subList.Max();
        var maxAt = subList.IndexOf(max) + start;

        return (max, maxAt+1);
    }
    
    public string PartOne(IEnumerable<string> input)
    {
        return SwitchOnBatteries(input, 2);
    }
    
    
    public string PartTwo(IEnumerable<string> input)
    {
        return SwitchOnBatteries(input, 12);
    }

    private static string SwitchOnBatteries(IEnumerable<string> input, int numberOfBatteries)
    {
        long sum = 0;
        foreach (var line in input)
        {
            var ints = line.ToCharArray().Select(x => int.Parse(x.ToString())).ToArray();
            
            
            var batteries = new List<int>();
            var start = 0;
            for (var i = 0; i < numberOfBatteries; i++)
            {  
                var (max, maxAt) = FindLargetAt(ints, start, ints.Length-(numberOfBatteries-i-1));
                batteries.Add(max);
                start = maxAt;
            }

            sum+= long.Parse(string.Join("", batteries));

        }

        return sum.ToString();
    }


    public int Day => 03;
}
