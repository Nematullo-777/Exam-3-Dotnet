using System;
using Domain.Dtos;
using Domain.Entities;

namespace Infrastructure.Interface;

public interface ISaleService
{
    Task<List<Sale>> GetSalesAsync();
    Task<Sale?> GetSaleByIdAsync(int id);
    Task CreateSaleAsync(Sale sale);
    Task UpdateSaleAsync(int id, Sale sale);
    Task DeleteSaleAsync(int id);
    Task<List<GetSalesFromDateToDate>> GetSalesFromDateToDateAsync(DateTime startDate, DateTime endDate);
    Task<List<GetReportsDailyrevenue>> GetReportsDailyrevenueAsync(DateTime startDate, DateTime endDate);
    Task<List<GetSalesTopProducts>> GetSalesTopProductsAsync();
    
}
