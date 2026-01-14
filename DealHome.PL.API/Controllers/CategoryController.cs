using DealHome.BLL.Interfaces;
using DealHome.BLL.Models;
using Microsoft.AspNetCore.Mvc;

namespace DealHome.PL.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {

        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            return Ok(_categoryService.GetAll());
        }

        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            return Ok(_categoryService.GetById(id));
        }

        [HttpPost("Add Category")]
        public IActionResult Add(CategoryModel model)
        {
            _categoryService.Add(model);
            return Ok();
        }

        [HttpPut("Update Categories")]
        public IActionResult Update(CategoryModel model)
        {
            _categoryService.Update(model);
            return Ok();
        }

        [HttpDelete("DeleteById/{id}")]
        public IActionResult DeleteById(int id)
        {
            _categoryService.Delete(id);
            return Ok();
        }
    }
}
