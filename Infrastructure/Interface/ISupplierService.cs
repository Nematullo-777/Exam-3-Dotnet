using System;
using Domain.Dtos;
using Domain.Entities;

namespace Infrastructure.Interface;

public interface ISupplierService
{
    Task<List<Supplier>> GetSuppliersAsync();
    Task<Supplier?> GetSupplierByIdAsync(int id);
    Task CreateSupplierAsync(Supplier supplier);
    Task UpdateSupplierAsync(int id, Supplier supplier);
    Task DeleteSupplierAsync(int id);
    Task<List<GetSupplierWithProducts>> GetSuppliersWithProductsAsync();
}
