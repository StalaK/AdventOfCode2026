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
            Console.WriteLine($"\n** {barcode}");

            if (OneInstruction(barcode))
            {
                instructionCount++;
                continue;
            }

            for (var frame = 1; frame <= barcode.Length; frame++)
            {
                var instructions = barcode[..frame];
                var builder = new StringBuilder();

                for (var i = 0; i < barcode.Length; i++)
                {
                    builder.Append(instructions[i % instructions.Length]);
                }

                Console.WriteLine(builder.ToString());

                if (AreEqual(builder.ToString(), barcode))
                {
                    Console.WriteLine($"** MATCH: {instructions}");
                    instructionCount += instructions.Length;
                    break;
                }
            }
        }

        Console.WriteLine($"Total instruction count: {instructionCount}");
    }

    private static bool AreEqual(string recreation, string barcode)
    {
        for (var i = 0; i < recreation.Length; i++)
        {
            if (barcode[i] != '?' && recreation[i] != barcode[i])
                return false;

            var qCount = recreation.Count(c => c == '?');

            for (var j = 0; j < qCount; j++)
            {
                
            }
        }

        return true;
    }

    private static bool OneInstruction(string barcode) => AllQs(barcode) || AllButOneQ(barcode) || OnlyOneOtherChar(barcode);
    private static bool AllQs(string barcode) => barcode.All(x => x == '?');
    private static bool AllButOneQ(string barcode) => barcode.Count(x => x == '?') == barcode.Length - 1;
    private static bool OnlyOneOtherChar(string barcode) => barcode.Contains('?') && COLOURS.Count(barcode.Contains) == 1;
}