// Day 1
var idString = File.ReadAllLines("data/day1.txt");

var ids = idString.Select(i => int.Parse(i));

var top3 = ids
    .GroupBy(i => i)
    .OrderByDescending(i => i.Count())
    .Take(3)
    .Select(i => i.Key)
    .ToList();

var result = top3[0] * top3[1] * top3[2];

System.Console.WriteLine(result);
 

var bottom3 = ids
    .GroupBy(i => i)
    .OrderBy(i => i.Count())
    .Take(3)
    .Select(i => i.Key)
    .ToList();

var result2 = bottom3[0] * bottom3[1] * bottom3[2];

System.Console.WriteLine(result2);