using InnoCode.DTOs;
using InnoCode.Models.Entities;
using InnoCode.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace InnoCode.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NewController : ControllerBase
    {
        private readonly IRepository<New> _newRepository;

        public NewController(IRepository<New> newRepository)
        {
            _newRepository = newRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<NewDto>> GetAll()
        {
            var news = await  _newRepository.GetAll();
            List<NewDto> result = new List<NewDto>();
            foreach (var item in news)
            {
                var newDto = new NewDto
                {
                    Id = item.Id,
                    Title = item.Title,
                    ShortDescription = item.ShortDescription,
                    Description = item.Description,
                    CateID = item.CateID,
                    ImgUrl = item.ImgUrl,
                };
                result.Add(newDto);
            }
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<NewDto>> GetById(int id)
        {
            var newsItem = await _newRepository.GetByIdAsync(id);
            if (newsItem == null)
            {
                return NotFound();
            }
            var newDto = new NewDto
            {
                Id = newsItem.Id,
                Title = newsItem.Title,
                ShortDescription = newsItem.ShortDescription,
                Description = newsItem.Description,
                ImgUrl= newsItem.ImgUrl,
                CateID = newsItem.CateID,
            };
            return Ok(newDto);
        }

        [HttpPost]
        public async Task<ActionResult> Create(New newsItem)
        {

            await _newRepository.AddAsync(newsItem);
            return CreatedAtAction(nameof(GetById), new { id = newsItem.Id }, newsItem);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, New newsItem)
        {
            if (id != newsItem.Id)
            {
                return BadRequest();
            }

            await _newRepository.UpdateAsync(newsItem);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _newRepository.DeleteByIdAsync(id);
            return NoContent();
        }
    }
}