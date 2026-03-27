using Domain.Entities;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


[Route("api/sales")]
[ApiController]
public class SaleController(ISaleService _saleService,ILogger<SaleController> _logger) : ControllerBase
{
    private readonly ISaleService saleService = _saleService;
    private readonly ILogger<SaleController> logger = _logger;

    [HttpPost]
    public async Task<IActionResult> CreateSale(Sale sale)
    {
        try
        {
            await saleService.CreateSaleAsync(sale);
            logger.LogInformation("Sale created successfully.");
            return CreatedAtAction(nameof(saleService.GetSaleByIdAsync), new { id = sale.Id }, sale);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating sale.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetSale(int id)
    {
        try
        {
            var sale = await saleService.GetSaleByIdAsync(id);
            if (sale == null)
            {
                logger.LogWarning("Sale not found.");
                return NotFound("Sale not found");
            }
            return Ok(sale);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching sale.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet]
    public async Task<IActionResult> ListSales()
    {
        try
        {
            var sales = await saleService.GetSalesAsync();
            return Ok(sales);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching sales.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSale(int id)
    {
        try
        {
            await saleService.DeleteSaleAsync(id);
            logger.LogInformation("Sale deleted successfully.");
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning(ex, "Sale not found.");
            return NotFound("Sale not found");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting sale.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSale(int id, Sale sale)
    {
        if (id != sale.Id)
        {
            return BadRequest("Sale ID mismatch.");
        }
        try
        {
            await saleService.UpdateSaleAsync(id, sale);
            logger.LogInformation("Sale updated successfully.");
            return NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating sale.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("from-to")]
    public async Task<IActionResult> GetSalesFromTo(DateTime from, DateTime to)
    {
        try
        {
            var sales = await saleService.GetSalesFromDateToDateAsync(from, to);
            return Ok(sales);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching sales from-to.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("top-products")]
    public async Task<IActionResult> GetTopProducts()
    {
        try
        {
            var products = await saleService.GetSalesTopProductsAsync();
            return Ok(products);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching top products.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("daily-revenue")]
    public async Task<IActionResult> GetDailyRevenue(DateTime from, DateTime to)
    {
        try
        {
            var revenue = await saleService.GetReportsDailyrevenueAsync(from, to);
            return Ok(revenue);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching daily revenue.");
            return StatusCode(500, "Internal server error");
        }
    }
}
