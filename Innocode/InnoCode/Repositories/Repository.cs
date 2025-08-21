using InnoCode.Data;
using InnoCode.Models.Contracts;
using InnoCode.Models.Entities;
using Microsoft.EntityFrameworkCore;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace InnoCode.Repositories
{
    public class Repository<T> : IRepository<T> where T : class, IHasId
    {
        protected readonly AppDbContext _context;

        public Repository(AppDbContext context)
        {
            _context = context;
        }

        public virtual async Task<ICollection<T>> GetAll()
        {
            return await _context.Set<T>().ToListAsync();
        }

        public virtual async Task<T?> GetByIdAsync(int? id)
        {
            if (!id.HasValue)
            {
                throw new Exception("Unable to process, id is null");
            }

            var entity = await _context.Set<T>()
                .FirstOrDefaultAsync(x => x.Id == id);

            return entity;
        }

        public virtual async Task AddAsync(T? entity)
        {
            if (entity != null)
            {
                _context.Set<T>().Add(entity);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new Exception("Unable to process, entity is null");
            }
        }

        public virtual async Task UpdateAsync(T? entity)
        {
            if (entity != null)
            {
                _context.Set<T>().Update(entity);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new Exception("Unable to process, entity is null");
            }
        }

        public virtual async Task DeleteByIdAsync(int? id)
        {
            if (!id.HasValue)
            {
                throw new Exception("Unable to process, id is null");
            }

            var entity = await _context.Set<T>()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity != null)
            {
                _context.Set<T>().Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public Task<T> UseOpenAIPromrt(string html)
        {
            throw new NotImplementedException();
        }

        public void SearchGoogle(ChromeDriver driver)
        {

            try
            {
                driver.Navigate().GoToUrl("https://www.google.com/");
                IWebElement textarea = driver.FindElement(By.ClassName("gLFyf"));
                textarea.SendKeys("fpteducation");
                textarea.SendKeys(Keys.Enter);
                Thread.Sleep(2000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

        }

        public async Task<List<SchoolInfo>> Scrapingdata(ChromeDriver driver)
        {
            var chromeOptions = new ChromeOptions();
            chromeOptions.AddArgument("--ignore-certificate-errors-spki-list");
            chromeOptions.AddArgument("--ignore-certificate-errors");

            List<SchoolInfo> schools = new List<SchoolInfo>();
            try
            {
                driver.Navigate().GoToUrl("https://fpt.edu.vn/");

                await Task.Delay(1000);

                var schoolDivs = driver.FindElements(By.CssSelector("div.element-item"));
                int count = 0;

                foreach (var schoolDiv in schoolDivs)
                {
                    if (count >= 4)
                        break;

                    var schoolLink = schoolDiv.FindElement(By.CssSelector("a"));
                    var schoolUrl = schoolLink.GetAttribute("href");

                    ((IJavaScriptExecutor)driver).ExecuteScript($"window.open('{schoolUrl}', '_blank');");

                    driver.SwitchTo().Window(driver.WindowHandles[^1]);

                    var mainElement = driver.FindElement(By.CssSelector("div.fe-row.padding-all"));
                    var schoolName = mainElement.FindElement(By.CssSelector("h3")).Text;
                    var schoolDescriptions = mainElement.FindElements(By.CssSelector("div.row.tableWrapper p"));
                    string schoolDescription = string.Join(" - ", schoolDescriptions.Select(description => description.Text));


                    schools.Add(
                            new SchoolInfo
                            {
                                SchoolName = schoolName,
                                SchoolDescription = schoolDescription,
                            }
                        );

                    await Task.Delay(20000);

                    driver.Close();

                    driver.SwitchTo().Window(driver.WindowHandles[0]);

                    count++;
                }

                return schools;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                return new List<SchoolInfo>();
            }
            finally
            {
                driver.Quit();
            }
        }


        public async Task<List<SchoolInfo>> GetSchools()
        {

            using (var driver = new ChromeDriver())

            {
                SearchGoogle(driver);
                var schools = await Scrapingdata(driver);
                foreach (SchoolInfo school in schools)
                {
                    var newSchoolInfo = new SchoolInfo
                    {
                        SchoolName = school.SchoolName,
                        SchoolDescription = school.SchoolDescription
                    };
                    _context.SchoolInfoes.Add(newSchoolInfo);
                }

                await _context.SaveChangesAsync();
                return schools;   
            }
        }
    }
}