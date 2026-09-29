using Dapper;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Shop.Domain.OrderAgg;
using Shop.Infrastructur.Persistent.Dapper;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.Orders.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Orders;

public static class OrderMapper
{
    public static OrderDto? Map( this Order? order)
    {
        if (order == null)
            return null;
        return new OrderDto()
        {
            Id = order.Id,
            CreationDate = order.CreationDate,
            Address = order.Address,
            Discount = order.Discount,
            Items = new(),
            LastUpdat = order.LastUpdat,
            ShippingMethod = order.ShippingMethod,
            Status = order.Status,
            UserId = order.UserId,
            UserFullName = ""
        };
    }
    public static async Task<List<OrderItemDto>> GetOrderItem(this OrderDto orderDto, DapperContext dapperContext)
    {
       using var connection = dapperContext.CreateConnection();

        var sql = @$"SELECT s.ShopName , o.OrderId , o.InventoryID ,o.Coun, o.Price,
                  p.Title as [Product.Title] , p.ImageName as [Product.ImageName] , p.Slug as [Product.Slug]
                  FROM {dapperContext.OrderItems} o 
                  Inner Join {dapperContext.Inventories} i on o.InventoryId = i.id
                  Inner Join {dapperContext.Product} p on i.ProductId = p.id
                  Inner Join {dapperContext.Seller} s on s.SellerId = s.id
                  where o.OrderId =@orderId";

        var result = await connection.QueryAsync<OrderItemDto>(sql, new {orderId = orderDto.Id});

        return result.ToList();
    } 

    public static OrderFilterData MapFilterData(this Order order, ShopContext context)
    {
        var userFullName = context.Users
            .Where(d => d.Id == order.UserId)
            .Select(u => $"{u.Name}{u.Family}")
            .First();
        return new OrderFilterData()
        {
            Id = order.Id,
            CreationDate = order.CreationDate,
            Status = order.Status,
            City = order.Address?.City,
            Shire = order.Address?.Shire,
            ShippingType = order.ShippingMethod?.ShippingType,
            TotalItemCount = order.ItemCount,
            TotalPrice=order.TotalPrice
        };
    }
}
