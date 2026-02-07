using System;
using System.Collections.Generic;
using System.Linq;

class Session
{
    private string title;
    private string date;
    private string time;

    public Session() { }

    public Session(string title)
    {
        this.title = title;
    }

    public Session(string title, string date, string time)
    {
        this.title = title;
        this.date = date;
        this.time = time;
    }

    public void Edit(string newTitle, string newDate, string newTime)
    {
        title = newTitle;
        date = newDate;
        time = newTime;
    }

    public string GetTitle() => title;

    public void Display()
    {
        Console.WriteLine($"Название: {title}, Дата: {date}, Время: {time}");
    }
}

class Cinema
{
    private string name;
    private string address;
    private List<Session> sessions = new List<Session>();

    public Cinema(string name, string address)
    {
        this.name = name;
        this.address = address;
    }

    public void AddSession(Session session)
    {
        sessions.Add(session);
        Console.WriteLine($"Сеанс \"{session.GetTitle()}\" добавлен.");
    }

    public void RemoveSession(string title)
    {
        var session = sessions.FirstOrDefault(s => s.GetTitle() == title);
        if (session != null)
        {
            sessions.Remove(session);
            Console.WriteLine($"Сеанс \"{title}\" удалён.");
        }
        else
        {
            Console.WriteLine($"Сеанс \"{title}\" не найден.");
        }
    }

    public void EditSession(string title)
    {
        var session = sessions.FirstOrDefault(s => s.GetTitle() == title);
        if (session != null)
        {
            Console.Write("Введите новое название: ");
            string newTitle = ReadNonEmpty();
            string newDate = ReadDate();
            string newTime = ReadTime();
            session.Edit(newTitle, newDate, newTime);
            Console.WriteLine("Сеанс обновлён.");
        }
        else
        {
            Console.WriteLine($"Сеанс \"{title}\" не найден.");
        }
    }

    public void DisplaySessions()
    {
        if (sessions.Count == 0)
        {
            Console.WriteLine("Нет доступных сеансов.");
        }
        else
        {
            Console.WriteLine($"Сеансы кинотеатра \"{name}\":");
            foreach (var session in sessions)
                session.Display();
        }
    }

    public static string ReadNonEmpty()
    {
        string input;
        do
        {
            input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
                Console.Write("Поле не может быть пустым. Повторите ввод: ");
        } while (string.IsNullOrWhiteSpace(input));
        return input;
    }

    public static string ReadDate()
    {
        string input;
        do
        {
            Console.Write("Введите дату (в формате ДД.ММ.ГГГГ): ");
            input = Console.ReadLine();
            if (!DateTime.TryParse(input, out _))
                Console.WriteLine("Неверный формат даты. Повторите ввод.");
        } while (!DateTime.TryParse(input, out _));
        return input;
    }

    public static string ReadTime()
    {
        string input;
        do
        {
            Console.Write("Введите время (в формате ЧЧ.ММ): ");
            input = Console.ReadLine();
            var parts = input.Split('.');

            if (parts.Length != 2 ||
                !int.TryParse(parts[0], out int hours) ||
                !int.TryParse(parts[1], out int minutes) ||
                hours < 0 || hours > 24 ||
                minutes < 0 || minutes > 59)
            {
                Console.WriteLine("Неверный формат времени. Часы: 00–24, минуты: 00–59. Повторите ввод.");
            }
            else
            {
                return $"{hours:D2}:{minutes:D2}";
            }
        } while (true);
    }

    public void RunMenu()
    {
        int choice;
        do
        {
            Console.WriteLine("======================================================");
            Console.WriteLine($"Меню кассы кинотеатра \"{name}\"");
            Console.WriteLine("======================================================");
            Console.WriteLine("1. Добавить сеанс");
            Console.WriteLine("2. Удалить сеанс");
            Console.WriteLine("3. Редактировать сеанс");
            Console.WriteLine("4. Просмотреть все сеансы");
            Console.WriteLine("5. Выход");
            Console.WriteLine("======================================================");
            Console.Write("Выберите действие: ");
            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Ошибка ввода. Попробуйте снова.");
                continue;
            }
            Console.WriteLine("======================================================");
            switch (choice)
            {
                case 1:
                    Console.Write("Введите название фильма: ");
                    string title = ReadNonEmpty();
                    string date = ReadDate();
                    string time = ReadTime();
                    AddSession(new Session(title, date, time));
                    break;
                case 2:
                    Console.Write("Введите название сеанса для удаления: ");
                    RemoveSession(ReadNonEmpty());
                    break;
                case 3:
                    Console.Write("Введите название сеанса для редактирования: ");
                    EditSession(ReadNonEmpty());
                    break;
                case 4:
                    DisplaySessions();
                    break;
                case 5:
                    Console.WriteLine("Выход из программы.");
                    break;
                default:
                    Console.WriteLine("Неверный выбор.");
                    break;
            }
        } while (choice != 5);
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Введите название кинотеатра: ");
        string name = Cinema.ReadNonEmpty();
        Console.Write("Введите адрес кинотеатра: ");
        string address = Cinema.ReadNonEmpty();

        Cinema cinema = new Cinema(name, address);
        cinema.RunMenu();
    }
}
