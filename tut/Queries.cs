using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

public static class Queries
{
    // 1) Одна таблица -> ПЕРЕЧЕНЬ
    // Список экспонатов заданной эпохи
    public static List<Exhibit> ExhibitsByEra(MuseumDb db, string era)
        => db.Exhibits
            .Where(e => e.Era.Equals(era, StringComparison.OrdinalIgnoreCase))
            .ToList();

    // 2) Две таблицы -> ОДНО ЗНАЧЕНИЕ
    // Общая выручка от билетов посетителей пола X (Билеты + Посетители)
    public static decimal RevenueByGender(MuseumDb db, string gender)
    {
        var visitorIds = db.Visitors
            .Where(v => v.Gender.Equals(gender, StringComparison.OrdinalIgnoreCase))
            .Select(v => v.Id)
            .ToHashSet();

        return db.Tickets
            .Where(t => visitorIds.Contains(t.VisitorId))
            .Sum(t => t.Cost);
    }

    // 3) Три таблицы -> ПЕРЕЧЕНЬ
    // Перечень: "Дата | Посетитель | Экспонат | Стоимость"
    // (предполагаем, что Ticket.HallId совпадает с Exhibit.Id — если в твоём файле иначе, подправим)
    public static List<string> VisitLog(MuseumDb db)
    {
        var q = from t in db.Tickets
            join v in db.Visitors on t.VisitorId equals v.Id
            join e in db.Exhibits on t.HallId equals e.Id
            orderby t.Date
            select $"{t.Date:yyyy-MM-dd} | {v.Name} | {e.Name} | {t.Cost}";

        return q.ToList();
    }

    // 4) Три таблицы -> ОДНО ЗНАЧЕНИЕ
    // Имя посетителя, который принёс больше всего денег за период
    public static string TopVisitor(MuseumDb db, DateTime dateFrom, DateTime dateTo)
    {
        var q =
            from t in db.Tickets
            where t.Date.Date >= dateFrom.Date && t.Date.Date <= dateTo.Date
            join v in db.Visitors on t.VisitorId equals v.Id
            group t by v.Name into g
            let sum = g.Sum(x => x.Cost)
            orderby sum descending, g.Key
            select new { Name = g.Key, Sum = sum };

        var best = q.FirstOrDefault();
        return best == null ? "Нет данных" : $"{best.Name} ({best.Sum})";
    }
}