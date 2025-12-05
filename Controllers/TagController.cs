using Microsoft.AspNetCore.Mvc;
using _365InternDemoArchitectureNLayer.Interface.Service;
using _365InternDemoArchitectureNLayer.Models;

namespace _365InternDemoArchitectureNLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TagController : Controller
    {
        private readonly ITagService _tagService;

        public TagController(ITagService tagService)
        {
            _tagService = tagService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _tagService.GetAllAsync();
            return Ok(new { message = "Lấy danh sách Tag thành công", data });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _tagService.GetByIdAsync(id);
            if (data == null) return NotFound(new { message = $"Không tìm thấy Tag với id {id}" });
            return Ok(new { message = "Tìm thấy Tag", data });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTagRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var newTag = await _tagService.CreateAsync(request);
            return Ok(new { message = "Tạo Tag thành công", data = newTag });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateTagRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = await _tagService.GetByIdAsync(id);
            if (existing == null) return NotFound(new { message = $"Không tìm thấy Tag {id}" });

            await _tagService.UpdateAsync(id, request);
            return Ok(new { message = "Cập nhật Tag thành công" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _tagService.GetByIdAsync(id);
            if (existing == null) return NotFound(new { message = $"Không tìm thấy Tag {id}" });

            await _tagService.DeleteAsync(id);
            return Ok(new { message = "Xóa Tag thành công" });
        }
    }
}