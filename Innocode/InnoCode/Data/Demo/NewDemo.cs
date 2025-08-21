using InnoCode.Models.Entities;

namespace InnoCode.Data.Demo
{
    public static class NewDemo
    {
        public static void Seed(AppDbContext context)
        {

            context.News.AddRange(
                new New { Title = "Trí tuệ Nhân tạo tại Đại học FPT", ShortDescription = "Chương trình Trí tuệ Nhân tạo tại Đại học FPT đào tạo toàn diện, từ cơ bản đến nâng cao, với nhiều ứng dụng thực tế", Description = "hi", CateID = 1, ImgUrl = "hi" },
                new New { Title = "Đóng góp của FPT vào lĩnh vực AI", ShortDescription = "FPT thành cổ đông chiến lược của startup AI hàng đầu toàn cầu. Đại học FPT đóng góp vào Trí tuệ Nhân tạo (AI) qua đào tạo, nghiên cứu ứng dụng, hợp tác doanh nghiệp và phát triển cộng đồng AI tại Việt Nam", Description = "hi", CateID = 1, ImgUrl = "hi" },
                new New { Title = "Chương trình đào tạo về AI ở Đại học FPT", ShortDescription = "Chương trình học quốc tế, học cùng chuyên gia, thực hành sâu, và hỗ trợ khởi nghiệp giúp sinh viên Đại học FPT phát triển kỹ năng thực tiễn và làm việc với các doanh nghiệp công nghệ hàng đầu.", Description = "hi", CateID = 1 , ImgUrl = "hi" }
            );

            context.SaveChanges();
        }
    }
}