namespace AdventOfCode2026;

// https://adventofcode.com/2026/day/5
public static class Day5
{
    public static void Run()
    {
        var buttons = File.ReadAllLines("data/day5.txt")[0]!
            .Replace("[", "")
            .Replace("]", "")
            .Split(' ')
            .ToList() ?? [];

        // Part 1
        List<List<string>> combinations = [];
        GenerateCombinationsPart1(buttons, 3, 0, [], combinations);
        Dictionary<string, int> comboResults = [];

        foreach (var combo in combinations)
        {
            GetComboTotal(comboResults, combo);
        }

        Console.WriteLine($"Part 1 unique totals in 3 presses: {comboResults.Values.Distinct().Sum()}");

        // Part 2
        HashSet<int> visited = [];
        Queue<(int, string)> toVisit = [];
        
        foreach(var button in buttons)
            toVisit.Enqueue((0, button));

        GetAllCombinationResults(buttons, toVisit, visited);

        Console.WriteLine($"Part 2 unique totals: {visited.Sum()}");
    }

    private static void GetComboTotal(Dictionary<string, int> comboResults, List<string> combo)
    {
        var comboTotal = 0;
        var comboBuilder = "";

        foreach (var button in combo)
        {
            comboBuilder += button;

            if (comboResults.TryGetValue(comboBuilder, out int value))
            {
                comboTotal = value;
                continue;
            }

            (bool error, comboTotal) = PressButton(comboTotal, button);
            if (error)
                break;

            comboResults.Add(comboBuilder, comboTotal);
        }
    }

    private static void GetAllCombinationResults(
        List<string> buttons,
        Queue<(int value, string button)> toVisit,
        HashSet<int> visited)
    {
        while(toVisit.Count > 0)
        {
            var (startVal, buttonPress) = toVisit.Dequeue();
            
            var (error, comboResult) = PressButton(startVal, buttonPress);
            visited.Add(startVal);

            if (error)
                continue;

            for (var i = 0; i < buttons.Count; i++)
            {
                if (visited.Contains(comboResult)
                    || (comboResult == 0 && InvalidMoveFromZero(buttons[i]))
                    || InvalidMoveBeyondMax(comboResult, buttons[i]))
                    continue;

                toVisit.Enqueue((comboResult, buttons[i]));
            }
        }
    }

    private static (bool error, int value) PressButton(int comboTotal, string button)
    {
        if (button.Contains('*'))
        {
            var number = int.Parse(button.Replace("*", ""));
            var mult = comboTotal * number;
            comboTotal = mult < 10_000 ? mult : comboTotal;
        }
        else if (button.Contains('/'))
        {
            if (comboTotal == 0)
                return (false, comboTotal);

            var number = int.Parse(button.Replace("/", ""));
            comboTotal /= number;
        }
        else if (button.Contains("->"))
        {
            var nums = button.Split("->");
            comboTotal = int.Parse(comboTotal.ToString().Replace(nums[0], nums[1]));
        }
        else if (button.Equals("oct"))
        {
            var oct = int.Parse(Convert.ToString(comboTotal, 8));
            comboTotal = oct < 10_000 ? oct : comboTotal;
        }
        else if (button.Equals("bksp"))
        {
            comboTotal /= 10;
        }
        else
        {
            if (comboTotal < 1000)
                comboTotal = comboTotal * 10 + int.Parse(button);
        }

        return (false, comboTotal);
    }

    private static void GenerateCombinationsPart1(
        List<string> buttons,
        int maxSize,
        int start,
        List<string> current,
        List<List<string>> allCombinations)
    {
        if (current.Count > 0)
        {
            if (InvalidMoveFromZero(buttons[0]))
                return;
            else
                allCombinations.Add(current);
        }

        if (current.Count == maxSize)
            return;

        for (var i = 0; i < buttons.Count; i++)
        {
            GenerateCombinationsPart1(buttons, maxSize, start + 1, [..current, buttons[i]], allCombinations);
        }
    }

    private static bool InvalidMoveFromZero(string button) =>
        button.StartsWith('/')
        || button.StartsWith('*')
        || button.Equals("bksp")
        || button.Equals("oct")
        || (button.Contains("->") && !button.StartsWith("0->"));

    private static bool InvalidMoveBeyondMax(int currentValue, string button) =>
        (currentValue == 9999
            && (button.Length == 3
                || button.StartsWith('*')
                || button.Equals("oct")
                || (button.Contains("->") && !button.StartsWith("9->"))))
            || (button.StartsWith('*') && currentValue >= 5000);
}