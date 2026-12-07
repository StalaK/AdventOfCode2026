
namespace AdventOfCode2026;

// https://adventofcode.com/2026/day/3
public static class Day3
{
    public static void Run()
    {
        var grid = File.ReadAllLines("data/day3.txt");

        var squareCount = 0;

        // Part 1
        for (var row = 0; row < grid.Length; row++)
        {
            for(var cell = 0; cell < grid[row].Length; cell++)
            {
                if (!IsTree(cell, row, grid))
                    continue;

                for (var checkCell = cell + 1; checkCell < grid[row].Length; checkCell++)
                {
                    if (!IsTree(checkCell, row, grid))
                        continue;

                    var distance = checkCell - cell;

                    if ((row + distance) < grid.Length
                        && grid[row + distance][cell] == '#'
                        && grid[row + distance][checkCell] == '#')
                        squareCount++;
                }
            }
        }

        Console.WriteLine($"Part 1 square count: {squareCount}");
        squareCount = 0;

        // Part 2
        for (var row = 0; row < grid.Length; row++)
        {
            for (var cell = 0; cell < grid[row].Length; cell++)
            {
                if (!IsTree(cell, row, grid))
                    continue;

                for (var checkRow = row; checkRow < grid.Length; checkRow++)
                {
                    for (var checkCell = 0; checkCell < grid[0].Length; checkCell++)
                    {
                        // Point 2
                        if (!IsTree(checkCell, checkRow, grid))
                            continue;

                        var hDistance = checkCell - cell;
                        var vDistance = checkRow - row;

                        // Point 3
                        var x = cell + (vDistance * -1);
                        var y = row + hDistance ;

                        if (y <= row && x <= cell)
                            continue;

                        if (IsTree(x, y, grid))
                        {
                            // Point 4
                            x += hDistance;
                            y += vDistance;

                            if (IsTree(x, y, grid))
                                squareCount++;
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Part 2 square count: {squareCount}"); // 1785
    }

    private static bool IsTree(int x, int y, string[] grid) =>
        x >= 0
        && y >= 0
        && x < grid[0].Length
        && y < grid.Length
        && grid[y][x] == '#';
}