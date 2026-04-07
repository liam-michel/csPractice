
string[] words = { "apple", "banana", "cherry" };
var frequency = new Dictionary<string, int>();

foreach (var word in words)
{
  if (frequency.TryGetValue(word, out int value))
  {
    frequency[word] = ++value;
  }
  else
  {
    frequency[word] = 1;
  }
}

foreach (var kvp in frequency)
{
  Console.WriteLine($"{kvp.Key}: {kvp.Value}");
}

