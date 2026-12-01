var ids = File.ReadLines(args.FirstOrDefault("input.txt"))
              .Select(int.Parse)
              .ToList();

var groups = ids.GroupBy(x => x)
                .Select(g => (key: g.Key, count: g.Count()))
                .ToList();

var result1 = groups.OrderByDescending(g => g.count)
                    .Take(3)
                    .Select(g => g.key)
                    .Aggregate((a, b) => a * b);
Console.WriteLine($"Part 1 Result: {result1}");

var result2 = groups.OrderBy(g => g.count)
                    .Take(3)
                    .Select(g => g.key)
                    .Aggregate((a, b) => a * b);
Console.WriteLine($"Part 2 Result: {result2}");