//using System;

//class BankAccount
//{
//    public string AccountNumber;
//    private decimal Balance; 

//    public BankAccount(string accountNumber)
//    {
//        this.AccountNumber = accountNumber;
//        this.Balance = 0;
//    }

//    public void Deposit(decimal amount)
//    {
//        if (amount > 0)
//        {
//            this.Balance += amount;
//        }
//    }

//    public void Withdraw(decimal amount)
//    {
//        if (amount > 0 && amount <= this.Balance)
//        {
//            this.Balance -= amount;
//        }
//    }

//    public void PrintBalance()
//    {
//        Console.WriteLine($"Текущий баланс: {this.Balance}p");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        BankAccount account = new BankAccount("1");
//        account.Deposit(1000);
//        account.Withdraw(500);
//        account.PrintBalance();
//    }
//}
