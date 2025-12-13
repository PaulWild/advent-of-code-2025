namespace AdventOfCode.Days;

public class Day02 : ISolution
{
    public string PartOne(IEnumerable<string> input)
    {
        var ranges = input.First().Split(',').Select(x => x.Split('-').Select(long.Parse).ToList()).ToList();

        long sum = 0;
        foreach (var range in ranges)
        {
            var start = range[0];
            var end = range[1];

            for (var i = start; i <= end; i++)
            {
                var numberString = i.ToString();

                if (numberString.Length % 2 != 0)
                {
                    continue;
                }
                
                var half = numberString.Length / 2;

                if (numberString.Substring(0, half).Equals(numberString.Substring(half)))
                {
                    sum += i;
                }
                
            }

        }
        return sum.ToString();
    }

    public string PartTwo(IEnumerable<string> input)
    {
        var ranges = input.First().Split(',').Select(x => x.Split('-').Select(long.Parse).ToList()).ToList();

        long sum = 0;
        foreach (var range in ranges)
        {
            var start = range[0];
            var end = range[1];

            for (var i = start; i <= end; i++)
            {
                var numberChars = i.ToString().ToArray();
                var half = numberChars.Length / 2;
                
                for (var skip = 1; skip <= half; skip++)
                {
                    if (numberChars.Length % skip != 0) continue;
                    
                    var strings = numberChars.Chunk(skip).Select(x => new string(x)).ToList();
                    var allSame = strings.All(str => str == strings[0]);

                    if (!allSame) continue;
                    
                    sum += i;
                    break;
                }
            }

        }
        return sum.ToString();
    }

    public int Day => 02;
}
