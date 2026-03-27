using System;
using Domain.Dtos;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Service;

public class SupplierService(AppDbContext _context, ILogger<SupplierService> _logger) : ISupplierService
{
    private readonly AppDbContext context = _context;
    private readonly ILogger<SupplierService> logger = _logger;

    public async Task CreateSupplierAsync(Supplier supplier)
    {
        if (supplier == null)
        {
            logger.LogWarning("Supplier cannot be null.");
            throw new ArgumentNullException(nameof(supplier), "Supplier cannot be null.");
        }
        if (string.IsNullOrWhiteSpace(supplier.Name))
        {
            logger.LogWarning("Supplier name cannot be empty.");
            throw new ArgumentException("Supplier name cannot be empty.", nameof(supplier));
        }
        try
        {
            context.Suppliers.Add(supplier);
            await context.SaveChangesAsync();
            logger.LogInformation("Supplier created successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating supplier.");
            throw;
        }
    }

    public async Task DeleteSupplierAsync(int id)
    {
        if (id <= 0)
        {
            logger.LogWarning("Invalid supplier ID.");
            throw new ArgumentException("Invalid supplier ID.", nameof(id));
        }
        if (!await context.Suppliers.AnyAsync(s => s.Id == id))
        {
            logger.LogWarning("Supplier not found.");
            throw new InvalidOperationException("Supplier not found.");
        }
        try
        {
            var supplier = await context.Suppliers.FindAsync(id);
            if (supplier == null)
            {
                logger.LogWarning("Supplier not found.");
                throw new InvalidOperationException("Supplier not found.");
            }

            context.Suppliers.Remove(supplier);
            await context.SaveChangesAsync();
            logger.LogInformation("Supplier deleted successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting supplier.");
            throw;
        }
    }

    public async Task<Supplier?> GetSupplierByIdAsync(int id)
    {
        if (id <= 0)
        {
            logger.LogWarning("Invalid supplier ID.");
            throw new ArgumentException("Invalid supplier ID.", nameof(id));
        }
        if (!await context.Suppliers.AnyAsync(s => s.Id == id))
        {
            logger.LogWarning("Supplier not found.");
            throw new InvalidOperationException("Supplier not found.");
        }
        try
        {
            var supplier = await context.Suppliers.FindAsync(id);
            logger.LogInformation("Supplier retrieved successfully.");
            return supplier;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving supplier.");
            throw;
        }
    }

    public async Task<List<Supplier>> GetSuppliersAsync()
    {
        try
        {
            var suppliers = await context.Suppliers.ToListAsync();
            logger.LogInformation("Suppliers retrieved successfully.");
            return suppliers;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving suppliers.");
            throw;
        }
    }

    public async Task<List<GetSupplierWithProducts>> GetSuppliersWithProductsAsync()
    {
        try
        {
            var suppliers = await context.Suppliers
                .Select(s => new GetSupplierWithProducts
                {
                    SupplierId = s.Id,
                    SupplierName = s.Name,
                    Products = s.Products!.Select(p => new GetProductsDatailsById
                    {
                        ProductName = p.Name
                    }).ToList()
                }).ToListAsync();

            logger.LogInformation("Suppliers with products retrieved successfully.");
            return suppliers;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving suppliers with products.");
            throw;
        }
    }

    public async Task UpdateSupplierAsync(int id, Supplier supplier)
    {
        if (id <= 0)
        {
            logger.LogWarning("Invalid supplier ID.");
            throw new ArgumentException("Invalid supplier ID.", nameof(id));
        }
        if (supplier == null)
        {
            logger.LogWarning("Supplier cannot be null.");
            throw new ArgumentNullException(nameof(supplier), "Supplier cannot be null.");
        }
        if (string.IsNullOrWhiteSpace(supplier.Name))
        {
            logger.LogWarning("Supplier name cannot be empty.");
            throw new ArgumentException("Supplier name cannot be empty.", nameof(supplier));
        }
        if (!await context.Suppliers.AnyAsync(s => s.Id == id))
        {
            logger.LogWarning("Supplier not found.");
            throw new InvalidOperationException("Supplier not found.");
        }
        try
        {
            var existingSupplier = await context.Suppliers.FindAsync(id);
            if (existingSupplier == null)
            {
                logger.LogWarning("Supplier not found.");
                throw new InvalidOperationException("Supplier not found.");
            }

            existingSupplier.Name = supplier.Name;
            existingSupplier.Phone = supplier.Phone;

            await context.SaveChangesAsync();
            logger.LogInformation("Supplier updated successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating supplier.");
            throw;
        }
    }
}
