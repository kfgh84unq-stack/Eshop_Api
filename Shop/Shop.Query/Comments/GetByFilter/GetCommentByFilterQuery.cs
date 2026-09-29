using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.Comments.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Comments.GetByFilter;

public class GetCommentByFilterQuery : QueryFilter<CommentFilterResult, CommentFilterParams>
{
    public GetCommentByFilterQuery(CommentFilterParams filterParams) : base(filterParams)
    {
    }
}
internal class GetCommentByFilterQueryHandler : IQueryHandler<GetCommentByFilterQuery, CommentFilterResult>
{
    private readonly ShopContext _context;

    public GetCommentByFilterQueryHandler(ShopContext context)
    {
        _context = context;
    }

    public async Task<CommentFilterResult> Handle(GetCommentByFilterQuery request, CancellationToken cancellationToken)
    {
        var @params = request.FilterParams;

        var result =  _context.Comments.OrderByDescending(d => d.CreationDate).AsQueryable();

        if (@params.Status != null)
            result = result.Where(r => r.Status == @params.Status);

        if (@params.UserId != null)
           result = result.Where(r => r.UserId == @params.UserId);

        if (@params.StartDate != null)
            result = result.Where(r => r.CreationDate >= @params.StartDate.Value.Date);

        if (@params.EndDate != null)
            result = result.Where(r => r.CreationDate <= @params.EndDate.Value.Date);
        
        var skip = (@params.PageId - 1) * @params.take;

        var model = new CommentFilterResult()
        {
            Data = await result.Skip(skip).Take(@params.take)
            .Select(comment => comment.Map())
            .ToListAsync(cancellationToken),
            FilterParams = @params
        };
        model.GeneratePaging(result, @params.take, @params.PageId);
        return model;
    }
}