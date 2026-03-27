using Domain.Entities;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


[Route("api/categories")]
[ApiController]
public class CategoryController(ICategoryService _categoryService,ILogger<CategoryController> _logger) : ControllerBase
{
    private readonly ICategoryService categoryService = _categoryService;
    private readonly ILogger<CategoryController> logger = _logger;

    [HttpPost]
    public async Task<IActionResult> CreateCategory(Category category)
    {
        try
        {
            await categoryService.CreateCategory(category);
            logger.LogInformation("Category created successfully.");
            return CreatedAtAction(nameof(categoryService.GetCategoryByIdAsync), new { id = category.Id }, category);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating category.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCategory(int id)
    {
        try
        {
            var category = await categoryService.GetCategoryByIdAsync(id);
            if (category == null)
            {
                logger.LogWarning("Category not found.");
                return NotFound("Category not found");
            }
            return Ok(category);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching category.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet]
    public async Task<IActionResult> ListCategories()
    {
        try
        {
            var categories = await categoryService.GetCategoriesAsync();
            return Ok(categories);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching categories.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCategory(int id, Category category)
    {
        try
        {
            await categoryService.UpdateCategory(id, category);
            logger.LogInformation("Category updated successfully.");
            return NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating category.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        try
        {
            await categoryService.DeleteCategory(id);
            logger.LogInformation("Category deleted successfully.");
            return NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting category.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("with-products")]
    public async Task<IActionResult> GetCategoriesWithProducts()
    {
        try
        {
            var categoriesWithProducts = await categoryService.GetCategoriesWithProductsAsync();
            return Ok(categoriesWithProducts);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching categories with products.");
            return StatusCode(500, "Internal server error");
        }
    }
}
