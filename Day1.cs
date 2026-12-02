using System;

namespace AdventOfCode2026;

// https://adventofcode.com/2026/day/1
public static class Day1
{
    public static void Run()
    {
        // Part 1
        var idString = File.ReadAllLines("data/day1.txt");

        var ids = idString.Select(i => int.Parse(i));

        var top3 = ids
            .GroupBy(i => i)
            .OrderByDescending(i => i.Count())
            .Take(3)
            .Select(i => i.Key)
            .ToList();

        Console.WriteLine($"Part 1: {top3[0] * top3[1] * top3[2]}");
        
        // Part 2
        var bottom3 = ids
            .GroupBy(i => i)
            .OrderBy(i => i.Count())
            .Take(3)
            .Select(i => i.Key)
            .ToList();

        Console.WriteLine($"Part 2: {bottom3[0] * bottom3[1] * bottom3[2]}");
    }
}