using Microsoft.EntityFrameworkCore;
using ObrozovAAG.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObrozovAAG.Data
{
    public class DataBase : DbContext
    {
        public DbSet<CourseAccaunt> CourseAccaunt {  get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=3-305-0\sqlexpress;Database=Course_And_Chat;User id=sa;Password=123;TrustServerCertificate=True");
        }
    }
}
