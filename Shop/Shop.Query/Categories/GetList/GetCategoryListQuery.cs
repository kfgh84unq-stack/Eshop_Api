using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.Categories.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Categories.GetList
{
    internal record GetCategoryListQuery : IQuery<List<CategoryDto>>;

    internal class GetCategoryListQueryHandler : IQueryHandler<GetCategoryListQuery, List<CategoryDto>>
    {
        private readonly ShopContext _shopContext;

        public GetCategoryListQueryHandler(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }
        public async Task<List<CategoryDto>> Handle(GetCategoryListQuery request, CancellationToken cancellationToken)
        {
            var model = await _shopContext.Categories.OrderByDescending(d => d.Id).ToListAsync(cancellationToken);
            return  model.Map();
        }
    }
}
