using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;

public static class ExcelDb
{
    public static MuseumDb Load(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Excel файл не найден", path);
        }

        var db = new MuseumDb();

        using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        var wb = new HSSFWorkbook(fs);

        ReadExhibits(wb.GetSheet("Экспонаты") ?? throw new Exception("Нет листа 'Экспонаты'"), db);
        ReadVisitors(wb.GetSheet("Посетители") ?? throw new Exception("Нет листа 'Посетители'"), db);
        ReadTickets(wb.GetSheet("Билеты") ?? throw new Exception("Нет листа 'Билеты'"), db);

        return db;
    }

    static void ReadExhibits(ISheet sheet, MuseumDb db)
    {
        for (int i = 1; i <= sheet.LastRowNum; i++)
        {
            var row = sheet.GetRow(i);
            if (row == null)
            {
                continue;
            }

            int id = (int)(row.GetCell(0)?.NumericCellValue ?? 0);
            string name = row.GetCell(1)?.ToString() ?? "";
            string era = row.GetCell(2)?.ToString() ?? "";

            db.Exhibits.Add(new Exhibit(id, name, era));
        }
    }

    static void ReadVisitors(ISheet sheet, MuseumDb db)
    {
        for (int i = 1; i <= sheet.LastRowNum; i++)
        {
            var row = sheet.GetRow(i);
            if (row == null)
            {
                continue;
            }

            int id = (int)(row.GetCell(0)?.NumericCellValue ?? 0);
            string name = row.GetCell(1)?.ToString() ?? "";
            int age = (int)(row.GetCell(2)?.NumericCellValue ?? 0);
            string gender = row.GetCell(3)?.ToString() ?? "";

            db.Visitors.Add(new Visitor(id, name, age, gender));
        }
    }

    static void ReadTickets(ISheet sheet, MuseumDb db)
    {
        for (int i = 1; i <= sheet.LastRowNum; i++)
        {
            var row = sheet.GetRow(i);
            if (row == null)
            {
                continue;
            }

            int hallId = (int)(row.GetCell(0)?.NumericCellValue ?? 0);
            int visitorId = (int)(row.GetCell(1)?.NumericCellValue ?? 0);
            DateTime date = row.GetCell(2)?.DateCellValue ?? DateTime.MinValue;
            decimal cost = (decimal)(row.GetCell(3)?.NumericCellValue ?? 0);

            db.Tickets.Add(new Ticket(hallId, visitorId, date, cost));
        }
    }
    public static void Save(string path, MuseumDb db)
    {
        var wb = new HSSFWorkbook();

        WriteExhibits(wb.CreateSheet("Экспонаты"), db);
        WriteVisitors(wb.CreateSheet("Посетители"), db);
        WriteTickets(wb.CreateSheet("Билеты"), db);

        using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
        wb.Write(fs);
    }

    static void WriteExhibits(ISheet sheet, MuseumDb db)
    {
        var header = sheet.CreateRow(0);
        header.CreateCell(0).SetCellValue("ID");
        header.CreateCell(1).SetCellValue("Название");
        header.CreateCell(2).SetCellValue("Эпоха");

        for (int i = 0; i < db.Exhibits.Count; i++)
        {
            var e = db.Exhibits[i];
            var r = sheet.CreateRow(i + 1);
            r.CreateCell(0).SetCellValue(e.Id);
            r.CreateCell(1).SetCellValue(e.Name);
            r.CreateCell(2).SetCellValue(e.Era);
        }
    }

    static void WriteVisitors(ISheet sheet, MuseumDb db)
    {
        var header = sheet.CreateRow(0);
        header.CreateCell(0).SetCellValue("ID");
        header.CreateCell(1).SetCellValue("Имя");
        header.CreateCell(2).SetCellValue("Возраст");
        header.CreateCell(3).SetCellValue("Пол");

        for (int i = 0; i < db.Visitors.Count; i++)
        {
            var v = db.Visitors[i];
            var r = sheet.CreateRow(i + 1);
            r.CreateCell(0).SetCellValue(v.Id);
            r.CreateCell(1).SetCellValue(v.Name);
            r.CreateCell(2).SetCellValue(v.Age);
            r.CreateCell(3).SetCellValue(v.Gender);
        }
    }

    static void WriteTickets(ISheet sheet, MuseumDb db)
    {
        var header = sheet.CreateRow(0);
        header.CreateCell(0).SetCellValue("ID зала");
        header.CreateCell(1).SetCellValue("ID посетителя");
        header.CreateCell(2).SetCellValue("Дата");
        header.CreateCell(3).SetCellValue("Стоимость");

        for (int i = 0; i < db.Tickets.Count; i++)
        {
            var t = db.Tickets[i];
            var r = sheet.CreateRow(i + 1);
            r.CreateCell(0).SetCellValue(t.HallId);
            r.CreateCell(1).SetCellValue(t.VisitorId);
            r.CreateCell(2).SetCellValue(t.Date.ToString("yyyy-MM-dd"));
            r.CreateCell(3).SetCellValue((double)t.Cost);
        }
    }
}

