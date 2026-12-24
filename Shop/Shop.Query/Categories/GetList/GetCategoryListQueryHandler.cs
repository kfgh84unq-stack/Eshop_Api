using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.Categories.DTOs;

namespace Shop.Query.Categories.GetList
{
    public class GetCategoryListQueryHandler : IQueryHandler<GetCategoryListQuery, List<CategoryDto>>
    {
        private readonly ShopContext _shopContext;

        public GetCategoryListQueryHandler(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }
        public async Task<List<CategoryDto>> Handle(GetCategoryListQuery request, CancellationToken cancellationToken)
        {
            var model = await _shopContext.Categories
                .Where(d => d.ParentId == null)
                .OrderByDescending(d => d.Id)
                .Include(d => d.Childs)
                .ThenInclude(d => d.Childs)
                .ToListAsync(cancellationToken);
            return  model.Map();
        }
    }
}
