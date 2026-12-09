using System.Globalization;

namespace AdventOfCode2026;

// https://adventofcode.com/2026/day/5
public static class Day5
{
    public static void Run()
    {
        // Part 1
        var buttons = File.ReadAllLines("data/day5.txt")[0]!.Split(' ').ToList() ?? [];

        List<List<string>> combinations = [];
        GenerateCombinations(buttons, 3, 0, [], combinations);

        foreach (var combo in combinations)
        {
            Console.WriteLine($"x: {combo.Count} {string.Join(" ", combo)}");

            var comboTotal = 0;

            foreach (var button in combo)
            {
                var cleanButton = button.Replace("[", "").Replace("]", "");

                if (cleanButton.Contains('*'))
                {
                    var number = int.Parse(cleanButton.Replace("*", ""));
                    comboTotal *= number;
                }
                else if (cleanButton.Contains('/'))
                {
                    if (comboTotal == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"!!! TRYING TO DIVIDE BY ZERO. MAYBE SOMETHING WENT WRONG. {string.Join(" ", combo)}");
                        Console.ForegroundColor = ConsoleColor.White;
                        continue;
                    }

                    var number = int.Parse(cleanButton.Replace("/", ""));
                    comboTotal /= number;
                }
            }
        }

        var total = 0;

    }

    private static void GenerateCombinations(
        List<string> buttons,
        int maxSize,
        int start,
        List<string> current,
        List<List<string>> allCombinations)
    {
        if (current.Count > 0)
            allCombinations.Add(current);

        if (current.Count == maxSize)
            return;

        for (var i = 0; i < buttons.Count; i++)
        {
            GenerateCombinations(buttons, maxSize, start + 1, [..current, buttons[i]], allCombinations);
        }
    }
}