var barcodes = File.ReadAllLines(args.FirstOrDefault("input.txt"));

var result1 = barcodes.Sum(b => CountMinimumInstructions(b));
Console.WriteLine($"Part 1 Result = {result1}");

var result2 = CountMinimumInstructions(string.Concat(barcodes));
Console.WriteLine($"Part 2 Result = {result2}");

static int CountMinimumInstructions(ReadOnlySpan<char> barcode)
{
  for (var i = 1; i <= barcode.Length; ++i)
  {
    var instructions = barcode[0..i];
    if (Check(instructions, barcode))
      return instructions.Length;
  }

  return barcode.Length;
}

static bool Check(ReadOnlySpan<char> instructions, ReadOnlySpan<char> barcode)
{
  var sub = new char[instructions.Length];

  for (var i = 0; i < barcode.Length; ++i)
  {
    var bch = barcode[i];
    if (bch == '?')
      continue;

    var ipos = i % instructions.Length;
    var ich = instructions[ipos];
    if (ich == '?')
    {
      ich = sub[ipos];
      if (ich == default)
        ich = sub[ipos] = bch;
    }


    if (bch != ich)
      return false;
  }

  return true;
}

