using EF_Home_Work_Two.Entities;
using Microsoft.EntityFrameworkCore;

namespace EF_Home_Work_Two.Context
{
    internal class AcademyDataB : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=WINDOWS_11_ONUR\\MSSQLSERVER01;Initial Catalog=SchoolDatabase;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
            base.OnConfiguring(optionsBuilder);
        }
        public DbSet<Room> Room { get; set; }
        public DbSet<Group> Group { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
    }
}
