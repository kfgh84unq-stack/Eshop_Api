using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.Categories.DTOs;
using Shop.Query.Categories;
using Shop.Query.Categories.GetByParentId;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Categories.GetByParentId;

public record GetCategoryByParentIdQuery(long parentId) : IQuery<List<ChildCategoryDto>>;


internal class GetCategoryByParentIdQueryHanler : IQueryHandler<GetCategoryByParentIdQuery,
List<ChildCategoryDto>>
{
    private readonly ShopContext _shopContext;

    public GetCategoryByParentIdQueryHanler(ShopContext shopContext)
    {
        _shopContext = shopContext;
    }

    public async Task<List<ChildCategoryDto>> Handle(GetCategoryByParentIdQuery request, CancellationToken cancellationToken)
    {
         var result = await _shopContext.Categories.Where(r => r.ParentId == request.parentId)
            .Include(d => d.Childs)
            .ToListAsync(cancellationToken);

        return result.MapChildern();
    }
}
