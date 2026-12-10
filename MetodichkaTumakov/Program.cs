using BankSystem;
using BuildingsSystem;
using System.Reflection;

namespace MetodichkaTumakov
{
    internal class Program
    {
        static decimal GetDecimal(string prompt)
        {
            decimal summ;
            while (!decimal.TryParse(Console.ReadLine(), out summ) || summ <= 0)
            {
                Console.Write("Ошибка! Введите число больше нуля: ");
            }
            return summ;
        }

        public static void Task13_1_2_14_1()
        {
            Console.WriteLine("- Упражение 13. -13.2  и 14.1 -");
            Console.WriteLine("-  Создание банковского счёта  -");

            BankFactory factory = new BankFactory();

            decimal balance;
            Console.WriteLine("\nВведите баланс: ");
            while (!decimal.TryParse(Console.ReadLine(), out balance) || balance < 0)
            {
                Console.Write("Ошибка. Введите положительное число: ");
            }

            Console.WriteLine("\nВыберите тип счёта:\n" +
                "1 - Текущий\n2 - Сберегательный\n");

            AccountType type = AccountType.Current;
            bool flag = false;

            do
            {
                Console.Write("Введите цифру (1 или 2): ");
                string? input = Console.ReadLine();
                int choice;

                if (int.TryParse(input, out choice))
                {
                    switch (choice)
                    {
                        case 1:
                            type = AccountType.Current;
                            flag = true;
                            break;
                        case 2:
                            type = AccountType.Savings;
                            flag = true;
                            break;
                        default:
                            Console.WriteLine("Ошибка: Введите число от 1 до 2.");
                            flag = false;
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка: Нужно ввести цифру.");
                    flag = false;
                }

            } while (!flag);

            string accountNumber1 = factory.CreateAccount(balance, type);
            string accountNumber2 = factory.CreateAccount(balance, type);

            BankAccount? account1 = factory.GetAccount(accountNumber1);
            BankAccount? account2 = factory.GetAccount(accountNumber2);

            Console.WriteLine("\nСчёт успешно создан!");
            account1.PrintInfo();

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n--- Меню ---");
                Console.WriteLine("1. Пополнить счет");
                Console.WriteLine("2. Снять деньги");
                Console.WriteLine("3. Показать баланс");
                Console.WriteLine("4. Перевести деньги с одного счёта на другой");
                Console.WriteLine("0. Выйти");
                Console.Write("Выберите действие: ");

                string menuInput = Console.ReadLine();

                if (int.TryParse(menuInput, out int action))
                {
                    switch (action)
                    {
                        case 1:
                            decimal depsumm = GetDecimal("Введите сумму для пополнения: ");
                            account1.Deposit(depsumm);
                            break;
                        case 2:
                            decimal witsumm = GetDecimal("Введите сумму для снятия: ");
                            account1.Withdraw(witsumm);
                            break;
                        case 3:
                            account1.PrintInfo();
                            break;
                        case 4:
                            decimal summaFromTo = GetDecimal("Введите сумму для перевода: ");
                            account2.FromAccountToAccount(account1, summaFromTo);
                            break;
                        case 0:
                            exit = true;
                            Console.WriteLine("Выход.");
                            break;
                        default:
                            Console.WriteLine("Ошибка: Такого пункта нет в меню.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка: Введите номер пункта меню (цифру).");
                }
                account1.Dispose();
                account2.Dispose();

                account1.DumpToScreen();

                Console.ReadKey();
            }

            Console.ReadKey();
        }

        public static void Task14_2()
        {
            Console.WriteLine("\n- Упражнение 12.2 -\n");

            RationalNumbers number1 = new RationalNumbers(1, 2);
            RationalNumbers number2 = new RationalNumbers(3, 4);
            RationalNumbers number3 = new RationalNumbers(3, 4);

            Console.WriteLine($"Первое число (a): {number1}\nВторое число (b): {number2}\nТретье число (c): {number3}\n");

            Console.WriteLine($"- a != b: {number1 != number2}");
            Console.WriteLine($"- b == c: {number2 == number3}");
            Console.WriteLine($"- a + b: {number1 + number2}");
            Console.WriteLine($"- a - b: {number1 - number2}");
            Console.WriteLine($"- a * b: {number1 * number2}");
            Console.WriteLine($"- a / b: {number1 / number2}");
            Console.WriteLine($"- a % b: {number1 % number2}");
            Console.WriteLine($"- a > b: {number1 > number2}");
            Console.WriteLine($"- a < b: {number1 < number2}");
            Console.WriteLine($"- a >= b: {number1 >= number2}");
            Console.WriteLine($"- a <= b: {number1 <= number2}");

            Type type = typeof(RationalNumbers);
            var attributes = type.GetCustomAttributes(typeof(DeveloperInfoAttribute), false);

            Console.WriteLine("Проверка атрибута DeveloperInfoAttribute");
            foreach (DeveloperInfoAttribute attr in attributes)
            {
                Console.Write($"Разработчик: {attr.DeveloperName}");
                if (!string.IsNullOrEmpty(attr.DevelopmentDate))
                    Console.Write($" | Дата: {attr.DevelopmentDate}");
                Console.WriteLine();
            }
        }

        public static void HomeWork13_1_2_14_1()
        {
            Console.WriteLine("\n- Домашнее задание 13.1-13.2 и 14.1 -");
            Console.WriteLine("- Создать пользовательский атрибут DeveloperInfoAttribute.\n" +
                "Атрибут должен позволять многократное использование.\n" +
                "Использовать этот атрибут для записи имени разработчика класса рациональные числа -");

            string id1 = Creator.CreateBuild(50.0, 10, 200, 2);
            string id2 = Creator.CreateBuild(25.5, 5, 50, 1);

            Building? building1 = Creator.GetBuilding(id1);
            Building? building2 = Creator.GetBuilding(id2);

            if (building1 != null)
            {
                Console.WriteLine("\nИнформация о здании 1:");
                Console.WriteLine(building1.ToString());
            }

            if (building2 != null)
            {
                Console.WriteLine("\nИнформация о здании 2:");
                Console.WriteLine(building2.ToString());
            }

            Creator.RemoveBuilding(id2);

            Console.WriteLine("Проверка атрибута BuildingSaving\n");
            Type buildingType = typeof(Building);
            BuildingSavingAttribute? attribute = buildingType.GetCustomAttribute<BuildingSavingAttribute>();

            if (attribute != null)
            {
                Console.WriteLine($"Разработчик: {attribute.DeveloperName}");
                Console.WriteLine($"Организация: {attribute.OrganizationName}");
            }
            else
            {
                Console.WriteLine("Атрибут BuildingSaving не найден.");
            }

            Console.ReadKey();
        }

        static void Main(string[] args)
        {
            Task13_1_2_14_1();
            Task14_2();
            HomeWork13_1_2_14_1();
        }
    }
}

