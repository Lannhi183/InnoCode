using InnoCode.Data.Demo;

namespace InnoCode.Data
{
    public class DbInitializer
    {
        public static void Initialize(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            using (var context = serviceProvider.GetRequiredService<AppDbContext>())
            {
                bool isDemoVersion = configuration.GetValue<bool>("ApplicationConfiguration:IsDemoVersion");
                if (!isDemoVersion)
                {
                    return;
                }

                CategoryDemo.Seed(context);
                NewDemo.Seed(context);
            }
        }
    }
}
