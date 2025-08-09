using GoodHabits.Database.Entities;
using Microsoft.EntityFrameworkCore;
namespace GoodHabits.Database
{
  public class GoodHabitsDbContext : DbContext
  {
    // public GoodHabitsDbContext(DbContextOptions<GoodHabitsDbContext> options) : base(options)
    // {
    // }

    public DbSet<Habit>? Habits { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
     // base.OnModelCreating(modelBuilder);
      SeedData.Seed(modelBuilder);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
     => optionsBuilder.UseSqlServer("Server=sqlserver; Database = GoodHabitsDatabase; User Id = sa; Password = Password1; Integrated Security = false; TrustServerCertificate = true; ");
    }
}