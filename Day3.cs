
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

                System.Console.WriteLine($"\nStart: {cell}, {row}");

                for (var checkRow = row; checkRow < grid.Length; checkRow++)
                {
                    for (var checkCell = 0; checkCell < cells.Length; checkCell++)
                    {
                        // Point 2
                        if (grid[checkRow][checkCell] != '#' || (checkRow == row && checkCell <= cell))
                            continue;

                        var hDistance = checkCell - cell;
                        var vDistance = checkRow - row;
                        System.Console.WriteLine($"hd: {hDistance} -- vd: {vDistance}");
                        System.Console.WriteLine($"2: {checkCell}, {checkRow}");
                        // Point 3
                        var x = cell + (vDistance * -1);
                        var y = row + hDistance ;
                        System.Console.WriteLine($"3: {x}, {y}");

                        if (y <= row && x <= cell)
                        continue;

                        if (x >= 0
                            && y >= 0
                            && x < cells.Length
                            && y < grid.Length
                            && grid[y][x] == '#')
                        {

                            // Point 4
                            x += hDistance;
                            y += vDistance;
                            System.Console.WriteLine($"4: {x}, {y}");

                            if (x >= 0
                                && y >= 0
                                && x < cells.Length
                                && y < grid.Length
                                && grid[y][x] == '#')
                                {
                                    System.Console.WriteLine($"{y} {row} {x} {cell}");
                               
                                        squareCount++;
                                        System.Console.WriteLine("PLUS");
                                    
                                }
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Square count: {squareCount}"); // 1785
    }
}