using System;
using Domain.Dtos;
using Domain.Entities;

namespace Infrastructure.Interface;

public interface IProductService
{
    Task<List<Product>> GetProductsAsync();
    Task<Product?> GetProductByIdAsync(int id);
    Task CreateProductAsync(Product product);
    Task UpdateProductAsync(int id, Product product);
    Task DeleteProductAsync(int id);
    Task<List<GetProductsStatistics>> GetProductsStatisticsAsync();
    Task<GetProductsDatailsById?> GetProductsDatailsByIdAsync(int id);
    Task<List<GetProductsLowstock>> GetProductsLowstockAsync();
    Task<GetDashboardStatistics> GetDashboardStatisticsAsync();
}
