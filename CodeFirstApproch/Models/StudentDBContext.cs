using Microsoft.EntityFrameworkCore;

namespace CodeFirstApproch.Models
{
    public class StudentDBContext: DbContext
    {
        public StudentDBContext(DbContextOptions options): base(options)
        {

        }

        public DbSet<Student> Students { get; set; }//Resprents Database Table
    }
}
