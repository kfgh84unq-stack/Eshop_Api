using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.Categories.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Categories.GetById;

public record GetCategoryByIdQuery(long CategoryId) : IQuery<CategoryDto>;
internal class GetCategoryByIdQueryHandler : IQueryHandler<GetCategoryByIdQuery, CategoryDto>
{
    private readonly ShopContext _shopContext;

    public GetCategoryByIdQueryHandler(ShopContext shopContext)
    {
        _shopContext = shopContext;
    }

    public async Task<CategoryDto> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var model = await _shopContext.Categories.
            Include(d => d.Childs)
            .ThenInclude(d => d.Childs)
            .FirstOrDefaultAsync(f => f.Id == request.CategoryId
        ,cancellationToken);

        return model.Map();
    }
}

