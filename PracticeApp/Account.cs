namespace PracticeApp;

public class Account(string Name, string Email)
{
  public required string Name { get; set; } = Name;
  public required string Email { get; set; } = Email;
  private decimal Balance = 0;

  private readonly List<string> _transactions = [];

  public void Deposit(decimal amount)
  {
    if (amount <= 0)
    {
      throw new ArgumentException("Deposit amount must be positive.");
    }
    Balance += amount;
    _transactions.Add($"Deposited {amount:C}");
  }

  public void Withdraw(decimal amount)
  {
    if (amount <= 0)
    {
      throw new ArgumentException("Withdrawal amount must be positive.");
    }
    if (amount > Balance)
    {
      throw new InvalidOperationException("Insufficient funds.");
    }
    Balance -= amount;
    _transactions.Add($"Withdrew {amount:C}");
  }

  public void PrintStatement()
  {
    Console.WriteLine($"Account Statement for {Name} ({Email}):");
    Console.WriteLine($"Current Balance: {Balance:C}");
    Console.WriteLine("Transactions:");
    foreach (var transaction in _transactions)
    {
      Console.WriteLine($"- {transaction}");
    }
  }
}