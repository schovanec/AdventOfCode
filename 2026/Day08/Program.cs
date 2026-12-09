using System.Text;

Console.WriteLine("Hello, World!");

var (seed, start, length) = ParseInput(File.ReadAllLines(args.FirstOrDefault("input.txt")));

var result1 = FindPassword(seed, start, length);
Console.WriteLine($"Part 1 Result = {result1}");

static string FindPassword(string seed, int start, int length)
{
  List<string> segments = [seed];
  var totalLength = seed.Length;
  var requiredLength = start + length - 1;
  
  var iteration = 0;
  var segment = 0;
  var offset = 0;
  while (totalLength < requiredLength)
  {
    ++iteration;
    segments.Add(new string(ReadChars(segments, segment, offset, iteration).Reverse().ToArray()));
    totalLength += iteration;
    ++offset;
    if (offset >= segments[segment].Length)
    {
      offset -= segments[segment].Length;
      ++segment;
    }
  }

  return new string(ReadChars(segments, 0, start-1, length).ToArray());
}

static IEnumerable<char> ReadChars(List<string> segments, int segment, int offset, int count)
{
  for (var i = 0; i < count; ++i)
  {
    while (offset >= segments[segment].Length)
    {
      offset -= segments[segment].Length;
      ++segment;
    }

    yield return segments[segment][offset];
    ++offset;
  }
}

(string seed, int start, int length) ParseInput(string[] input)
{
  var seed = input[0].Split(' ').Last();
  var start = int.Parse(input[1].Split(' ').Last());
  var length = int.Parse(input[2].Split(' ').Last());
  return (seed, start, length);
}

