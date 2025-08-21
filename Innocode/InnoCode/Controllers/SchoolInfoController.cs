using InnoCode.DTOs;
using InnoCode.Models.Entities;
using InnoCode.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace InnoCode.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SchoolInfoController : ControllerBase
    {
        private readonly IRepository<SchoolInfo> _schoolRepository;

        public SchoolInfoController(IRepository<SchoolInfo> schoolRepository)
        {
            _schoolRepository = schoolRepository;
        }

        [HttpGet]
        public async Task<ActionResult<List<SchoolInfo>>> GetSchools()
        {
            var schools = await _schoolRepository.GetSchools();
            return Ok(schools);
        }

        [HttpGet("GetAll")]
        public async Task<IEnumerable<SchoolInfo>> GetAll()
        {
            var schools = await _schoolRepository.GetAll();
            List<SchoolInfo> result = new List<SchoolInfo>();
            foreach (var item in schools)
            {
                var school = new SchoolInfo
                {
                    Id = item.Id,
                    SchoolName = item.SchoolName,
                    SchoolDescription = item.SchoolDescription,
                };
                result.Add(school);
            }
            return result;
        }
    }
}
