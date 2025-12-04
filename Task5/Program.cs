using System;
using System.Collections.Generic;
using System.Linq;

class CashierSales
{
    public string CashierName { get; set; }
    public decimal SalesAmount { get; set; }
}

class Applicant
{
    public string Name { get; set; }
    public int Age { get; set; }
}

class Song
{
    public string Title { get; set; }
    public int DurationSeconds { get; set; }
}

class Program
{
    static void Main()
    {
        // Aggregation 
        List<CashierSales> sales = new List<CashierSales>
        {
            new CashierSales { CashierName = "Ram",  SalesAmount = 5000m },
            new CashierSales { CashierName = "Sita", SalesAmount = 7000m },
            new CashierSales { CashierName = "Hari", SalesAmount = 6500m }
        };

        int totalCashiers = sales.Count();
        decimal totalSales = sales.Sum(c => c.SalesAmount);
        decimal maxSales = sales.Max(c => c.SalesAmount);
        decimal minSales = sales.Min(c => c.SalesAmount);
        decimal avgSales = sales.Average(c => c.SalesAmount);

        Console.WriteLine($"Total cashiers: {totalCashiers}");
        Console.WriteLine($"Total sales: {totalSales}");
        Console.WriteLine($"Highest sale: {maxSales}");
        Console.WriteLine($"Lowest sale: {minSales}");
        Console.WriteLine($"Average sale: {avgSales}");

        // Quantifier Operators 
        List<Applicant> applicants = new List<Applicant>
        {
            new Applicant { Name = "A", Age = 17 },
            new Applicant { Name = "B", Age = 18 },
            new Applicant { Name = "C", Age = 20 }
        };

        bool anyUnder18 = applicants.Any(a => a.Age < 18);
        bool allAbove16 = applicants.All(a => a.Age > 16);

        Console.WriteLine($"\nAny applicant under 18? {anyUnder18}");
        Console.WriteLine($"Are all applicants above 16? {allAbove16}");

        // Element Operators 
        List<Song> songs = new List<Song>
        {
            new Song { Title = "Song 1", DurationSeconds = 180 }, // 3 min
            new Song { Title = "Song 2", DurationSeconds = 250 }, // 4+ min
            new Song { Title = "Song 3", DurationSeconds = 420 }  // 7 min
        };

        Song firstSong = songs.First();
        Song lastSong = songs.Last();
        Song firstAbove4Min = songs.First(s => s.DurationSeconds > 240);  // >4 min
        Song firstAbove10MinOrNull =
            songs.FirstOrDefault(s => s.DurationSeconds > 600);           // >10 min

        Console.WriteLine($"\nFirst song: {firstSong.Title}");
        Console.WriteLine($"Last song: {lastSong.Title}");
        Console.WriteLine($"First song >4 min: {firstAbove4Min.Title}");

        if (firstAbove10MinOrNull == null)
            Console.WriteLine("No song longer than 10 minutes (safe result).");
        else
            Console.WriteLine($"First song >10 min: {firstAbove10MinOrNull.Title}");
    }
}
