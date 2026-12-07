
namespace AdventOfCode2026;

// https://adventofcode.com/2026/day/3
public static class Day3
{
    public static void Run()
    {
        var grid = File.ReadAllLines("data/day3.txt");

        var squareCount = 0;

        // Part 1
        // for (var row = 0; row < grid.Length; row++)
        // {
        //     var cells = grid[row].ToCharArray();

        //     for(var cell = 0; cell < cells.Length; cell++)
        //     {
        //         if (cells[cell] == '#')
        //         {
        //             //System.Console.WriteLine($"init @ ({row}, {cell})");

        //             for (var checkCell = cell + 1; checkCell < cells.Length; checkCell++)
        //             {
        //                 if (cells[checkCell] != '#')
        //                     continue;

        //                 var distance = checkCell - cell;

        //                 // System.Console.WriteLine($"check square ({row}, {checkCell})");
        //                 // System.Console.WriteLine($"check square ({row + distance}, {cell})");
        //                 // System.Console.WriteLine($"check square ({row + distance}, {checkCell})\n");

        //                 if ((row + distance) < grid.Length
        //                     && grid[row + distance][cell] == '#'
        //                     && grid[row + distance][checkCell] == '#')
        //                 {
        //                     System.Console.WriteLine($"FOUND! square start @ ({row}, {cell})\n");
        //                     squareCount++;
        //                 }
        //             }

        //         }
        //     }
        // }

        // Part 2
        for (var row = 0; row < grid.Length; row++)
        {
            var cells = grid[row].ToCharArray();

            for(var cell = 0; cell < cells.Length; cell++)
            {
                if (cells[cell] != '#')
                    continue;

                for (var checkRow = row; checkRow < grid.Length; checkRow++)
                {
                    for (var checkCell = 0; checkCell < cells.Length; checkCell++)
                    {
                        if (cells[checkCell] != '#' || (checkRow == row && checkCell <= cell))
                            continue;

                        var hDistance = checkCell - cell;
                        var vDistance = checkRow - row;

                        if ((row + vDistance) < grid.Length
                            && grid[row + hDistance][cell] == '#'
                            && grid[row + hDistance][checkCell] == '#')
                        {
                            squareCount++;
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Square count: {squareCount}");
    }
}