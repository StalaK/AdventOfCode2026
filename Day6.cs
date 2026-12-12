namespace AdventOfCode2026;

// https://adventofcode.com/2026/day/6
public static class Day6
{
    private class Light(int id)
    {
        public class Point(int x, int y)
        {
            public int X { get; set; } = x;
            public int Y { get; set; } = y;
        }

        public int Id { get; set; } = id;
        public HashSet<int> Connections { get; } = [];
        public Point? Coordinate { get; set; }

        public void Connect(Light other)
        {
            Connections.Add(other.Id);
            other.Connections.Add(Id);
        }

        public void Disconnect(Light other)
        {
            Connections.Remove(other.Id);
            other.Connections.Remove(Id);
        }

        public void SetCoordinate(int x, int y)
        {
            Coordinate = new(x, y);
        }
    }

    public static void Run()
    {
        var input = File.ReadAllLines("data/day6.txt");

        // Part 1
        var lights = BuildGrid(input);

        // while (lights.Values.Count(x => x.Connections.Count > 0) > 5)
        // {
        //     var cornerLights = lights.Values.Where(x => x.Connections.Count <= 2).ToList();

        //     foreach (var cornerLight in cornerLights)
        //     {
        //         foreach (var connection in cornerLight.Connections)
        //         {
        //             lights[connection].Disconnect(lights[cornerLight.Id]);
        //         }
        //     }
        // }

        // Console.WriteLine($"Part 1 - Middle light: {lights.Values.FirstOrDefault(x => x.Connections.Count == 4)?.Id ?? -1}");

        // Part 2
        lights = BuildGrid(input);

        //Example
        lights[1].SetCoordinate(11,20);
        lights[2].SetCoordinate(10,22);
        lights[3].SetCoordinate(12,20);

        // Real
        // lights[1].SetCoordinate(47,30);
        // lights[2].SetCoordinate(29,59);
        // lights[3].SetCoordinate(56,35);

        PrintCoords(lights.Values);
    }

    private static Dictionary<int, Light> BuildGrid(string[] input)
    {
        Dictionary<int, Light> lights = [];

        foreach (var line in input)
        {
            var inputParts = line.Split('-');
            var initial = int.Parse(inputParts[0]);
            lights.TryAdd(initial, new(initial));

            var connections = inputParts[1].Split(',').Select(x => int.Parse(x));

            foreach (var connection in connections)
            {
                lights.TryAdd(connection, new(connection));
                lights[connection].Connect(lights[initial]);
            }
        }

        return lights;
    }

    private static void Print(IEnumerable<Light> lights)
    {
        Console.WriteLine();
        foreach (var light in lights)
        {
            Console.WriteLine($"{light.Id}: {string.Join(",", light.Connections)}");
        }
    }

    private static void PrintCoords(IEnumerable<Light> lights)
    {
        Console.WriteLine();
        foreach (var light in lights.Where(x => x.Coordinate is not null))
        {
            Console.WriteLine($"{light.Id}: {light.Coordinate.X}, {light.Coordinate.Y}");
        }
    }
}