var buttons = File.ReadLines(args.FirstOrDefault("input.txt"))
                  .FirstOrDefault("")
                  .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                  .Select(Button.Parse)
                  .ToList()
                  .AsReadOnly();

var result1 = EnumPossibleNumbers(buttons, maxCount: 3).Sum();
Console.WriteLine($"Part 1 Result = {result1}");

var result2 = EnumPossibleNumbers(buttons, maxValue: 9999).Sum();
Console.WriteLine($"Part 1 Result = {result2}");

static IEnumerable<int> EnumPossibleNumbers(IReadOnlyList<Button> buttons, int? maxCount = default, int? maxValue = default)
{
  var visited = new HashSet<(int current, int count)>();
  var results = new HashSet<int>();

  Search(0, 0);

  return results;

  void Search(int current, int count)
  {
    if (maxCount.HasValue && count >= maxCount.Value)
      return;

    var key = (current, maxCount.HasValue ? count : 0);
    if (visited.Contains(key))
      return;

    visited.Add(key);

    foreach (var button in buttons)
    {
      var next = button.Apply(current);
      if (!maxValue.HasValue || next <= maxValue.Value)
      {
        results.Add(next);
        Search(next, count + 1);
      }
    }
  }
}

abstract record Button
{
  public abstract int Apply(int current);

  public static Button Parse(string input)
  {
    input = input.Trim(['[', ']']);
    
    if (input == "bksp")
      return new DivideButton(10);

    if (input == "oct")
      return new OctalButton();

    if (input.StartsWith("*"))
      return new MultiplyButton(input[1] - '0');

    if (input.StartsWith("/"))
      return new DivideButton(input[1] - '0');

    if (input.Contains("->"))
      return new ReplaceButton(input[0], input[3]);

    return new DigitButton(input[0] - '0');
  }
};

record DigitButton(int Value) : Button
{
  public override int Apply(int current)
    => (current * 10) +  Value;
}

record MultiplyButton(int Value) : Button
{
  public override int Apply(int current)
    => current * Value;
}

record DivideButton(int Value) : Button
{
  public override int Apply(int current)
    => current / Value;
}

record ReplaceButton(char ValueFrom, char ValueTo) : Button
{
  public override int Apply(int current)
    => int.Parse(current.ToString().Replace(ValueFrom, ValueTo));
}

record OctalButton : Button
{
  public override int Apply(int current)
    => int.Parse(Convert.ToString(current, 8));
}