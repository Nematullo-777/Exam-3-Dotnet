using System;
using Domain.Dtos;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Service;

public class CategoryService(AppDbContext _context, ILogger<CategoryService> _logger) : ICategoryService
{
    private readonly AppDbContext context = _context;
    private readonly ILogger<CategoryService> logger = _logger;

    public async Task CreateCategory(Category category)
    {
        if (category == null)
        {
            logger.LogWarning("Category cannot be null.");
            throw new ArgumentNullException(nameof(category), "Category cannot be null.");
        }

        if (string.IsNullOrWhiteSpace(category.Name))
        {
            logger.LogWarning("Category name cannot be empty.");
            throw new ArgumentException("Category name cannot be empty.", nameof(category));
        }

        if (await context.Categories.AnyAsync(c => c.Name == category.Name))
        {
            logger.LogWarning("Category with the same name already exists.");
            throw new InvalidOperationException("Category with the same name already exists.");
        }
        try
        {
            context.Categories.Add(category);
            await context.SaveChangesAsync();
            logger.LogInformation("Category created successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating category.");
            throw;
        }
    }

    public async Task DeleteCategory(int id)
    {
        if (id <= 0)
        {
            logger.LogWarning("Invalid category ID.");
            throw new ArgumentException("Invalid category ID.", nameof(id));
        }
        if (!await context.Categories.AnyAsync(c => c.Id == id))
        {
            logger.LogWarning("Category not found.");
            throw new InvalidOperationException("Category not found.");
        }
        try
        {
            var category = context.Categories.Find(id);
            if (category == null)
            {
                logger.LogWarning("Category not found.");
                throw new InvalidOperationException("Category not found.");
            }

            context.Categories.Remove(category);
            await context.SaveChangesAsync();
            logger.LogInformation("Category deleted successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting category.");
            throw;
        }
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        try
        {
            var categories = await context.Categories.ToListAsync();
            logger.LogInformation("Categories retrieved successfully.");
            return categories;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving categories.");
            throw;
        }
    }

    public async Task<List<GetCategoriesWithProducts>> GetCategoriesWithProductsAsync()
    {
        try
        {
            var categoriesWithProducts = await context.Categories
                .Select(c => new GetCategoriesWithProducts
                {
                    CategoryId = c.Id,
                    CategoryName = c.Name,
                    Products = c.Products!.Select(p => new GetProductsDto
                    {
                        ProductId = p.Id,
                        ProductName = p.Name,
                        Price = p.Price
                    }).ToList()
                })
                .ToListAsync();

            logger.LogInformation("Categories with products retrieved successfully.");
            return categoriesWithProducts;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving categories with products.");
            throw;
        }
    }

    public async Task<Category?> GetCategoryByIdAsync(int id)
    {
        if (id <= 0)
        {
            logger.LogWarning("Invalid category ID.");
            throw new ArgumentException("Invalid category ID.", nameof(id));
        }

        if (!await context.Categories.AnyAsync(c => c.Id == id))
        {
            logger.LogWarning("Category not found.");
            throw new InvalidOperationException("Category not found.");
        }
        try
        {
            var category = await context.Categories.FindAsync(id);
            logger.LogInformation("Category retrieved successfully.");
            return category;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving category.");
            throw;
        }
    }

    public async Task UpdateCategory(int id, Category category)
    {
        if (id <= 0)
        {
            logger.LogWarning("Invalid category ID.");
            throw new ArgumentException("Invalid category ID.", nameof(id));
        }
        if (category == null)
        {
            logger.LogWarning("Category cannot be null.");
            throw new ArgumentNullException(nameof(category), "Category cannot be null.");
        }
        try
        {
            var existingCategory = await context.Categories.FindAsync(id);
            if (existingCategory == null)
            {
                logger.LogWarning("Category not found.");
                throw new InvalidOperationException("Category not found.");
            }

            existingCategory.Name = category.Name;

            await context.SaveChangesAsync();
            logger.LogInformation("Category updated successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating category.");
            throw;
        }
    }
}
