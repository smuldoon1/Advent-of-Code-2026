var map = new Dictionary<char, int>()
{
    { 'r', 6 }, // Same as 0 for the purposes of the modulo, but a trick to make r ordered first for part 2 (rvbgyo)
    { 'o', 1 },
    { 'y', 2 },
    { 'g', 3 },
    { 'b', 4 },
    { 'v', 5 }
};

var instructions = File.ReadAllText("input.txt")
    .Trim()
    .Select(x => map[x])
    .ToList();

Console.WriteLine("Part 1: " + CalculateDistance(instructions));
Console.WriteLine("Part 2: " + CalculateDistance(instructions.OrderDescending()));

int CalculateDistance(IEnumerable<int> instructions) => instructions.Aggregate(0, (a, x) => a + ((x - a % 6 + 5) % 6) + 1);