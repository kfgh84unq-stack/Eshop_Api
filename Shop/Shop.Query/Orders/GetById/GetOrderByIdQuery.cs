using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructur.Persistent.Dapper;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.Orders.DTOs;
using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Orders.GetById
{
    public record GetOrderByIdQuery (long Id): IQuery<OrderDto?>;

    internal class GetOrderByIdQueryHandler : IQueryHandler<GetOrderByIdQuery,OrderDto?>
    {
        private readonly ShopContext _shopContext;
        private readonly DapperContext _dapperContext;

        public GetOrderByIdQueryHandler(ShopContext shopContext, DapperContext dapperContext)
        {
            _shopContext = shopContext;
            _dapperContext = dapperContext;
        }

        public async Task<OrderDto?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var order = await _shopContext.Orders
                .FirstOrDefaultAsync(f => f.Id == request.Id,cancellationToken);
            if (order == null)
                return null;
            var orderDto = order.Map();
            orderDto.UserFullName = await _shopContext.Users
                .Where(u => u.Id == orderDto.UserId)
                .Select(u => $"{u.Name}{u.Family}")
                .FirstAsync(cancellationToken);

            orderDto.Items = await orderDto.GetOrderItem(_dapperContext);
            return orderDto;
        }
    }
}
