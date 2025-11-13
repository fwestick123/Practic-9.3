using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount BankAccount = new BankAccount("Alex", 15964.83);
            BankAccount.Deposit();
            BankAccount.Withdraw();
        }
    }
}
