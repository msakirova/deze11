using labTumakov13.Class;
using labTumakov13.Enums;

namespace labTumakov13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Task13_1();
            Task13_2();
            DZ13_1();
            DZ13_2();
        }

        #region Упражнение 13.1
        static void Task13_1()
        {
            Console.WriteLine("Упражнение 13.1");

            BankAccount account = new BankAccount(15000m, BankAccountType.Дебетовый);

            account.Holder = "Пупкин Вася";

            account.PrintInformation();

            account.Deposit(2000m);
            account.Withdraw(1000m);

            Console.WriteLine($"Новый баланс: {account.Balance}");

            Console.WriteLine();
            Console.ReadKey();
        }

        #endregion

        #region Упражнение 13.2
        static void Task13_2()
        {
            Console.WriteLine("Упражнение 13.2");

            BankAccount account = new BankAccount(5000m);

            account.Deposit(1000m);
            account.Withdraw(500m);
            account.Deposit(2000m);

            for (int i = 0; i < 3; i++)
            {
                BankTransaction transaction = account[i];
                Console.WriteLine($"Транзакция {i}: {transaction.Date}, сумма: {transaction.Amount}");
            }

            Console.WriteLine();
            Console.ReadKey();
        }

        #endregion

        #region Домашнее задание 13.1
        static void DZ13_1()
        {
            Console.WriteLine("Домашнее задание 13.1");

            Building building = new Building(30, 10, 100, 2);
            building.PrintInformation();

            building.Height = 36;
            building.FloorCount = 12;
            building.PrintInformation();

            Console.WriteLine();
            Console.ReadKey();
        }

        #endregion

        #region Домашнее задание 13.2
        static void DZ13_2()
        {
            Console.WriteLine("Домашнее задание 13.2");

            Buildings buildings = new Buildings();

            buildings[0] = new Building(30, 10, 100, 2);
            buildings[1] = new Building(45, 15, 150, 3);

            Console.WriteLine("Первое здание:");
            buildings[0].PrintInformation();

            Console.WriteLine("Второе здание:");
            buildings[1].PrintInformation();

            Console.WriteLine();
            Console.ReadKey();
        }

        #endregion
    }
}