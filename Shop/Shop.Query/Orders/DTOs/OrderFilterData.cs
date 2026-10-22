using Common.Query;
using Shop.Domain.OrderAgg;

namespace Shop.Query.Orders.DTOs;

public class OrderFilterData : BaseDto
{
    public long UserId { get; set; }
    public OrderStatus Status { get; set; }
    public string? City { get;  set; }
    public string? Shire { get;  set; }
    public int TotalItemCount { get; set; }
    public int TotalPrice { get; set; }
    public string? ShippingType {  get; set; }
}
