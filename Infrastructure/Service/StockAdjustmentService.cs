using System;
using Domain.Dtos;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Service;

public class StockAdjustmentService(AppDbContext _context, ILogger<StockAdjustmentService> _logger) : IStockAdjustmentService
{
    private readonly AppDbContext context = _context;
    private readonly ILogger<StockAdjustmentService> logger = _logger;

    public async Task CreateStockAdjustmentAsync(StockAdjustment stockAdjustment)
    {
        if (stockAdjustment == null)
        {
            logger.LogWarning("Stock adjustment cannot be null.");
            throw new ArgumentNullException(nameof(stockAdjustment), "Stock adjustment cannot be null.");
        }
        if (stockAdjustment.AdjustmentAmount == 0)
        {
            logger.LogWarning("Adjustment amount cannot be zero.");
            throw new ArgumentException("Adjustment amount cannot be zero.", nameof(stockAdjustment));
        }
        try
        {
            context.StockAdjustments.Add(stockAdjustment);
            await context.SaveChangesAsync();
            logger.LogInformation("Stock adjustment created successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating stock adjustment.");
            throw;
        }
    }

    public async Task DeleteStockAdjustmentAsync(int id)
    {
        if (id <= 0)
        {
            logger.LogWarning("Invalid stock adjustment ID.");
            throw new ArgumentException("Invalid stock adjustment ID.", nameof(id));
        }
        if (!await context.StockAdjustments.AnyAsync(sa => sa.Id == id))    
        {
            logger.LogWarning("Stock adjustment not found.");
            throw new InvalidOperationException("Stock adjustment not found.");
        }
        try
        {
            var stockAdjustment = await context.StockAdjustments.FindAsync(id);
            if (stockAdjustment == null)
            {
                logger.LogWarning("Stock adjustment not found.");
                throw new InvalidOperationException("Stock adjustment not found.");
            }

            context.StockAdjustments.Remove(stockAdjustment);
            await context.SaveChangesAsync();
            logger.LogInformation("Stock adjustment deleted successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting stock adjustment.");
            throw;
        }
    }

    public async Task<StockAdjustment?> GetStockAdjustmentByIdAsync(int id)
    {
        if (id <= 0)
        {
            logger.LogWarning("Invalid stock adjustment ID.");
            throw new ArgumentException("Invalid stock adjustment ID.", nameof(id));
        }
        if (!await context.StockAdjustments.AnyAsync(sa => sa.Id == id))
        {
            logger.LogWarning("Stock adjustment not found.");
            throw new InvalidOperationException("Stock adjustment not found.");
        }
        try
        {
            var stockAdjustment = await context.StockAdjustments.FindAsync(id);
            logger.LogInformation("Stock adjustment retrieved successfully.");
            return stockAdjustment;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving stock adjustment.");
            throw;
        }
    }

    public async Task<List<StockAdjustment>> GetStockAdjustmentsAsync()
    {
        try
        {
            var stockAdjustments = await context.StockAdjustments.ToListAsync();
            logger.LogInformation("Stock adjustments retrieved successfully.");
            return stockAdjustments;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving stock adjustments.");
            throw;
        }
    }

    public async Task<List<GetStockAdjustmentsHistoryProductId>> GetStockAdjustmentsHistoryProductIdAsync(int productId)
    {
        if (productId <= 0)
        {
            logger.LogWarning("Invalid product ID.");
            throw new ArgumentException("Invalid product ID.", nameof(productId));
        }
        if (!await context.Products.AnyAsync(p => p.Id == productId))
        {
            logger.LogWarning("Product not found.");
            throw new InvalidOperationException("Product not found.");
        }
        try
        {
            var stockAdjustments = await context.StockAdjustments
                .Where(sa => sa.ProductId == productId)
                .Select(sa => new GetStockAdjustmentsHistoryProductId
                {
                    Amount = sa.AdjustmentAmount,
                    AdjustmentDate = sa.AdjustmentDate,
                    Reason = sa.Reason
                })
                .ToListAsync();

            logger.LogInformation("Stock adjustments history for product retrieved successfully.");
            return stockAdjustments;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving stock adjustments history for product.");
            throw;
        }
    }

    public async Task UpdateStockAdjustmentAsync(int id, StockAdjustment stockAdjustment)
    {
        if (id <= 0)
        {
            logger.LogWarning("Invalid stock adjustment ID.");
            throw new ArgumentException("Invalid stock adjustment ID.", nameof(id));
        }
        if (stockAdjustment == null)
        {
            logger.LogWarning("Stock adjustment cannot be null.");
            throw new ArgumentNullException(nameof(stockAdjustment), "Stock adjustment cannot be null.");
        }
         if (stockAdjustment.AdjustmentAmount == 0)
        {
            logger.LogWarning("Adjustment amount cannot be zero.");
            throw new ArgumentException("Adjustment amount cannot be zero.", nameof(stockAdjustment));
        }
         if (!await context.StockAdjustments.AnyAsync(sa => sa.Id == id))
        {
            logger.LogWarning("Stock adjustment not found.");
            throw new InvalidOperationException("Stock adjustment not found.");
        }
         if (!await context.Products.AnyAsync(p => p.Id == stockAdjustment.ProductId))
        {
            logger.LogWarning("Product not found.");
            throw new InvalidOperationException("Product not found.");
        }
        try
        {
            var existingStockAdjustment = await context.StockAdjustments.FindAsync(id);
            if (existingStockAdjustment == null)
            {
                logger.LogWarning("Stock adjustment not found.");
                throw new InvalidOperationException("Stock adjustment not found.");
            }

            existingStockAdjustment.ProductId = stockAdjustment.ProductId;
            existingStockAdjustment.AdjustmentAmount = stockAdjustment.AdjustmentAmount;
            existingStockAdjustment.AdjustmentDate = stockAdjustment.AdjustmentDate;
            existingStockAdjustment.Reason = stockAdjustment.Reason;

            await context.SaveChangesAsync();
            logger.LogInformation("Stock adjustment updated successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating stock adjustment.");
            throw;
        }
    }
}
