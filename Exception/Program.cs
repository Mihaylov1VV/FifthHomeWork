namespace Exception;

using System;
using System.Collections.Generic;

// Типы исключения
public class EmployeeExistsException : Exception
{
    public EmployeeExistsException(int id) 
        : base($"Сотрудник с ID {id} уже существует") {}
}

public class EmployeeNotFoundException : Exception
{
    public EmployeeNotFoundException(int id) 
        : base($"Сотрудник с ID {id} не найден") {}
}

public class InvalidInputException : Exception
{
    public InvalidInputException(string message) 
        : base(message) {}
}

class Program
{
    static List<Employee> employees = new List<Employee>();
    static int nextEmployeeId = 1;

    static void Main(string[] args)
    {
        Console.WriteLine("Добро пожаловать в систему управления сотрудниками!");
        
        while (true)
        {
            try
            {
                DisplayMenu();
                
                if (!int.TryParse(Console.ReadLine(), out int choice))
                    throw new InvalidInputException("Ошибка: введите число от 1 до 6");
                
                switch (choice)
                {
                    case 1:
                        AddEmployee();
                        break;
                    case 2:
                        DisplayAllEmployees();
                        break;
                    case 3:
                        UpdateEmployee();
                        break;
                    case 4:
                        CalculateSalary();
                        break;
                    case 5:
                        RemoveEmployee();
                        break;
                    case 6:
                        Console.WriteLine("Программа завершена. До свидания!");
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }
    }

    // Обработчик всех исключений
    static void HandleException(Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\nОшибка: {ex.Message}");
        Console.ResetColor();
        Console.WriteLine("Программа продолжает работу...\n");
    }

    static void DisplayMenu()
    {
        Console.WriteLine("\nМеню:");
        Console.WriteLine("1. Добавить сотрудника");
        Console.WriteLine("2. Показать всех сотрудников");
        Console.WriteLine("3. Обновить данные сотрудника");
        Console.WriteLine("4. Рассчитать зарплату");
        Console.WriteLine("5. Удалить сотрудника");
        Console.WriteLine("6. Выйти");
        Console.Write("Ваш выбор: ");
    }

    static void AddEmployee()
    {
        Console.WriteLine("\nДобавление нового сотрудника:");
        
        // Генерация ID
        int newId = nextEmployeeId++;
        
        // Проверка на существование ID
        if (employees.Exists(e => e.Id == newId))
            throw new EmployeeExistsException(newId);

        // Ввод данных
        string name = GetValidInput("Имя сотрудника: ", 
            s => !string.IsNullOrWhiteSpace(s), 
            "Имя не может быть пустым");
        
        string position = GetValidInput("Должность: ", 
            s => !string.IsNullOrWhiteSpace(s), 
            "Должность не может быть пустой");
        
        double hourlyRate = GetValidNumber<double>("Ставка за час: ", 
            d => d > 0, 
            "Ставка должна быть положительным числом");
        
        int hoursWorked = GetValidNumber<int>("Отработано часов: ", 
            i => i >= 0, 
            "Часы должны быть неотрицательным целым числом");

        employees.Add(new Employee
        {
            Id = newId,
            Name = name,
            Position = position,
            HourlyRate = hourlyRate,
            HoursWorked = hoursWorked
        });
        
        Console.WriteLine($"Сотрудник {name} успешно добавлен с ID {newId}!");
    }

    static void DisplayAllEmployees()
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("Нет зарегистрированных сотрудников.");
            return;
        }
        
        Console.WriteLine("\nСписок сотрудников:");
        Console.WriteLine("ID | Имя | Должность | Ставка/час | Отработано часов");
        Console.WriteLine(new string('-', 60));
        
        foreach (var emp in employees)
        {
            Console.WriteLine($"{emp.Id,3} | {emp.Name,-15} | {emp.Position,-15} | {emp.HourlyRate,10:C} | {emp.HoursWorked,15}");
        }
    }

    static void UpdateEmployee()
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("Нет сотрудников для обновления.");
            return;
        }
        
        DisplayAllEmployees();
        
        int id = GetValidNumber<int>("\nВведите ID сотрудника для обновления (0 для отмены): ",
            i => i == 0 || employees.Exists(e => e.Id == i),
            "Сотрудник с таким ID не найден");
        
        if (id == 0) return;
        
        Employee emp = employees.Find(e => e.Id == id);
        
        while (true)
        {
            Console.WriteLine("\nТекущие данные:");
            Console.WriteLine($"1. Имя: {emp.Name}");
            Console.WriteLine($"2. Должность: {emp.Position}");
            Console.WriteLine($"3. Ставка за час: {emp.HourlyRate:C}");
            Console.WriteLine($"4. Отработано часов: {emp.HoursWorked}");
            
            int field = GetValidNumber<int>("\nКакое поле обновить (1-4, 0 - закончить): ",
                i => i >= 0 && i <= 4,
                "Введите число от 0 до 4");
            
            if (field == 0) break;
            
            try
            {
                switch (field)
                {
                    case 1:
                        emp.Name = GetValidInput("Новое имя: ",
                            s => !string.IsNullOrWhiteSpace(s),
                            "Имя не может быть пустым");
                        break;
                    case 2:
                        emp.Position = GetValidInput("Новая должность: ",
                            s => !string.IsNullOrWhiteSpace(s),
                            "Должность не может быть пустой");
                        break;
                    case 3:
                        emp.HourlyRate = GetValidNumber<double>("Новая ставка: ",
                            d => d > 0,
                            "Ставка должна быть положительным числом");
                        break;
                    case 4:
                        emp.HoursWorked = GetValidNumber<int>("Новое количество часов: ",
                            i => i >= 0,
                            "Часы должны быть неотрицательным целым числом");
                        break;
                }
                Console.WriteLine("Изменения сохранены!");
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }
    }

    static void CalculateSalary()
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("Нет сотрудников для расчета.");
            return;
        }
        
        DisplayAllEmployees();
        
        int id = GetValidNumber<int>("\nВведите ID сотрудника для расчета (0 для отмены): ",
            i => i == 0 || employees.Exists(e => e.Id == i),
            "Сотрудник с таким ID не найден");
        
        if (id == 0) return;
        
        Employee emp = employees.Find(e => e.Id == id);
        double salary = emp.HourlyRate * emp.HoursWorked;
        
        Console.WriteLine($"\nРасчет зарплаты для {emp.Name}:");
        Console.WriteLine($"Ставка: {emp.HourlyRate:C} x Часы: {emp.HoursWorked} = {salary:C}");
    }

    static void RemoveEmployee()
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("Нет сотрудников для удаления.");
            return;
        }
        
        DisplayAllEmployees();
        
        int id = GetValidNumber<int>("\nВведите ID сотрудника для удаления (0 для отмены): ",
            i => i == 0 || employees.Exists(e => e.Id == i),
            "Сотрудник с таким ID не найден");
        
        if (id == 0) return;
        
        Employee emp = employees.Find(e => e.Id == id);
        employees.Remove(emp);
        Console.WriteLine($"Сотрудник {emp.Name} (ID: {emp.Id}) успешно удален!");
    }

    // Метод для вывода
    static string GetValidInput(string prompt, Func<string, bool> validator, string errorMessage)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine().Trim();
            
            if (validator(input))
                return input;
            
            throw new InvalidInputException(errorMessage);
        }
    }

    static T GetValidNumber<T>(string prompt, Func<T, bool> validator, string errorMessage) 
        where T : struct
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine().Trim();
            
            try
            {
                T value = (T)Convert.ChangeType(input, typeof(T));
                if (validator(value))
                    return value;
                
                throw new InvalidInputException(errorMessage);
            }
            catch
            {
                throw new InvalidInputException(errorMessage);
            }
        }
    }
}

class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Position { get; set; }
    public double HourlyRate { get; set; }
    public int HoursWorked { get; set; }
}