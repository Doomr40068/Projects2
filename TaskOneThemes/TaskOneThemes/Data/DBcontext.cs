using Microsoft.EntityFrameworkCore;
using System;
using System.Diagnostics;
using System.IO;
using TaskOneThemes.Model;

namespace TaskOneThemes.Data
{
    public class DBcontext : DbContext
    {
        public DbSet<Menus> menuProduct { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbPath = GetDatabasePath();
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
            Debug.WriteLine($"Database path: {dbPath}");
        }

        private string GetDatabasePath()
        {
            string dbPath;

            // Для Android
            if (OperatingSystem.IsAndroid())
            {
                // Пробуем найти существующую БД или создаем новую
                dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MainProduct.db");
                Debug.WriteLine($"Android DB path: {dbPath}");

                // Если БД нет - создаем пустую
                if (!File.Exists(dbPath))
                {
                    Debug.WriteLine("Android: MainProduct.db not found, will create new");
                }
                else
                {
                    Debug.WriteLine("Android: Using existing MainProduct.db");
                }
            }
            // Для Windows
            else
            {
                dbPath = "MenuProduct.db"; // Такое же имя как раньше
                Debug.WriteLine($"Windows DB path: {dbPath}");
            }

            return dbPath;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Menus>(entity =>
            {
                entity.ToTable("Menus");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Title).IsRequired();
                entity.Property(e => e.Description);
                entity.Property(e => e.Price);
                entity.Property(e => e.ImageSource);
                entity.Property(e => e.CommandParameter);
            });
        }
    }
}