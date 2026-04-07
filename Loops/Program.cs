// See https://aka.ms/new-console-template for more information
for (int num = 1; num <= 100; num++)
{
  if (num % 15 == 0) Console.WriteLine("FizzBuzz");
  else if (num % 3 == 0) Console.WriteLine("Fizz");
  else if (num % 5 == 0) Console.WriteLine("Buzz");
  else Console.WriteLine(num);
}

//sum a list
int[] numbers = { 1, 2, 3, 4, 5 };
int total = 0;
foreach (int i in numbers)
{
  total += i;
}

Console.WriteLine($"The total is: {total}");

//while loop
int index = 0;
while (index < numbers.Length)
{
  Console.WriteLine(numbers[index]);
  index++;
}

//LINQ 
int linqTotal = numbers.Sum();
int evenSum = numbers.Where(n => n % 2 == 0).Sum();

Console.WriteLine($"The total using LINQ is: {linqTotal}");
Console.WriteLine($"The sum of even numbers using LINQ is: {evenSum}");
