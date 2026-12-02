using System;

namespace AdventOfCode2026;

// https://adventofcode.com/2026/day/2
public static class Day2
{
    public static void Run()
    {
        var instructions = File.ReadAllLines("data/day2.txt")[0].ToCharArray();

        var seq = new Dictionary<char, int>
        {
            {'r', 0},
            {'o', 1},
            {'y', 2},
            {'g', 3},
            {'b', 4},
            {'v', 5}
        };

        // Part 1
        var currentPos = 0;
        var distance = 0;

        foreach (var instruction in instructions)
        {
            var newPos = seq[instruction];

            distance += newPos <= currentPos
                ? seq.Count - currentPos + newPos
                : Math.Abs(currentPos - newPos);

            currentPos = newPos;
        }

        Console.WriteLine($"Part 1: {distance}");

        // Part 2
        var sortedInstruction = instructions
            .Select(i => seq[i] == 0 ? 6 : seq[i])
            .OrderByDescending(i => i);

        currentPos = 0;
        distance = 0;

        foreach (var instruction in sortedInstruction)
        {
            distance += instruction <= currentPos
                ? seq.Count - currentPos + instruction
                : Math.Abs(currentPos - instruction);

            currentPos = instruction;
        }

        Console.WriteLine($"Part 2: {distance}");
    }
}