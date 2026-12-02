// // Day 1
// var idString = File.ReadAllLines("data/day1.txt");

// var ids = idString.Select(i => int.Parse(i));

// var top3 = ids
//     .GroupBy(i => i)
//     .OrderByDescending(i => i.Count())
//     .Take(3)
//     .Select(i => i.Key)
//     .ToList();

// var result = top3[0] * top3[1] * top3[2];

// System.Console.WriteLine(result);
 

// var bottom3 = ids
//     .GroupBy(i => i)
//     .OrderBy(i => i.Count())
//     .Take(3)
//     .Select(i => i.Key)
//     .ToList();

// var result2 = bottom3[0] * bottom3[1] * bottom3[2];

// System.Console.WriteLine(result2);

// Day 2
var instructions = File.ReadAllLines("data/day2.txt");

var seq = new Dictionary<char, int>
{
    {'r', 0},
    {'o', 1},
    {'y', 2},
    {'g', 3},
    {'b', 4},
    {'v', 5}
};

int currentPos = 0;
var distance = 0;

// foreach (var instruction in instructions[0].ToCharArray())
// {
//     var newPos = seq[instruction];

//     System.Console.WriteLine($"Curr: {currentPos}");
//     System.Console.WriteLine($"Ins: {instruction}");
//     System.Console.WriteLine($"new: {newPos}");

//     distance += newPos <= currentPos
//         ? seq.Count - currentPos + newPos
//         : Math.Abs(currentPos - newPos);

//     currentPos = newPos;

//     System.Console.WriteLine($"Distance: {distance}\n");
// }

// System.Console.WriteLine($"Curr: {currentPos}");
// System.Console.WriteLine(distance);

var sorted = instructions[0]
    .ToCharArray()
    .Select(i => seq[i] == 0 ? 6 : seq[i])
    .OrderByDescending(i => i);

System.Console.WriteLine(string.Join(',',sorted));

foreach (var instruction in sorted)
{
    var newPos = instruction;

    System.Console.WriteLine($"Curr: {currentPos}");
    System.Console.WriteLine($"Ins: {instruction}");
    System.Console.WriteLine($"new: {newPos}");

    distance += newPos <= currentPos
        ? seq.Count - currentPos + newPos
        : Math.Abs(currentPos - newPos);

    currentPos = newPos;

    System.Console.WriteLine($"Distance: {distance}\n");
}

System.Console.WriteLine($"Curr: {currentPos}");
System.Console.WriteLine(distance);