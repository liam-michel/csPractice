string sentence = "the quick brown fox jumps over the lazy dog";

//reverse a string
string reversed = new([.. sentence.Reverse()]);

//check palindrome
bool IsPalindrome(string str) => str == new string([.. str.Reverse()]);

//count char occurrencers
var charCount = sentence
.Where(c => c != ' ')
.GroupBy(c => c)
.ToDictionary(g => g.Key, g => g.Count());

//split and rejoin
string[] words = sentence.Split(' ');
string titleCase = string.Join(' ', words.Select(w => char.ToUpper(w[0]) + w[1..]));

//examples
Console.WriteLine($"Original: {sentence}");
Console.WriteLine($"Reversed: {reversed}");
Console.WriteLine($"Is palindrome: {IsPalindrome(sentence)}");
Console.WriteLine("Character counts:");
foreach (var kvp in charCount)
{  Console.WriteLine($"{kvp.Key}: {kvp.Value}");
}
Console.WriteLine($"Title Case: {titleCase}");  

