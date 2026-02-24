using System.Collections.Generic;

public class MuseumDb
{
    public List<Exhibit> Exhibits { get; } = new();
    public List<Visitor> Visitors { get; } = new();
    public List<Ticket> Tickets { get; } = new();
}