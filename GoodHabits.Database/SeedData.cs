using GoodHabits.Database.Entities;
using Microsoft.EntityFrameworkCore;
public static class SeedData
{
  public static void Seed(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<Habit>().HasData(
        new Habit { Id = 100, Name = "Exercise", Description = "Engage in physical activity for at least 30 minutes." },
        new Habit { Id = 101, Name = "Read", Description = "Read a book or article for at least 20 minutes." },
        new Habit { Id = 102, Name = "Meditate", Description = "Practice mindfulness or meditation for at least 10 minutes." },
        new Habit { Id = 103, Name = "Learn French", Description = "Become a francophone." },
        new Habit { Id = 104, Name = "Run a marathon", Description = "Get really fit." },
        new Habit { Id = 105, Name = "Write everyday", Description = "Finish your book project." },
        new Habit { Id = 106, Name = "Practice coding patterns", Description = "Learn more about coding patterns." }
    );
  }
}