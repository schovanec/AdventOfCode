using System.Text;

const string Waypoints = "roygbv";
const int WaypointCount = 6;

var program = File.ReadLines(args.FirstOrDefault("input.txt"))
                  .First()
                  .Select(ch => Waypoints.IndexOf(ch))
                  .ToList();


Console.WriteLine($"Part 1 Result = {Part1(program)}");
Console.WriteLine($"Part 2 Result = {Part2(program)}");

static int Part1(IEnumerable<int> program)
{
  var position = 0;
  var current = 0;
  foreach (var next in program)
  {
    position += Distance(current, next);
    current = next;
  }

  return position;
}

int Part2(IEnumerable<int> program)
{
  var used = new HashSet<int>();
  var groups = program.GroupBy(n => n).ToList();

  var output = new List<int>();
  var current = 0;
  while (used.Count < groups.Count)
  {
    var best = groups.Where(g => !used.Contains(g.Key))
                     .OrderByDescending(g => Distance(current, g.Key))
                     .First();

    output.AddRange(Enumerable.Repeat(best.Key, best.Count()));
    current = best.Key;
    used.Add(best.Key);
  }

  return Part1(output);
}

static int Distance(int currentWaypoint, int nextWaypoint)
{
  var offset = nextWaypoint - currentWaypoint;
  if (offset <= 0)
    offset += WaypointCount;

  return offset;
}


