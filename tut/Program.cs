using System;
using System.IO;
using System.Collections.Generic;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        string path = "C:\\Users\\Дмитрий\\source\\repos\\tut\\tut\\LR5-var3.xls";
        MuseumDb db;

        try
        {
            db = ExcelDb.Load(path);
            Console.WriteLine("База загружена.\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка загрузки: {ex.Message}");
            return;
        }

        while (true)
        {
            Console.WriteLine("Меню:");
            Console.WriteLine("1) Просмотр таблиц");
            Console.WriteLine("2) Удалить посетителя по ID (ключ)");
            Console.WriteLine("3) Добавить посетителя");
            Console.WriteLine("4) Добавить билет");
            Console.WriteLine("5) LINQ-запросы");
            Console.WriteLine("6) Сохранить изменения в Excel");
            Console.WriteLine("0) Выход");
            Console.Write("Выбор: ");

            var c = Console.ReadLine();
            Console.WriteLine();

            if (c == "0")
            {
                return;
            }

            try
            {
                switch (c)
                {
                    case "1":
                        ShowAll(db);
                        break;

                    case "2":
                        DeleteVisitor(db);
                        break;

                    case "3":
                        AddVisitor(db);
                        break;

                    case "4":
                        AddTicket(db);
                        break;

                    case "5":
                        RunQueries(db);
                        break;

                    case "6":
                        ExcelDb.Save(path, db);
                        Console.WriteLine("Сохранено.\n");
                        break;

                    default:
                        Console.WriteLine("Не понял команду.\n");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}\n");
            }
        }
    }

    static void ShowAll(MuseumDb db)
    {
        Console.WriteLine("--- Экспонаты ---");
        db.Exhibits.ForEach(Console.WriteLine);

        Console.WriteLine("\n--- Посетители ---");
        db.Visitors.ForEach(Console.WriteLine);

        Console.WriteLine("\n--- Билеты ---");
        db.Tickets.ForEach(Console.WriteLine);

        Console.WriteLine();
    }

    static void DeleteVisitor(MuseumDb db)
    {
        Console.Write("ID посетителя: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID должен быть числом.\n");
            return;
        }

        int removedVisitors = db.Visitors.RemoveAll(v => v.Id == id);
        int removedTickets = db.Tickets.RemoveAll(t => t.VisitorId == id);

        Console.WriteLine($"Удалено посетителей: {removedVisitors}, билетов: {removedTickets}\n");
    }

    static void AddVisitor(MuseumDb db)
    {
        Console.Write("ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID должен быть числом.\n");
            return;
        }

        if (db.Visitors.Any(v => v.Id == id))
        {
            Console.WriteLine("Такой ID уже существует.\n");
            return;
        }

        Console.Write("Имя: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Возраст: ");
        if (!int.TryParse(Console.ReadLine(), out int age))
        {
            Console.WriteLine("Возраст должен быть числом.\n");
            return;
        }

        Console.Write("Пол: ");
        string gender = Console.ReadLine() ?? "";

        db.Visitors.Add(new Visitor(id, name, age, gender));
        Console.WriteLine("Посетитель добавлен.\n");
    }

    static void AddTicket(MuseumDb db)
    {
        Console.Write("ID зала (или экспоната): ");
        if (!int.TryParse(Console.ReadLine(), out int hallId))
        {
            Console.WriteLine("Должно быть число.\n");
            return;
        }

        Console.Write("ID посетителя: ");
        if (!int.TryParse(Console.ReadLine(), out int visitorId))
        {
            Console.WriteLine("Должно быть число.\n");
            return;
        }

        if (!db.Visitors.Any(v => v.Id == visitorId))
        {
            Console.WriteLine("Такого посетителя нет.\n");
            return;
        }

        Console.Write("Дата (yyyy-mm-dd): ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime date))
        {
            Console.WriteLine("Неверный формат даты.\n");
            return;
        }

        Console.Write("Стоимость: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal cost))
        {
            Console.WriteLine("Стоимость должна быть числом.\n");
            return;
        }

        db.Tickets.Add(new Ticket(hallId, visitorId, date, cost));
        Console.WriteLine("Билет добавлен.\n");
    }

    static void RunQueries(MuseumDb db)
    {
        Console.WriteLine("Запросы:");
        Console.WriteLine("1) Экспонаты по эпохе (перечень, 1 таблица)");
        Console.WriteLine("2) Выручка по полу (одно значение, 2 таблицы)");
        Console.WriteLine("3) Лог посещений (перечень, 3 таблицы)");
        Console.WriteLine("4) Топ посетитель за период (одно значение, 3 таблицы)");
        Console.Write("Выбор: ");

        var c = Console.ReadLine();
        Console.WriteLine();

        switch (c)
        {
            case "1":
                Console.Write("Эпоха: ");
                var era = Console.ReadLine() ?? "";
                var list = Queries.ExhibitsByEra(db, era);
                list.ForEach(Console.WriteLine);
                break;

            case "2":
                Console.Write("Пол (например М/Ж): ");
                var gender = Console.ReadLine() ?? "";
                Console.WriteLine(Queries.RevenueByGender(db, gender));
                break;

            case "3":
                Queries.VisitLog(db).ForEach(Console.WriteLine);
                break;

            case "4":
                Console.Write("Дата от (yyyy-mm-dd): ");
                var dateFrom = DateTime.Parse(Console.ReadLine()!);
                Console.Write("Дата до (yyyy-mm-dd): ");
                var dateTo = DateTime.Parse(Console.ReadLine()!);
                Console.WriteLine(Queries.TopVisitor(db, dateFrom, dateTo));
                break;
        }

        Console.WriteLine();
    }
}