namespace AdventOfCode2026;

// https://adventofcode.com/2026/day/6
public static class Day6
{
    private class Light
    {
        public int Id { get; set; }
        public HashSet<int> Connections { get; } = [];

        public Light(int id)
        {
            Id = id;
        }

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
    }

    public static void Run()
    {
        var input = File.ReadAllLines("data/day6.txt");
        Dictionary<int, Light> lights = [];

        // Part 1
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

        while (lights.Count > 1)
        {
            
        }

        Console.WriteLine($"Middle light: {string.Join("*", lights.Keys)}");
    }
}