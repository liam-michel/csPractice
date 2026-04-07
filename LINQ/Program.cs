var numbers = new List<int> { 5, 3, 8, 1, 9, 2, 7, 4, 6 };

//filter, transform, sort - chained in that order

var result = numbers
.Where(n => n > 3)
.Select(n => n * 2)
.OrderBy(n => n)
.ToList();

Console.WriteLine(string.Join(", ", result));

//first, last , single
int first = numbers.First(n => n > 5);
int max = numbers.Max();
//boolean for if there are any over 10
bool anyOver10 = numbers.Any(n => n > 10);
//list containing any over 10
var over10 = numbers.Where(n => n > 10).ToList();


