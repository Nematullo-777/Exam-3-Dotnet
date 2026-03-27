using System;
using Domain.Dtos;
using Domain.Entities;

namespace Infrastructure.Interface;

public interface IStockAdjustmentService
{
    Task<List<StockAdjustment>> GetStockAdjustmentsAsync();
    Task<StockAdjustment?> GetStockAdjustmentByIdAsync(int id);
    Task CreateStockAdjustmentAsync(StockAdjustment stockAdjustment);
    Task UpdateStockAdjustmentAsync(int id, StockAdjustment stockAdjustment);
    Task DeleteStockAdjustmentAsync(int id);
    Task<List<GetStockAdjustmentsHistoryProductId>> GetStockAdjustmentsHistoryProductIdAsync(int productId);
}
