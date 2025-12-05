using Microsoft.AspNetCore.Mvc;
using _365InternDemoArchitectureNLayer.Interface.Service;
using _365InternDemoArchitectureNLayer.Models;

namespace _365InternDemoArchitectureNLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _categoryService.GetAllAsync();
            return Ok(new { message = "Lấy danh sách Category thành công", data });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _categoryService.GetByIdAsync(id);
            if (data == null) return NotFound(new { message = $"Không tìm thấy Category với id {id}" });
            return Ok(new { message = "Tìm thấy Category", data });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var newCategory = await _categoryService.CreateAsync(request);
            return Ok(new { message = "Tạo Category thành công", data = newCategory });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateCategoryRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = await _categoryService.GetByIdAsync(id);
            if (existing == null) return NotFound(new { message = $"Không tìm thấy Category {id}" });

            await _categoryService.UpdateAsync(id, request);
            return Ok(new { message = "Cập nhật Category thành công" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _categoryService.GetByIdAsync(id);
            if (existing == null) return NotFound(new { message = $"Không tìm thấy Category {id}" });

            try
            {
                await _categoryService.DeleteAsync(id);
                return Ok(new { message = "Xóa Category thành công" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi xóa (có thể Category đang chứa Phim)", error = ex.Message });
            }
        }
    }
}