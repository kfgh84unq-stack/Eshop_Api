using Common.Query;
using Common.Query.Filter;
using Shop.Domain.CommentAgg;
using Shop.Domain.OrderAgg;
using Shop.Domain.OrderAgg.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Orders.DTOs;

public class OrderDto : BaseDto
{
    public long UserId { get;  set; }
    public string UserFullName { get;  set; }
    public OrderStatus Status { get;  set; }
    public OrderDiscount? Discount { get;  set; }
    public List<OrderItemDto> Items { get;  set; }
    public ShippingMethod? ShippingMethod { get;  set; }
    public DateTime? LastUpdat { get;  set; }
    public OrderAddress? Address { get;  set; }
}

public class OrderItemDto : BaseDto
{
    public long OrderId { get;  set; }
    public long InventoryId { get;  set; }
    public int Count { get;  set; }
    public int Price { get;  set; }
    public int TotalPrice => Count * Price;
    public ProductOrderItem ProductOrderItem { get; set; }
    public string ShopName {  get; set; }
}
public class ProductOrderItem
{
    public string Slug { get; set; }
    public string ProducutTitle { get; set; }
    public string ImageName { get; set; }
}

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
public class OrderFilterParams : BaseFilterParams
{
    public long? UserId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public OrderStatus? Status { get; set; }
}
public class OrderFilterResult : BaseFilter<OrderFilterData, OrderFilterParams>
{

}
