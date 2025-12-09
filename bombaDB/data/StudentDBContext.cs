using bombaDB.models;
using Microsoft.EntityFrameworkCore;

namespace bombaDB.data
{
    internal class StudentDBContext : DbContext
    {
        public DbSet<Students> _students { get; set; }
        public DbSet<Courses> _courses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=JEGO\\SQLEXPRESS;Initial Catalog=bombaStudent;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite");
        }
    }
}
