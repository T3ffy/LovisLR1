using System;
using System.Collections.Generic;
using System.Linq;

// Определяем структуру Student
public struct Student
{
    public string LastName { get; set; }
    public string FirstName { get; set; }
    public int Age { get; set; }

    public Student(string lastName, string firstName, int age)
    {
        LastName = lastName;
        FirstName = firstName;
        Age = age;
    }

    public override string ToString()
    {
        return $"Фамилия: {LastName}, Имя: {FirstName}, Возраст: {Age}";
    }
}

public class Program
{
    private static List<Student> students = new List<Student>();

    public static void Main(string[] args)
    {
        // Добавляем несколько студентов по умолчанию
        students.Add(new Student("Иванов", "Иван", 20));
        students.Add(new Student("Петрова", "Мария", 22));
        students.Add(new Student("Сидоров", "Петр", 21));
        students.Add(new Student("Иванова", "Анна", 20));

        bool exit = false;

        while (!exit)
        {

            Console.WriteLine("\n=== МЕНЮ УПРАВЛЕНИЯ СТУДЕНТАМИ ===");
            Console.WriteLine("1. Добавить нового студента");
            Console.WriteLine("2. Поиск студентов по фамилии и возрасту");
            Console.WriteLine("3. Поиск студентов только по фамилии");
            Console.WriteLine("4. Показать всех студентов");
            Console.WriteLine("5. Выход");
            Console.Write("Выберите действие: ");
            string choice = Console.ReadLine();
            Console.Clear();
            switch (choice)
            {
                case "1":
                    AddStudent();
                    break;
                case "2":
                    SearchByLastNameAndAge();
                    break;
                case "3":
                    SearchByLastNameOnly();
                    break;
                case "4":
                    ShowAllStudents();
                    break;
                case "5":
                    exit = true;
                    Console.WriteLine("Выход из программы...");
                    break;
                default:
                    Console.WriteLine("Неверный выбор. Попробуйте снова.");
                    break;
            }
        }
    }

    private static void AddStudent()
    {

        Console.WriteLine("\n=== ДОБАВЛЕНИЕ НОВОГО СТУДЕНТА ===");

        Console.Write("Введите фамилию: ");
        string lastName = Console.ReadLine();

        Console.Write("Введите имя: ");
        string firstName = Console.ReadLine();

        Console.Write("Введите возраст: ");
        if (int.TryParse(Console.ReadLine(), out int age))
        {
            students.Add(new Student(lastName, firstName, age));
            Console.WriteLine($"Студент {lastName} {firstName} успешно добавлен!");
        }
        else
        {
            Console.WriteLine("Ошибка: возраст должен быть числом!");
        }
    }

    private static void SearchByLastNameAndAge()
    {

        Console.WriteLine("\n=== ПОИСК ПО ФАМИЛИИ И ВОЗРАСТУ ===");

        Console.Write("Введите часть фамилии студента для поиска: ");
        string searchLastNamePart = Console.ReadLine();

        Console.Write("Введите возраст студента для поиска: ");
        if (int.TryParse(Console.ReadLine(), out int searchAge))
        {
            var foundStudents = students.Where(s =>
                s.LastName.IndexOf(searchLastNamePart, StringComparison.OrdinalIgnoreCase) >= 0 &&
                s.Age == searchAge).ToList();

            if (foundStudents.Any())
            {
                Console.WriteLine($"\nНайденные студенты:");
                foreach (var student in foundStudents)
                {
                    Console.WriteLine(student);
                }
            }
            else
            {
                Console.WriteLine($"Студенты с фамилией содержащей '{searchLastNamePart}' и возрастом {searchAge} не найдены.");
            }
        }
        else
        {
            Console.WriteLine("Ошибка: возраст должен быть числом!");
        }
    }

    private static void SearchByLastNameOnly()
    {
    
        Console.WriteLine("\n=== ПОИСК ТОЛЬКО ПО ФАМИЛИИ ===");

        Console.Write("Введите часть фамилии студента: ");
        string searchOnlyLastNamePart = Console.ReadLine();

        var foundStudentByLastName = students.Where(s =>
            s.LastName.IndexOf(searchOnlyLastNamePart, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

        if (foundStudentByLastName.Any())
        {
            Console.WriteLine($"\nНайденные студенты с фамилией содержащей '{searchOnlyLastNamePart}':");
            foreach (var student in foundStudentByLastName)
            {
                Console.WriteLine(student);
            }
        }
        else
        {
            Console.WriteLine($"Студенты с фамилией содержащей '{searchOnlyLastNamePart}' не найдены.");
        }
    }

    private static void ShowAllStudents()
    {

        Console.WriteLine("\n=== ВСЕ СТУДЕНТЫ ===");

        if (students.Any())
        {
            foreach (var student in students)
            {
                Console.WriteLine(student);
            }
            Console.WriteLine($"\nВсего студентов: {students.Count}");
        }
        else
        {
            Console.WriteLine("Список студентов пуст.");
        }
    }
}