using HW04S1110066.Models;

namespace HW04S1110066.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext db)
        {
            if (db.Foods.Any()) return;
            db.Foods.AddRange(
                new Food { Name = "雞胸肉", Price = 65, Category = "蛋白質", LaunchDate = DateTime.Today.AddDays(-7) },
                new Food { Name = "地瓜", Price = 30, Category = "澱粉", LaunchDate = DateTime.Today.AddDays(-3) },
                new Food { Name = "生菜沙拉", Price = 50, Category = "蔬菜", LaunchDate = DateTime.Today }
            );
            db.SaveChanges();
        }
    }
}
