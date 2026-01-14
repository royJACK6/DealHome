using DealHome.BLL.Models;
using Microsoft.AspNetCore.Mvc;
using DealHome.BLL.Interfaces;

namespace DealHome.PL.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {

        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            return Ok(_productService.GetAll());
        }

        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            return Ok(_productService.GetById(id));
        }

        [HttpPost("Add")]
        public IActionResult AddProduct(ProductModel model)
        {
            _productService.AddProduct(model);
            return Ok();
        }

        [HttpPut("Update")]
        public IActionResult Update(ProductModel model)
        {
            _productService.Update(model);
            return Ok();
        }

        [HttpDelete("DeleteById/{id}")]
        public IActionResult DeleteById(int id)
        {
            _productService.Delete(id);
            return Ok();
        }
    }
}
