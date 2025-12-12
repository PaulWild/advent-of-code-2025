using System.Text.RegularExpressions;
using AdventOfCode.Common;

namespace AdventOfCode.Days;

public partial class Day01 : ISolution
{
    public string PartOne(IEnumerable<string> input)
    {
        var position = 50;
        var timesAtZero = 0;
        
        foreach (var line in input)
        {
            var regex = Day01Regex();
            var match = regex.Match(line);
            
            var direction = match.Groups[1].Value;
            var value = int.Parse(match.Groups[2].Value);

            position = direction switch
            {
                "R" =>  Grid.Mod(position + value,  100),
                "L" =>  Grid.Mod(position - value, 100),
                _ => position
            };

            if (position == 0)
            {
                timesAtZero++;
            }
            
        }
        return timesAtZero.ToString();
    }

    public string PartTwo(IEnumerable<string> input)
    {
        var position = 50;
        var timesAtZero = 0;
        
        foreach (var line in input)
        {
            var regex = Day01Regex();
            var match = regex.Match(line);
            
            var direction = match.Groups[1].Value;
            var value = int.Parse(match.Groups[2].Value);
            
            var tmpPosition = direction switch
            {
                "R" => position + value,
                "L" => position - value,
                _ => position
            };

            switch (tmpPosition)
            {
                case 0:
                    timesAtZero++;
                    break;
                case < 0:
                    timesAtZero += position== 0 ? Math.Abs(tmpPosition)/ 100 :  Math.Abs(tmpPosition)/ 100+1;
                    break;
                case > 99:
                    timesAtZero += tmpPosition / 100 ;
                    break;
            }
            
            position = direction switch
            {
                "R" =>  Grid.Mod(position + value,  100),
                "L" =>  Grid.Mod(position - value, 100),
                _ => position
            };
        }
        return timesAtZero.ToString();
    }

    public int Day => 01;

    [GeneratedRegex("(L|R)(\\d+)", RegexOptions.Compiled)]
    private static partial Regex Day01Regex();
}
