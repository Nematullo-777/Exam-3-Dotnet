using System;
using Domain.Dtos;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Service;

public class SaleService(AppDbContext _context, ILogger<SaleService> _logger) : ISaleService
{
    private readonly AppDbContext context = _context;
    private readonly ILogger<SaleService> logger = _logger;

    public async Task CreateSaleAsync(Sale sale)
    {
        if (sale == null)
        {
            logger.LogWarning("Sale cannot be null.");
            throw new ArgumentNullException(nameof(sale), "Sale cannot be null.");
        }
        if (sale.QuantitySold <= 0)
        {
            logger.LogWarning("Quantity sold must be positive.");
            throw new ArgumentException("Quantity sold must be positive.", nameof(sale));
        }
        if (sale.SaleDate > DateTime.Now)
        {
            logger.LogWarning("Sale date cannot be in the future.");
            throw new ArgumentException("Sale date cannot be in the future.", nameof(sale));
        }
        if (!await context.Products.AnyAsync(p => p.Id == sale.ProductId))
        {
            logger.LogWarning("Product not found.");
            throw new InvalidOperationException("Product not found.");
        }
        try
        {
            context.Sales.Add(sale);
            await context.SaveChangesAsync();
            logger.LogInformation("Sale created successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating sale.");
            throw;
        }
    }

    public async Task DeleteSaleAsync(int id)
    {
        if (id <= 0)
        {
            logger.LogWarning("Invalid sale ID.");
            throw new ArgumentException("Invalid sale ID.", nameof(id));
        }
        if (!await context.Sales.AnyAsync(s => s.Id == id))
        {
            logger.LogWarning("Sale not found.");
            throw new InvalidOperationException("Sale not found.");
        }
        try
        {
            var sale = await context.Sales.FindAsync(id);
            if (sale == null)
            {
                logger.LogWarning("Sale not found.");
                throw new InvalidOperationException("Sale not found.");
            }

            context.Sales.Remove(sale);
            await context.SaveChangesAsync();
            logger.LogInformation("Sale deleted successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting sale.");
            throw;
        }
    }

    public async Task<List<GetReportsDailyrevenue>> GetReportsDailyrevenueAsync(DateTime startDate, DateTime endDate)
    {
        if (startDate > endDate)
        {
            logger.LogWarning("Start date cannot be after end date.");
            throw new ArgumentException("Start date cannot be after end date.");
        }
        try
        {
            var dailyRevenue = await context.Sales
                .Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate)
                .GroupBy(s => s.SaleDate.Date)
                .Select(g => new GetReportsDailyrevenue
                {
                    Date = g.Key,
                    Revenue = g.Sum(s => s.QuantitySold * context.Products.Where(p => p.Id == s.ProductId).Select(p => p.Price).FirstOrDefault())
                })
                .ToListAsync();

            logger.LogInformation("Daily revenue report generated successfully.");
            return dailyRevenue;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error generating daily revenue report.");
            throw;
        }
    }

    public async Task<Sale?> GetSaleByIdAsync(int id)
    {
        if (id <= 0)
        {
            logger.LogWarning("Invalid sale ID.");
            throw new ArgumentException("Invalid sale ID.", nameof(id));
        }
        if (!await context.Sales.AnyAsync(s => s.Id == id))
        {
            logger.LogWarning("Sale not found.");
            throw new InvalidOperationException("Sale not found.");
        }
        try
        {
            var sale = await context.Sales.FindAsync(id);
            logger.LogInformation("Sale retrieved successfully.");
            return sale;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving sale.");
            throw;
        }
    }

    public async Task<List<Sale>> GetSalesAsync()
    {
        try
        {
            var sales = await context.Sales.ToListAsync();
            logger.LogInformation("Sales retrieved successfully.");
            return sales;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving sales.");
            throw;
        }
    }

    public async Task<List<GetSalesFromDateToDate>> GetSalesFromDateToDateAsync(DateTime startDate, DateTime endDate)
    {
        if (startDate > endDate)
        {
            logger.LogWarning("Start date cannot be after end date.");
            throw new ArgumentException("Start date cannot be after end date.");
        }
        try
        {
            var sales = await context.Sales
                .Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate)
                .Select(s => new GetSalesFromDateToDate
                {
                    SaleId = s.Id,
                    ProductName = context.Products.Where(p => p.Id == s.ProductId).Select(p => p.Name).FirstOrDefault(),
                    QuantitySold = s.QuantitySold,
                    SaleDate = s.SaleDate
                })
                .ToListAsync();

            logger.LogInformation("Sales from date to date retrieved successfully.");
            return sales;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving sales from date to date.");
            throw;
        }
    }

    public async Task<List<GetSalesTopProducts>> GetSalesTopProductsAsync()
    {
        try
        {
            var topProducts = await context.Sales
                .GroupBy(s => s.ProductId)
                .Select(g => new GetSalesTopProducts
                {
                    ProductId = g.Key,
                    TotalSold = g.Sum(s => s.QuantitySold)
                })
                .OrderByDescending(t => t.TotalSold)
                .ToListAsync();

            logger.LogInformation("Top products retrieved successfully.");
            return topProducts;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving top products.");
            throw;
        }
    }

    public async Task UpdateSaleAsync(int id, Sale sale)
    {
        if (id <= 0)
        {
            logger.LogWarning("Invalid sale ID.");
            throw new ArgumentException("Invalid sale ID.", nameof(id));
        }
        if (sale == null)
        {
            logger.LogWarning("Sale cannot be null.");
            throw new ArgumentNullException(nameof(sale), "Sale cannot be null.");
        }
        if (!await context.Sales.AnyAsync(s => s.Id == id))
        {
            logger.LogWarning("Sale not found.");
            throw new InvalidOperationException("Sale not found.");
        }
        try
        {
            var existingSale = await context.Sales.FindAsync(id);
            if (existingSale == null)
            {
                logger.LogWarning("Sale not found.");
                throw new InvalidOperationException("Sale not found.");
            }

            existingSale.ProductId = sale.ProductId;
            existingSale.QuantitySold = sale.QuantitySold;
            existingSale.SaleDate = sale.SaleDate;

            await context.SaveChangesAsync();
            logger.LogInformation("Sale updated successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating sale.");
            throw;
        }
    }
}
