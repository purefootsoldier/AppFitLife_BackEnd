using System;

using AppFitLife.Infrastructure.Data.Contexts;

namespace AppFitLife.Infrastructure.Data
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Creating db, Hold on.....");
            dbContext db = new dbContext();
            db.Database.EnsureCreated();
            Console.WriteLine("DB Created Successfully");
            Console.ReadKey();
        }
    }
}