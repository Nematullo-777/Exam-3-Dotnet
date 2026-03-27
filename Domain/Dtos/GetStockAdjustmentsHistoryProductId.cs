using System;

namespace Domain.Dtos;

public class GetStockAdjustmentsHistoryProductId
{
    public DateTime AdjustmentDate { get; set; }
    public int Amount { get; set; }
    public string Reason { get; set; } = null!;
}
