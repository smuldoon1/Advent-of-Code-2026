var sortedIds = File.ReadAllLines("input.txt")
    .Select(int.Parse)
    .CountBy(x => x)
    .OrderByDescending(x => x.Value)
    .Select(x => x.Key)
    .ToList();

Console.WriteLine("Part 1: " + sortedIds.Take(3).Product());
Console.WriteLine("Part 2: " + sortedIds.TakeLast(3).Product());

static class EnumerableExtensions
{
    extension(IEnumerable<int> source)
    {
        public int Product() => source.Aggregate((a, x) => a * x);
    }
}