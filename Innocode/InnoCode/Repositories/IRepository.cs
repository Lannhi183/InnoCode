using InnoCode.Models.Entities;
using OpenQA.Selenium.Chrome;

namespace InnoCode.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task <ICollection<T>> GetAll();
        Task<T?> GetByIdAsync(int? id);
        Task AddAsync(T? entity);
        Task UpdateAsync(T? entity);
        Task DeleteByIdAsync(int? id);
        Task<List<SchoolInfo>> GetSchools();
        void SearchGoogle(ChromeDriver driver);
        Task<List<SchoolInfo>> Scrapingdata(ChromeDriver driver);
    }
}
