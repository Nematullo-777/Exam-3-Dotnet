using System;

namespace Domain.Dtos;

public class GetReportsDailyrevenue
{
    public DateTime Date { get; set; }
    public decimal Revenue { get; set; }
}
