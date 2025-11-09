using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic_13._2
{
    using System;

    //абстрактный класс
    abstract class BankAccount
    {
        public string AccountNumber { get; set; }
        public decimal Balance { get; protected set; }
        public string Owner { get; set; }

        public BankAccount(string accountNumber, string owner, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            Owner = owner;
            Balance = initialBalance;
        }

        public virtual void Deposit(decimal amount)
        {
            Balance += amount;
            Console.WriteLine($"{Owner} пополнил счет на {amount}. Текущий баланс: {Balance}");
        }

        public virtual void Withdraw(decimal amount)
        {
            if (amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine($"{Owner} снял {amount}. Остаток: {Balance}");
            }
            else
            {
                Console.WriteLine($"{Owner} недостаточно средств для снятия {amount}.");
            }
        }

        public void ShowBalance()
        {
            Console.WriteLine($"{Owner} баланс: {Balance}");
        }
    }

    class CheckingAccount : BankAccount
    {
        public decimal OverdraftLimit { get; set; }

        public CheckingAccount(string accountNumber, string owner, decimal initialBalance, decimal overdraftLimit)
            : base(accountNumber, owner, initialBalance)
        {
            OverdraftLimit = overdraftLimit;
        }

        public override void Withdraw(decimal amount)
        {
            if (amount <= Balance + OverdraftLimit)
            {
                Balance -= amount;
                Console.WriteLine($"{Owner} снял {amount}. Остаток: {Balance}");
            }
            else
            {
                Console.WriteLine($"{Owner} превышен лимит овердрафта.");
            }
        }
    }

    class SavingsAccount : BankAccount
    {
        public decimal InterestRate { get; set; }

        public SavingsAccount(string accountNumber, string owner, decimal initialBalance, decimal interestRate)
            : base(accountNumber, owner, initialBalance)
        {
            InterestRate = interestRate;
        }

        public void AddInterest()
        {
            decimal interest = Balance * InterestRate;
            Deposit(interest);
            Console.WriteLine($"{Owner} начислены проценты: {interest}");
        }
    }

    class CreditAccount : BankAccount
    {
        public decimal CreditLimit { get; set; }
        public DateTime RepaymentDate { get; set; }

        public CreditAccount(string accountNumber, string owner, decimal initialBalance, decimal creditLimit, DateTime repaymentDate)
            : base(accountNumber, owner, initialBalance)
        {
            CreditLimit = creditLimit;
            RepaymentDate = repaymentDate;
        }

        public override void Withdraw(decimal amount)
        {
            if (amount <= Balance + CreditLimit)
            {
                Balance -= amount;
                Console.WriteLine($"{Owner} снял {amount}. Остаток: {Balance}");
            }
            else
            {
                Console.WriteLine($"{Owner} превышен кредитный лимит.");
            }
        }

        public void CheckRepayment()
        {
            if (DateTime.Now > RepaymentDate)
            {
                Console.WriteLine($"{Owner} срок погашения истек! Необходимо вернуть деньги.");
            }
            else
            {
                Console.WriteLine($"{Owner} срок погашения еще не истек.");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            CheckingAccount checking = new CheckingAccount("657", "Рене", 2434, 142340);
            SavingsAccount savings = new SavingsAccount("466", "Нил", 154200, 23);
            CreditAccount credit = new CreditAccount("864", "Жан", 608796557, 15424200, DateTime.Now.AddMonths(6));

            checking.Deposit(2434);
            checking.Withdraw(4240);
            checking.ShowBalance();

            savings.Deposit(502340);
            savings.AddInterest();

            credit.Withdraw(15424200);
            credit.CheckRepayment();
            credit.ShowBalance();
        }
    }
}
    
