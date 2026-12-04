using System.Collections.Immutable;

var map = Map.Parse(File.ReadAllLines(args.FirstOrDefault("input.txt")));

Console.WriteLine($"Part 1 Result = {CountSquares(map)}");
Console.WriteLine($"Part 1 Result = {CountSquaresWithRotation(map)}");

static int CountSquares(Map map)
{
  var squares = 0;
  var w = map.Width;
  var h = map.Height;

  foreach (var t in map.Trees)
  {
    for (var d = 1;  t.X+d < w; ++d)
    {
      if (map.ContainsSquare(t, d))
        ++squares;
    }
  }

  return squares;
}

static int CountSquaresWithRotation(Map map)
{
  var squares = 0;
  var w = map.Width;
  var h = map.Height;

  foreach (var t in map.Trees)
  {
    for (var d = 1;  d < w; ++d)
    {
      for (var i = 1; i <= d; ++i)
      {
        var dx = i;
        var dy = d - i;

        if (map.ContainsSquare(t, dx, dy))
          ++squares;
      }
    }
  }

  return squares;
}
record struct Point(int X, int Y);

record Map(ImmutableHashSet<Point> Trees)
{
  public int Width => Trees.Select(t => t.X + 1).DefaultIfEmpty(0).Max();

  public int Height => Trees.Select(t => t.Y + 1).DefaultIfEmpty(0).Max();

  public bool ContainsSquare(Point p, int dX, int dY = 0)
    => Trees.Contains(p)
    && Trees.Contains(new (p.X + dX, p.Y + dY))
    && Trees.Contains(new (p.X + dX - dY, p.Y + dY + dX))
    && Trees.Contains(new (p.X - dY, p.Y + dX));

  public static Map Parse(string[] input)
  {
    var trees = ImmutableHashSet.CreateBuilder<Point>();

    for (var y = 0; y < input.Length; ++y)
    {
      var line = input[y];
      for (var x = 0; x < line.Length; ++x)
      {
        if (line[x] == '#')
          trees.Add(new (x, y));
      }
    }

    return new(trees.ToImmutable());
  }
}