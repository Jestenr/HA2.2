using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace EmployeeSalaryApp
{
    // Базовый класс
    public class Employee
    {
        public string name;
        public double baseSalary;

        public Employee(string name, double baseSalary)
        {
            this.name = name;
            this.baseSalary = baseSalary;
        }

        // Виртуальный метод расчета зарплаты (по умолчанию возвращает базовую)
        public virtual double CalculateSalary()
        {
            return baseSalary;
        }

        // Виртуальный метод вывода информации
        public virtual string GetInfo()
        {
            return $"Имя: {name}, Зарплата: {CalculateSalary():F2} руб.";
        }
    }

    // Производный класс: Менеджер
    public class Manager : Employee
    {
        public Manager(string name, double baseSalary) : base(name, baseSalary) { }

        public override double CalculateSalary()
        {
            return baseSalary * 1.3 + 200;
        }
    }

    // Производный класс: Разработчик
    public class Developer : Employee
    {
        public Developer(string name, double baseSalary) : base(name, baseSalary) { }

        public override double CalculateSalary()
        {
            return baseSalary + 500;
        }
    }

    // Производный класс: Стажер
    public class Intern : Employee
    {
        public Intern(string name, double baseSalary) : base(name, baseSalary) { }

        public override double CalculateSalary()
        {
            return baseSalary * 0.7;
        }
    }

    // Точка входа программы
    class Program
    {
        static void Main()
        {
            // Создаем массив из 4 сотрудников разных типов
            Employee[] employees = new Employee[4]
            {
                new Manager("Анна Смирнова", 5000),
                new Developer("Иван Петров", 4000),
                new Intern("Мария Козлова", 3000),
                new Developer("Сергей Волков", 4500)
            };

            double totalSalary = 0;

            Console.WriteLine("--- Список сотрудников ---");
            foreach (var emp in employees)
            {
                // Выводим имя и итоговую зарплату
                Console.WriteLine(emp.GetInfo());
                // Накапливаем общую сумму
                totalSalary += emp.CalculateSalary();
            }

            Console.WriteLine($"\nОбщая сумма зарплат: {totalSalary:F2} руб.");

            // Задержка, чтобы консоль не закрылась сразу (опционально)
            Console.ReadLine();
        }
    }
}