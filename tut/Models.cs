using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public class Exhibit
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Era { get; set; }

    public Exhibit(int id, string name, string era)
    {
        Id = id;
        Name = name;
        Era = era;
    }

    public override string ToString()
    {
        return $"{Id} | {Name} | {Era}";
    }
}

public class Visitor
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; }

    public Visitor(int id, string name, int age, string gender)
    {
        Id = id;
        Name = name;
        Age = age;
        Gender = gender;
    }

    public override string ToString()
    {
        return $"{Id} | {Name} | {Age} | {Gender}";
    }
}

public class Ticket
{
    public int HallId { get; set; }
    public int VisitorId { get; set; }
    public DateTime Date { get; set; }
    public decimal Cost { get; set; }

    public Ticket(int hallId, int visitorId, DateTime date, decimal cost)
    {
        HallId = hallId;
        VisitorId = visitorId;
        Date = date;
        Cost = cost;
    }

    public override string ToString()
    {
        return $"{HallId} | {VisitorId} | {Date:yyyy-MM-dd} | {Cost}";
    }
}