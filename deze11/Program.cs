#define DEBUG_ACCOUNT

using labTumakov14.Attributes;
using labTumakov14.Class;
using labTumakov14.Enums;
using Tumakov14.Class;

namespace labTumakov14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Task14_1();
            Task14_2();
            DZ14_1();
        }

        #region Упражнение 14.1
        static void Task14_1()
        {
            Console.WriteLine("Упражнение 14.1");
            BankAccount account = new BankAccount(15000m, BankAccountType.Дебетовый);
            account.Holder = "Иван Иванов";
            account.DumpToScreen();
            Console.WriteLine();
            Console.ReadKey();
        }

        #endregion

        #region Упражнение 14.2
        static void Task14_2()
        {
            Console.WriteLine("Упражнение 14.2");

            Attribute[] attributes = Attribute.GetCustomAttributes(typeof(RationalNumber), typeof(DeveloperInfoAttribute));

            foreach (Attribute attribute in attributes)
            {
                DeveloperInfoAttribute developerInfo = (DeveloperInfoAttribute)attribute;
                Console.WriteLine($"Разработчик: {developerInfo.DeveloperName}");
                Console.WriteLine($"Дата разработки: {developerInfo.DevelopmentDate}");

                Console.WriteLine();
            }
            Console.ReadKey();
        }

        #endregion

        #region Домашнее задание 14.1
        static void DZ14_1()
        {
            Console.WriteLine("Домашнее задание 14.1");

            Attribute attribute = Attribute.GetCustomAttribute(typeof(Building), typeof(BuildingDeveloperInfoAttribute));

            if (attribute == null)
            {
                Console.WriteLine("Атрибут не найден");
                return;
            }

            BuildingDeveloperInfoAttribute developerInfo = (BuildingDeveloperInfoAttribute)attribute;
            Console.WriteLine($"Разработчик: {developerInfo.DeveloperName}");
            Console.WriteLine($"Организация: {developerInfo.Organization}");
        }

        #endregion
    }
}