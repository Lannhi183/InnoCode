using InnoCode.Models.Entities;


namespace InnoCode.Data.Demo
{
    public static class CategoryDemo
    {
        public static void Seed(AppDbContext context)
        {
            if (context.Categories.Any())
            {
                return;
            }

            context.Categories.AddRange(
                new Category { CategoryName = "Trí tuệ nhân tạo" },
                new Category { CategoryName = "Bán dẫn" },
                new Category { CategoryName = "Xe điện" },
                new Category { CategoryName = "Chuyển đổi số" },
                new Category { CategoryName = "Môi trường Xanh" }
            );

            context.SaveChanges();
        }
    }
}