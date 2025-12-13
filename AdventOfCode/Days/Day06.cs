using AdventOfCode.Common;

namespace AdventOfCode.Days;

public class Day06 : ISolution
{
    private static TU[] CombineRows<T, TU>( T[,] matrix, Func<TU,T,TU> aggregate, TU initial)
    {
        var rows = matrix.GetLength(0);
        var cols = matrix.GetLength(1);

        var toReturn = new List<TU>();
        
        for (var row = 0; row < rows; row++)
        {
            var combined = initial;
            for (var col = 0; col < cols; col++)
            {
                combined = aggregate(combined, matrix[row, col]);
            }
            toReturn.Add(combined);
        }
        
        return toReturn.ToArray();
    }

    private static T[,] Transpose<T>(T[,] matrix)
    {
        var rows = matrix.GetLength(0);
        var cols = matrix.GetLength(1);
        var transposed = new T[cols, rows];

        for (var i = 0; i < rows; i++)
        {
            for (var j = 0; j < cols; j++)
            {
                transposed[j, i] = matrix[i, j];
            }
        }

        return transposed;
    }
    
    public string PartOne(IEnumerable<string> input)
    {
        var inputList = input.ToList();
        var rows = inputList.Count() - 1;

        var operators  = inputList.Last().Split(" ", StringSplitOptions.RemoveEmptyEntries);
        var valuesLists = new List<List<long>>();

         for (int idx = 0; idx < rows; idx++)
        {
            var vals = inputList[idx].Split(" ", StringSplitOptions.RemoveEmptyEntries);
            
            
            foreach (var (value, valueIndex) in vals.WithIndex())
            {
                if (idx == 0)
                {
                    var arg = new List<long>();
                    valuesLists.Add(arg);
                }
                valuesLists[valueIndex].Add(long.Parse(value));
            }
            
        }
        
        long sum = 0;
        for (var i = 0; i < operators.Length; i++)
        {
            switch (operators[i])
            {
                case "+":
                    sum += valuesLists[i].Sum();
                    break;
                case "*":
                    sum += valuesLists[i].Aggregate((x, y) => x * y);
                    break;
            }
        }

        return sum.ToString();
    }

    public string PartTwo(IEnumerable<string> input)
    {
        var inputArray = input.ToArray();
        var inputList = inputArray.Select(x => x.ToCharArray()).ToList();
        var rows = inputList.Count-1;
        var cols = inputList[0].Length;
        
        var matrix = new char[rows, cols];
        
        for (var row = 0; row < rows; row++)
        for (var col = 0; col < cols; col++)
        {
            matrix[row, col] = inputList[row][col];
        }

        var transposed = CombineRows(Transpose(matrix), (x, y) => x + y, "");
        
        var operators  = inputArray.Last().Split(" ", StringSplitOptions.RemoveEmptyEntries);
        
        var valuesLists = new List<List<long>>();
        valuesLists.Add([]);
        
        foreach (var row in transposed)
        {
            var vals = row.Trim();
            if (vals.Length == 0)
            {
                valuesLists.Add([]);
            } else
            {
                valuesLists[^1].Add(long.Parse(vals));
            }

            
            
        }
        
        long sum = 0;
        for (var i = 0; i < operators.Length; i++)
        {
            switch (operators[i])
            {
                case "+":
                    sum += valuesLists[i].Sum();
                    break;
                case "*":
                    sum += valuesLists[i].Aggregate((x, y) => x * y);
                    break;
            }
        }

        return sum.ToString();
    }

    public int Day => 06;
}
