using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class BankAccount
    {
        private string owner;
        private double balance;

        public string Owner
        {
            get { return owner; }
            set { owner = value; }
        }

        public double Balance
        {
            get { return balance; }
            set
            {
                if (balance < 0)
                {
                    balance = 0;
                    Console.WriteLine("Недостаточно средств!");
                }
                else
                {
                    balance = value;
                }
            }
        }

        public BankAccount(string BankAccountOwner, double BankAccountBalance)
        {
            Owner = BankAccountOwner;
            Balance = BankAccountBalance >= 0 ? BankAccountBalance : 0;
        }

        public void Deposit()
        {
            Console.Write("Введите сумму пополнения: ");
            double money;
            double.TryParse(Console.ReadLine(), out money);
            if (money > 0)
                Balance = Balance + money;
            else
                Console.WriteLine("Нельзя пополнить баланс на отрицательную сумму или 0");
            Console.WriteLine($"{Owner},Ваш баланс: {Balance}");
        }

        public void Withdraw()
        {
            Console.Write("Введите сумму снятия: ");
            double money;
            double.TryParse(Console.ReadLine(), out money);
            if (money > 0 && money < Balance)
                Balance = Balance - money;
            else
                Console.WriteLine("Нельзя снять отрицательную сумму или сумму больше баланса");
            Console.WriteLine($"{Owner},Ваш баланс: {Balance}");
        }
    }
}
