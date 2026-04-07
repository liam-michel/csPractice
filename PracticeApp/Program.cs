using  PracticeApp;

var account = new Account("John doe", "john.doe@example.com")
{
	Name = "John doe",
	Email = "john.doe@example.com"
};
account.Deposit(1000);
account.Withdraw(500);
account.PrintStatement();