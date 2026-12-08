using System.Text;

namespace AdventOfCode2026;

// https://adventofcode.com/2026/day/4
public static class Day4
{
    private const string COLOURS = "roygbv";

    public static void Run()
    {
        // Part 1
        var barcodes = File.ReadAllLines("data/day4.txt");
        var instructionCount = 0;

        foreach (var barcode in barcodes)
        {
            if (barcode.All(x => x == barcode[0]) || (barcode.Contains('?') && COLOURS.Count(barcode.Contains) == 1))
            {
                instructionCount++;
                continue;
            }

            for (var i = 2; i <= barcode.Length; i++)
            {
                var groups = new Dictionary<int, List<char>>();

                for (var j = 0; j < barcode.Length; j++)
                {
                    var key = j % i;
                    groups.TryAdd(key, []);
                    groups[key].Add(barcode[j]);
                }

                var found = true;

                foreach (var key in groups.Keys)
                {

                    if (groups[key].Distinct().Count() != 1 && (groups[key].Distinct().Count() != 2 || !groups[key].Distinct().Contains('?')))
                    {
                        found = false;
                        break;
                    }
                }

                if (found)
                {
                    instructionCount += i;
                    break;
                }
            }
        }

        Console.WriteLine($"Part 1 total instruction count: {instructionCount}");

        // Part 2
        var bigBarcode = string.Join("", barcodes);

        for (var i = 2; i <= bigBarcode.Length; i++)
        {
            var groups = new Dictionary<int, List<char>>();

            for (var j = 0; j < bigBarcode.Length; j++)
            {
                var key = j % i;
                groups.TryAdd(key, []);
                groups[key].Add(bigBarcode[j]);
            }

            var found = true;

            foreach (var key in groups.Keys)
            {
                if (groups[key].Distinct().Count() != 1 && (groups[key].Distinct().Count() != 2 || !groups[key].Distinct().Contains('?')))
                {
                    found = false;
                    break;
                }
            }

            if (found)
            {
                Console.WriteLine($"Part 2 total instruction count: {i}");
                break;
            }
        }
    }
}