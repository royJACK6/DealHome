using DealHome.BLL.Interfaces;
using DealHome.BLL.Models;
using Microsoft.AspNetCore.Mvc;

namespace DealHome.PL.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaleController : ControllerBase
    {

        private readonly ISaleService _saleService;
        public SaleController(ISaleService saleService)
        {
            _saleService = saleService;
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            return Ok(_saleService.GetAll());
        }

        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            return Ok(_saleService.GetById(id));
        }

        [HttpPost("Buy")]
        public IActionResult Buy(SaleModel model)
        {
            _saleService.Buy(model);
            return Ok();
        }

        [HttpPut("Update My Order")]
        public IActionResult Update(SaleModel model)
        {
            _saleService.Update(model);
            return Ok();
        }

        [HttpDelete("DeleteById/{id}")]
        public IActionResult DeleteById(int id)
        {
            _saleService.Delete(id);
            return Ok();
        }
    }
}
