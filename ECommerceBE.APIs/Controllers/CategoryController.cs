using ECommerceBE.Core.Services;
using ECommerceBE.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceBE.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryService _categoryService;
        public CategoryController(CategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var result = _categoryService.GetAll();

            return Ok(result);
        }
    }
}
