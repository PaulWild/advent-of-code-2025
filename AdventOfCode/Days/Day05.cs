using System.Runtime.InteropServices.ComTypes;

namespace AdventOfCode.Days;

public class Day05 : ISolution
{
    public string PartOne(IEnumerable<string> input)
    {
        var (ingredients, ranges) = ParseInput(input);

        var count = ingredients .Count(ingredient => ranges.Any(range => ingredient >= range.start && ingredient <= range.end));

        return count.ToString();
    }

    public string PartTwo(IEnumerable<string> input)
    {
        var (_,ranges) = ParseInput(input);

        List<(long start, long end)> newRanges =[];
        foreach (var range in ranges)
        {
            var tmpRange = range;
            for (;;)
            {
                // completely consumed by a range
                //  |----------------|
                //       |------|
                if (newRanges.Any(r => tmpRange.start >= r.start && tmpRange.end <= r.end))
                {
                    break;
                }
                // completely consumes a range
                //     |-------|
                //  |--------------------|
                if (newRanges.Any(r => tmpRange.start < r.start && tmpRange.end > r.end))
                {
                    var consumed = newRanges.First(r => tmpRange.start < r.start && tmpRange.end > r.end);
                    newRanges.Remove(consumed);
                    continue;
                }
                // starts in a range and ends out
                // |------------|
                //       |----------|
                if (newRanges.Any(r => tmpRange.start >= r.start && tmpRange.start <= r.end && tmpRange.end > r.end))
                {
                    var overlapping = newRanges.Find(r =>
                        tmpRange.start >= r.start && tmpRange.start <= r.end && tmpRange.end > r.end);
                    
                    tmpRange = (overlapping.end+1, tmpRange.end);
                    continue;
                }
                // starts out of a range and ends in
                //     |------------|
                // |----------|
                if (newRanges.Any(r => tmpRange.end >= r.start && tmpRange.end <= r.end && tmpRange.start < r.start))
                {
                    var overlapping = newRanges.Find(r => tmpRange.end >= r.start && tmpRange.end <= r.end && tmpRange.start < r.start);
                    tmpRange = (tmpRange.start, overlapping.start-1);
                    continue;
                }
                
                // nothing, add it to the ranges and get out
                newRanges.Add(tmpRange);
            }
        }
        
        return newRanges.Sum(range => 1+range.end-range.start ).ToString();
    }
    
    private static (List<long> ingredients, List<(long start, long end)> ranges) ParseInput(IEnumerable<string> input)
    {
        var parsingRanges = true;
        List<long> ingredients = [];
        List<(long start, long end)>ranges  = [];
        foreach (var line in input)
        {
            if (line == "")
            {
                parsingRanges = false;
                continue;
            }

            if (parsingRanges)
            {
                var split= line.Split('-');
                ranges.Add(( long.Parse(split[0]), long.Parse(split[1])));
            }
            else
            { 
                ingredients.Add(long.Parse(line));
            } 
        }

        return (ingredients, ranges);
    }


    public int Day => 05;
}
