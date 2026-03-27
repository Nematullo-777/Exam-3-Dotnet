using Domain.Entities;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


[Route("api/stock-adjustments")]
[ApiController]
public class StockAdjustmentController(IStockAdjustmentService _stockAdjustmentService,ILogger<StockAdjustmentController> _logger) : ControllerBase
{
    private readonly IStockAdjustmentService stockAdjustmentService = _stockAdjustmentService;
    private readonly ILogger<StockAdjustmentController> logger = _logger;

    [HttpPost]
    public async Task<IActionResult> CreateStockAdjustment(StockAdjustment stockAdjustment)
    {
        try
        {
            await stockAdjustmentService.CreateStockAdjustmentAsync(stockAdjustment);
            logger.LogInformation("Stock adjustment created successfully.");
            return CreatedAtAction(nameof(stockAdjustmentService.GetStockAdjustmentByIdAsync), new { id = stockAdjustment.Id }, stockAdjustment);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating stock adjustment.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetStockAdjustment(int id)
    {
        try
        {
            var stockAdjustment = await stockAdjustmentService.GetStockAdjustmentByIdAsync(id);
            if (stockAdjustment == null)
            {
                logger.LogWarning("Stock adjustment not found.");
                return NotFound("Stock adjustment not found");
            }
            return Ok(stockAdjustment);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching stock adjustment.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStockAdjustment(int id)
    {
        try
        {
            await stockAdjustmentService.DeleteStockAdjustmentAsync(id);
            logger.LogInformation("Stock adjustment deleted successfully.");
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning(ex, "Stock adjustment not found.");
            return NotFound("Stock adjustment not found");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting stock adjustment.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet]
    public async Task<IActionResult> ListStockAdjustments()
    {
        try
        {
            var stockAdjustments = await stockAdjustmentService.GetStockAdjustmentsAsync();
            return Ok(stockAdjustments);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching stock adjustments.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStockAdjustment(int id, StockAdjustment stockAdjustment)
    {
        try
        {
            await stockAdjustmentService.UpdateStockAdjustmentAsync(id, stockAdjustment);
            logger.LogInformation("Stock adjustment updated successfully.");
            return NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating stock adjustment.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("history/{productId}")]
    public async Task<IActionResult> GetStockAdjustmentHistory(int productId)
    {
        try
        {
            var history = await stockAdjustmentService.GetStockAdjustmentsHistoryProductIdAsync(productId);
            return Ok(history);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching stock adjustment history.");
            return StatusCode(500, "Internal server error");
        }
    }
}
