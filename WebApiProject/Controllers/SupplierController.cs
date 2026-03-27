using Domain.Entities;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


[Route("api/suppliers")]
[ApiController]
public class SupplierController(ISupplierService _supplierService,ILogger<SupplierController> _logger) : ControllerBase
{
    private readonly ISupplierService supplierService = _supplierService;
    private readonly ILogger<SupplierController> logger = _logger;

    [HttpPost]
    public async Task<IActionResult> CreateSupplier(Supplier supplier)
    {
        try
        {
            await supplierService.CreateSupplierAsync(supplier);
            logger.LogInformation("Supplier created successfully.");
            return CreatedAtAction(nameof(supplierService.GetSupplierByIdAsync), new { id = supplier.Id }, supplier);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating supplier.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetSupplier(int id)
    {
        try
        {
            var supplier = await supplierService.GetSupplierByIdAsync(id);
            if (supplier == null)
            {
                logger.LogWarning("Supplier not found.");
                return NotFound("Supplier not found");
            }
            return Ok(supplier);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching supplier.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet]
    public async Task<IActionResult> ListSuppliers()
    {
        try
        {
            var suppliers = await supplierService.GetSuppliersAsync();
            return Ok(suppliers);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching suppliers.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSupplier(int id, Supplier supplier)
    {
        try
        {
            await supplierService.UpdateSupplierAsync(id, supplier);
            logger.LogInformation("Supplier updated successfully.");
            return NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating supplier.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSupplier(int id)
    {
        try
        {
            await supplierService.DeleteSupplierAsync(id);
            logger.LogInformation("Supplier deleted successfully.");
            return NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting supplier.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("with-products")]
    public async Task<IActionResult> GetSupplierWithProducts()
    {
        try
        {
            var supplier = await supplierService.GetSuppliersWithProductsAsync();
            return Ok(supplier);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching supplier with products.");
            return StatusCode(500, "Internal server error");
        }
    }
}
