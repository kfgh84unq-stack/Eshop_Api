using Common.Query;

namespace Shop.Query.Orders.DTOs;

public class OrderItemDto : BaseDto
{
    public long OrderId { get;  set; }
    public long InventoryId { get;  set; }
    public int Count { get;  set; }
    public int Price { get;  set; }
    public int TotalPrice => Count * Price;
    public string ProductSlug { get; set; }
    public string ProducutTitle { get; set; }
    public string ProductImageName { get; set; }
    public string ShopName {  get; set; }
}
