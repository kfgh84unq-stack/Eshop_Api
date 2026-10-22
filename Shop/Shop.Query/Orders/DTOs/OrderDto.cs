using Common.Query;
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
