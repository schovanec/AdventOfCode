using Microsoft.Z3;

var locations = File.ReadLines(args.FirstOrDefault("input.txt"))
                 .Select(Location.Parse)
                 .ToList()
                 .ToLookup(p => p.Id);

var result1 = ResolveLocation(locations, "SHOVEL");
Console.WriteLine($"Part 1 Result = {result1}");

var result2 = FindUncertainty(locations.SelectMany(x => x));
Console.WriteLine($"Part 2 Result = {result2}");


static Point ResolveLocation(ILookup<string, Location> locations, string id)
{
  var cache = new Dictionary<string, Point>();
  return Search(id);

  Point Search(string id)
  {
    Point result = default;
    if (cache.TryGetValue(id, out result))
      return result;

    switch (locations[id].Single())
    {
      case FixedLocation(_, var pt):
        result = pt;
        break;

      case RelativeLocation(_, var refId, var offset):
        var refPt = Search(refId);
        result = new Point(refPt.X + offset.X, refPt.Y + offset.Y);
        break;

      case MidpointLocation(_, var refId1, var refId2):
        var refPt1 = Search(refId1);
        var refPt2 = Search(refId2);
        result = new Point(
          (refPt1.X + refPt2.X) / 2,
          (refPt1.Y + refPt2.Y) / 2
        );
        break;
    }

    cache[id] = result;
    return result;
  }
}

static Point FindUncertainty(IEnumerable<Location> locations)
{
  using var ctx = new Context();

  var coords = new Dictionary<string, (RealExpr x, RealExpr y)>();
  var names = locations.SelectMany(x => x.Names)
                       .Distinct();

  foreach (var name in names)
  {
    var x = (RealExpr)ctx.MkConst($"{name}_x", ctx.RealSort);
    var y = (RealExpr)ctx.MkConst($"{name}_y", ctx.RealSort);
    coords[name] = (x, y);
  }

  var solver = ctx.MkSolver();

  var half = ctx.MkReal(1, 2);
  foreach (var loc in locations)
  {
    switch (loc)
    {
      case FixedLocation(var id, var pt):
      {
        var c = coords[id];
        solver.Assert(ctx.MkEq(c.x, ctx.MkInt(pt.X)));
        solver.Assert(ctx.MkEq(c.y, ctx.MkInt(pt.Y)));
        break;
      }

      case RelativeLocation(var id, var relId, var offset):
      {
        var c = coords[id];
        var r = coords[relId];
        solver.Assert(ctx.MkEq(c.x, ctx.MkAdd(r.x, ctx.MkInt(offset.X))));
        solver.Assert(ctx.MkEq(c.y, ctx.MkAdd(r.y, ctx.MkInt(offset.Y))));
        break;
      }

      case MidpointLocation(var id, var relId1, var relId2):
      {
        var c = coords[id];
        var r1 = coords[relId1];
        var r2 = coords[relId2];
        solver.Assert(ctx.MkEq(c.x, ctx.MkMul(half, ctx.MkAdd(r1.x, r2.x))));
        solver.Assert(ctx.MkEq(c.y, ctx.MkMul(half, ctx.MkAdd(r1.y, r2.y))));
        break;
      }
    }
  }

  if (solver.Check() != Status.SATISFIABLE)
  {
    Console.WriteLine($"{solver.Check()}: failed");
    return default;
  }

  var target = coords["X"];
  var targetX = (RatNum)solver.Model.Evaluate(target.x);
  var targetY = (RatNum)solver.Model.Evaluate(target.y);
  return new(
    targetX.Numerator.Int / targetX.Denominator.Int,
    targetY.Numerator.Int / targetY.Denominator.Int
  );
}

record struct Point(int X, int Y)
{
  public override string ToString() => $"{X},{Y}";
}

abstract record Location(string Id)
{
  public virtual IEnumerable<string> Names 
  { 
    get
    {
      yield return Id;
    }
  }

  public static Location Parse(string input)
  {
    var pos = input.IndexOf(' ');
    var id = input[0..pos];

    if (input.Contains(" is at "))
    {
      var coords = input[(pos+7)..].Split(',', 2, StringSplitOptions.TrimEntries);
      return new FixedLocation(id, new Point(int.Parse(coords[0]), int.Parse(coords[1])));
    }
    else if (input.Contains(" is between "))
    {
      var ids = input[(pos+12)..].Split(" and ", 2, StringSplitOptions.TrimEntries);
      return new MidpointLocation(id, ids[0], ids[1]);
    }
    else
    {
      var parts = input[(pos+4)..].Split(" from ", 2, StringSplitOptions.TrimEntries);
      var coords = parts[0].Split(',', 2, StringSplitOptions.TrimEntries);
      return new RelativeLocation(id, parts[1], new Point(int.Parse(coords[0]), int.Parse(coords[1])));
    }
  }
}

record FixedLocation(string Id, Point Point) : Location(Id);

record RelativeLocation(string Id, string ReferenceId, Point Offset) : Location(Id)
{
  public override IEnumerable<string> Names
  {
    get
    {
      yield return Id;
      yield return ReferenceId;
    }
  }
}

record MidpointLocation(string Id, string ReferenceId1, string ReferenceId2) : Location(Id)
{
  public override IEnumerable<string> Names
  {
    get
    {
      yield return Id;
      yield return ReferenceId1;
      yield return ReferenceId2;
    }
  }
}