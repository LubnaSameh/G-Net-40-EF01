using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace G_Net_40_EF01
{
    #region Domain Models
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }

        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }

    public class Author
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Biography { get; set; }
        public DateTime DateOfBirth { get; set; }

        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }

    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Isbn { get; set; }
        public decimal Price { get; set; }
        public int NumberOfPages { get; set; }
        public int PublishYear { get; set; }
        public bool IsInStock { get; set; }

        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }

        public int AuthorId { get; set; }
        public virtual Author Author { get; set; }
    }
    #endregion

    #region Data Context
    public class AppDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=ReadMoreBooksDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
    #endregion

    #region Application Entry Point
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("======= EF CORE ASSIGNMENT 01 =======");

            using (AppDbContext context = new AppDbContext())
            {
                Console.WriteLine("\nInitializing Database...");

                bool isCreated = context.Database.EnsureCreated();

                if (isCreated)
                {
                    Console.WriteLine("SUCCESS: Database 'ReadMoreBooksDb' created successfully.");
                }
                else
                {
                    Console.WriteLine("Database already Connected.");
                }

                int count = context.Model.GetEntityTypes().Count();
                Console.WriteLine($"Number of configured entities: {count}");
            }

        }
    }
    #endregion
}