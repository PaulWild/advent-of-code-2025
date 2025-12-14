namespace AdventOfCode.Days;
using Location3 = (long x, long y, long z);

public class Day08 : ISolution
{
    private static HashSet<(Location3, Location3)> Combinations(List<Location3> locations)
    {
        var combos = new  HashSet<(Location3, Location3)>();
        for (int i=0; i<locations.Count; i++)
        for (int j = 0; j < locations.Count; j++)
        {
            if (i==j) continue;
            
            if (combos.Contains((locations[i], locations[j])) || combos.Contains((locations[j], locations[i]))) continue;
            
            combos.Add((locations[i], locations[j]));
        }

        return combos;
    }
    
    public string PartOne(IEnumerable<string> input)
    {
        List<Location3> jumpBoxes = input
            .Select(line => line.Split(',').Select(long.Parse).ToList())
            .Select(vals => (vals[0], vals[1], vals[2])).ToList();
        
        var jumpBoxCombos = Combinations(jumpBoxes);

        Dictionary<(Location3, Location3), double> combinations = new();
        foreach (var jumpBoxCombo in jumpBoxCombos)
        {
            var distance = Math.Sqrt(Math.Pow(jumpBoxCombo.Item1.x - jumpBoxCombo.Item2.x, 2) +
                      Math.Pow(jumpBoxCombo.Item1.y - jumpBoxCombo.Item2.y, 2) +
                      Math.Pow(jumpBoxCombo.Item1.z - jumpBoxCombo.Item2.z, 2));
            combinations.Add(jumpBoxCombo, distance);
        }

        var circuits = jumpBoxes.Select(x => new HashSet<Location3> {x}).ToList();
        
        foreach (var combo in combinations.OrderBy(kvp => kvp.Value).Select(x => x.Key).Take(1000))
        {
            List<HashSet<Location3>> newCircuits = [];
            HashSet<Location3> newCircuit = [];
            var included = false;

            
            foreach (var circuit in circuits)
            {
                if (circuit.Contains(combo.Item1) && circuit.Contains(combo.Item2))
                {
                    newCircuits.Add(circuit);
                } 
                else if (circuit.Contains(combo.Item1) || circuit.Contains(combo.Item2))
                {
                    foreach (var c in circuit)
                    {
                        newCircuit.Add(c);
                    }
                    newCircuit.Add(combo.Item1);
                    newCircuit.Add(combo.Item2);
                    included = true;
                }
                else
                {
                    newCircuits.Add(circuit);
                }
            }

            circuits = newCircuits;
            circuits.Add(included ? newCircuit : [combo.Item1, combo.Item2]);
        }
        
        return circuits.Select(x => x.Count).OrderDescending().Take(3).Aggregate((x,y) => x * y).ToString();   
    }

    public string PartTwo(IEnumerable<string> input)
    {
        List<Location3> jumpBoxes = input
            .Select(line => line.Split(',').Select(long.Parse).ToList())
            .Select(vals => (vals[0], vals[1], vals[2])).ToList();
        
        var jumpBoxCombos = Combinations(jumpBoxes);

        Dictionary<(Location3, Location3), double> combinations = new();
        foreach (var jumpBoxCombo in jumpBoxCombos)
        {
            var distance = Math.Sqrt(Math.Pow(jumpBoxCombo.Item1.x - jumpBoxCombo.Item2.x, 2) +
                                     Math.Pow(jumpBoxCombo.Item1.y - jumpBoxCombo.Item2.y, 2) +
                                     Math.Pow(jumpBoxCombo.Item1.z - jumpBoxCombo.Item2.z, 2));
            combinations.Add(jumpBoxCombo, distance);
        }

        var circuits = jumpBoxes.Select(x => new HashSet<Location3> {x}).ToList();

        foreach (var combo in combinations.OrderBy(kvp => kvp.Value).Select(x => x.Key))
        {
            List<HashSet<Location3>> newCircuits = [];
            HashSet<Location3> newCircuit = [];
            var included = false;

            
            foreach (var circuit in circuits)
            {
                if (circuit.Contains(combo.Item1) && circuit.Contains(combo.Item2))
                {
                    newCircuits.Add(circuit);
                    continue;
                } 
                
                if (circuit.Contains(combo.Item1) || circuit.Contains(combo.Item2))
                {
                    foreach (var c in circuit)
                    {
                        newCircuit.Add(c);
                    }
                    newCircuit.Add(combo.Item1);
                    newCircuit.Add(combo.Item2);
                    included = true;
                }
                else
                {
                    newCircuits.Add(circuit);
                }
            }

            circuits = newCircuits;
            if (included)
            {            
                circuits.Add(newCircuit);
            }
            else
            {
                circuits.Add([combo.Item1, combo.Item2]);
            }

            if (circuits.Any(x => x.Count== jumpBoxes.Count))
            {
                return (combo.Item1.x * combo.Item2.x).ToString();
            }
        }
        
        throw new Exception("No circuit found");
        
    }

    public int Day => 08;
}
