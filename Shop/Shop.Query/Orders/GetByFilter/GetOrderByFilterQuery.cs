using Common.Query;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.Comments;
using Shop.Query.Comments.DTOs;
using Shop.Query.Orders.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Orders.GetByFilter;

public class GetOrderByFilterQuery : QueryFilter<OrderFilterResult, OrderFilterParams>
{
    public GetOrderByFilterQuery(OrderFilterParams filterParams) : base(filterParams)
    {
    }
}
internal class GetOrderByFilterQueryHandler : IQueryHandler<GetOrderByFilterQuery, OrderFilterResult>
{
    private readonly ShopContext _context;

    public GetOrderByFilterQueryHandler(ShopContext context)
    {
        _context = context;
    }

    public async Task<OrderFilterResult> Handle(GetOrderByFilterQuery request, CancellationToken cancellationToken)
    {
        var @params = request.FilterParams;

        var result = _context.Orders.OrderByDescending(d => d.CreationDate).AsQueryable();

        if (@params.Status != null)
            result = result.Where(r => r.Status == @params.Status);

        if (@params.UserId != null)
            result = result.Where(r => r.UserId == @params.UserId);

        if (@params.StartDate != null)
            result = result.Where(r => r.CreationDate >= @params.StartDate.Value.Date);

        if (@params.EndDate != null)
            result = result.Where(r => r.CreationDate <= @params.EndDate.Value.Date);

        var skip = (@params.PageId - 1) * @params.take;

        var model = new OrderFilterResult()
        {
            Data = await result.Skip(skip).Take(@params.take)
                  .Select(order => order.MapFilterData(_context))
                  .ToListAsync(),
            FilterParams = @params
        };

        model.GeneratePaging(result, @params.take, @params.PageId);
        return model;
    }
}