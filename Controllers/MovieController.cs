using Microsoft.AspNetCore.Mvc;
using _365InternDemoArchitectureNLayer.Interface.Service;
using _365InternDemoArchitectureNLayer.Models;

namespace _365InternDemoArchitectureNLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MovieController : Controller
    {
        private readonly IMovieService _movieService;

        public MovieController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            try
            {
                var movies = await _movieService.GetAllAsync();
                if (movies == null || !movies.Any())
                {
                    return Ok(new { message = "No Movie Items found" });
                }
                return Ok(new { message = "Successfully retrieved all movies", data = movies });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetMovieIdAsync(int id)
        {
            try
            {
                var movie = await _movieService.GetMovieIdAsync(id);
                if (movie == null)
                {
                    return NotFound(new { message = $"Movie Item with id {id} not found" });
                }
                return Ok(new { message = "Successfully retrieved movie", data = movie });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateMovieAsync(CreateMovieRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                await _movieService.CreateMovieAsync(request);
                return Ok(new { message = "Movie successfully created" });
            }
            catch (Exception ex)
            {
                // Lỗi từ Service (đã rollback) sẽ được bắt ở đây
                return StatusCode(500, new { message = "An error occurred while creating Movie", error = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateMovieAsync(int id, UpdateMovieRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Kiểm tra sự tồn tại trước khi cập nhật
                var movie = await _movieService.GetMovieIdAsync(id);
                if (movie == null)
                {
                    return NotFound(new { message = $"Movie Item with id {id} not found" });
                }

                await _movieService.UpdateMovieAsync(id, request);
                return Ok(new { message = $"Movie Item with id {id} successfully updated" });
            }
            catch (Exception ex)
            {
                // Lỗi từ Service (đã rollback) sẽ được bắt ở đây
                return StatusCode(500, new { message = $"An error occurred while updating movie", error = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteMovieAsync(int id)
        {
            try
            {
                var movie = await _movieService.GetMovieIdAsync(id);
                if (movie == null)
                {
                    return NotFound(new { message = $"Movie Item with id {id} not found" });
                }

                await _movieService.DeleteMovieAsync(id);
                return Ok(new { message = $"Movie with id {id} successfully deleted" });
            }
            catch (Exception ex)
            {
                // Lỗi từ Service (đã rollback) sẽ được bắt ở đây
                return StatusCode(500, new { message = $"An error occurred while deleting movie", error = ex.Message });
            }
        }
    }
}