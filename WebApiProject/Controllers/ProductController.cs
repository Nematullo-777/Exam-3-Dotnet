using Domain.Entities;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


[Route("api/products")]
[ApiController]
public class ProductController(IProductService _productService,ILogger<ProductController> _logger) : ControllerBase
{
    private readonly IProductService productService = _productService;
    private readonly ILogger<ProductController> logger = _logger;

    [HttpPost]
    public async Task<IActionResult> CreateProduct(Product product)
    {
        try
        {
            await productService.CreateProductAsync(product);
            logger.LogInformation("Product created successfully.");
            return CreatedAtAction(nameof(productService.GetProductByIdAsync), new { id = product.Id }, product);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating product.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProduct(int id)
    {
        try
        {
            var product = await productService.GetProductByIdAsync(id);
            if (product == null)
            {
                logger.LogWarning("Product not found.");
                return NotFound("Product not found");
            }
            return Ok(product);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching product.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet]
    public async Task<IActionResult> ListProducts()
    {
        try
        {
            var products = await productService.GetProductsAsync();
            return Ok(products);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching products.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        try
        {
            await productService.DeleteProductAsync(id);
            logger.LogInformation("Product deleted successfully.");
            return NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting product.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, Product product)
    {
        try
        {
            await productService.UpdateProductAsync(id, product);
            logger.LogInformation("Product updated successfully.");
            return NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating product.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStockProducts()
    {
        try
        {
            var products = await productService.GetProductsLowstockAsync();
            return Ok(products);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching low stock products.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("statistics")]
    public async Task<IActionResult> GetProductStatistics()
    {
        try
        {
            var statistics = await productService.GetProductsStatisticsAsync();
            return Ok(statistics);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching product statistics.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("details/{id}")]
    public async Task<IActionResult> GetProductDetails(int id)
    {
        try
        {
            var product = await productService.GetProductsDatailsByIdAsync(id);
            if (product == null)
            {
                logger.LogWarning("Product not found.");
                return NotFound("Product not found");
            }
            return Ok(product);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching product details.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("dashboard/statistics")]
    public async Task<IActionResult> GetDashboardStatistics()
    {
        try
        {
            var statistics = await productService.GetDashboardStatisticsAsync();
            return Ok(statistics);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching dashboard statistics.");
            return StatusCode(500, "Internal server error");
        }
    }

}
