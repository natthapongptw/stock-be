using Microsoft.AspNetCore.Mvc;
using StockAPI.Services;
using StockAPI.Models;

namespace StockAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StockController : ControllerBase
{
    private readonly StockService _service;

    public StockController(StockService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetProductAll()
    {
        var data = _service.GetProductAll();
        return Ok(data);
    }

    [HttpPut]
    public IActionResult UpdateStock([FromBody] List<ProductInput> updatedProducts)
    {
        var data = _service.UpdateStock(updatedProducts);
        return Ok(data);
    }
}
