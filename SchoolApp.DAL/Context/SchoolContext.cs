

using Microsoft.EntityFrameworkCore;
using SchoolApp.DAL.Entities;

namespace SchoolApp.DAL.Context
{
    public class SchoolContext : DbContext
    {
        public SchoolContext(DbContextOptions<SchoolContext> options) : base(options)
        {
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Instructor> Instructors { get; set; }

    }
   
}
