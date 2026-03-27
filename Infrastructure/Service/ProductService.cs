using System;
using Domain.Dtos;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Service;

public class ProductService(AppDbContext _context, ILogger<ProductService> _logger) : IProductService
{
    private readonly AppDbContext context = _context;
    private readonly ILogger<ProductService> logger = _logger;

    public async Task CreateProductAsync(Product product)
    {
        if (product == null)
        {
            logger.LogWarning("Product cannot be null.");
            throw new ArgumentNullException(nameof(product), "Product cannot be null.");
        }

        if (string.IsNullOrWhiteSpace(product.Name))
        {
            logger.LogWarning("Product name cannot be empty.");
            throw new ArgumentException("Product name cannot be empty.", nameof(product));
        }

        if (product.Price <= 0)
        {
            logger.LogWarning("Product price must be positive.");
            throw new ArgumentException("Product price must be positive.", nameof(product));
        }
        if (product.QuantityInStock < 0)
        {
            logger.LogWarning("Product quantity in stock cannot be negative.");
            throw new ArgumentException("Product quantity in stock cannot be negative.", nameof(product));
        }
        try
        {
            context.Products.Add(product);
            await context.SaveChangesAsync();
            logger.LogInformation("Product created successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating product.");
            throw;
        }
    }

    public async Task DeleteProductAsync(int id)
    {
        if (id <= 0)
        {
            logger.LogWarning("Invalid product ID.");
            throw new ArgumentException("Invalid product ID.");
        }

        if (!await context.Products.AnyAsync(p => p.Id == id))
        {
            logger.LogWarning("Product not found.");
            throw new InvalidOperationException("Product not found.");
        }

        if (await context.Sales.AnyAsync(s => s.ProductId == id))
        {
            logger.LogWarning("Cannot delete product with existing sales.");
            throw new InvalidOperationException("Cannot delete product with existing sales.");
        }
        try
        {
            var product = await context.Products.FindAsync(id);
            if (product == null)
            {
                logger.LogWarning("Product not found.");
                throw new InvalidOperationException("Product not found.");
            }

            context.Products.Remove(product);
            await context.SaveChangesAsync();
            logger.LogInformation("Product deleted successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting product.");
            throw;
        }
    }

    public async Task<GetDashboardStatistics> GetDashboardStatisticsAsync()
    {
        try
        {
            var totalProducts = await context.Products.CountAsync();
            var totalCategories = await context.Categories.CountAsync();
            var totalSuppliers = await context.Suppliers.CountAsync();
            var totalSales = await context.Sales.CountAsync();

            var dashboardStatistics = new GetDashboardStatistics
            {
                TotalProducts = totalProducts,
                TotalRevenue = await context.Sales.SumAsync(s => s.QuantitySold * s.Product.Price),
                TotalSales = totalSales
            };

            logger.LogInformation("Dashboard statistics retrieved successfully.");
            return dashboardStatistics;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving dashboard statistics.");
            throw;
        }
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        if (id <= 0)
        {
            logger.LogWarning("Invalid product ID.");
            throw new ArgumentException("Invalid product ID.", nameof(id));
        }
        if (!await context.Products.AnyAsync(p => p.Id == id))
        {
            logger.LogWarning("Product not found.");
            throw new InvalidOperationException("Product not found.");
        }
        try
        {
            var product = await context.Products.FindAsync(id);
            logger.LogInformation("Product retrieved successfully.");
            return product;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving product.");
            throw;
        }
    }

    public async Task<List<Product>> GetProductsAsync()
    {
        try
        {
            var products = await context.Products.ToListAsync();
            logger.LogInformation("Products retrieved successfully.");
            return products;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving products.");
            throw;
        }
    }

    public async Task<GetProductsDatailsById?> GetProductsDatailsByIdAsync(int id)
    {
        if (id <= 0)
        {
            logger.LogWarning("Invalid product ID.");
            throw new ArgumentException("Invalid product ID.", nameof(id));
        }

        if (!await context.Products.AnyAsync(p => p.Id == id))
        {
            logger.LogWarning("Product not found.");
            throw new InvalidOperationException("Product not found.");
        }
        try
        {
            var productDetails = await context.Products
                .Where(p => p.Id == id)
                .Select(p => new GetProductsDatailsById
                {
                    ProductId = p.Id,
                    ProductName = p.Name,
                    Price = p.Price,
                    QuantityInStock = p.QuantityInStock,
                    Category = p.Category!.Name,
                    Supplier = p.Supplier!.Name
                })
                .FirstOrDefaultAsync();

            logger.LogInformation("Product details retrieved successfully.");
            return await Task.FromResult(productDetails).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving product details.");
            throw;
        }
    }

    public async Task<List<GetProductsLowstock>> GetProductsLowstockAsync()
    {
        try
        {
            var lowStockProducts = await context.Products
                .Where(p => p.QuantityInStock < 10)
                .Select(p => new GetProductsLowstock
                {
                    ProductId = p.Id,
                    ProductName = p.Name,
                    QuantityInStock = p.QuantityInStock
                })
                .ToListAsync();

            logger.LogInformation("Low stock products retrieved successfully.");
            return lowStockProducts;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving low stock products.");
            throw;
        }
    }

    public async Task<List<GetProductsStatistics>> GetProductsStatisticsAsync()
    {
        try
        {
            var productStatistics = await context.Products
                .Select(p => new GetProductsStatistics
                {
                    TotalProducts = context.Products.Count(),
                    AveragePrice = context.Sales.Where(s => s.ProductId == p.Id).Average(s => s.QuantitySold * p.Price),
                    TotalSold = context.Sales.Where(s => s.ProductId == p.Id).Sum(s => s.QuantitySold)
                })
                .ToListAsync();

            logger.LogInformation("Product statistics retrieved successfully.");
            return productStatistics;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving product statistics.");
            throw;
        }
    }

    public async Task UpdateProductAsync(int id, Product product)
    {
        if (id <= 0)
        {
            logger.LogWarning("Invalid product ID.");
            throw new ArgumentException("Invalid product ID.", nameof(id));
        }
        if (product == null)
        {
            logger.LogWarning("Product cannot be null.");
            throw new ArgumentNullException(nameof(product), "Product cannot be null.");
        }
        if (!await context.Products.AnyAsync(p => p.Id == id))
        {
            logger.LogWarning("Product not found.");
            throw new InvalidOperationException("Product not found.");
        }
        try
        {
            var existingProduct = await context.Products.FindAsync(id);
            if (existingProduct == null)
            {
                logger.LogWarning("Product not found.");
                throw new InvalidOperationException("Product not found.");
            }
            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.QuantityInStock = product.QuantityInStock;
            existingProduct.CategoryId = product.CategoryId;
            existingProduct.SupplierId = product.SupplierId;

            await context.SaveChangesAsync();
            logger.LogInformation("Product updated successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating product.");
            throw;
        }
    }
}
