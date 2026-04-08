using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace PR_23_102Budarnyj4.Entity
{
    public class AISContext : DbContext
    {
        public AISContext() : base("name=AISContext")
        {
        }

        public DbSet<Group> Groups { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
            base.OnModelCreating(modelBuilder);
        }
    }
}