using Common.Query;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.Products.DTOs;

namespace Shop.Query.Products.GetByFilter
{
    internal class GetProductByFilterQueryHandler : IQueryHandler<GetProductByFilterQuery, ProductFilterResult>
    {
        private readonly ShopContext _shopContext;

        public GetProductByFilterQueryHandler(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }
        public async Task<ProductFilterResult> Handle(GetProductByFilterQuery request, CancellationToken cancellationToken)
        {
            var result = _shopContext.Products.OrderByDescending(d => d.Id).AsQueryable();
            var @params = request.FilterParams;

            if (string.IsNullOrWhiteSpace(@params.Slug))
                result = result.Where(r => r.Slug == @params.Slug);

            if (string.IsNullOrWhiteSpace(@params.Title))
                result = result.Where(r => r.Title.Contains(@params.Title));

            if (@params.Id != null)
                result = result.Where(r => r.Id == @params.Id);

            var skip = (@params.PageId - 1) * @params.take;
            var productResult = new ProductFilterResult()
            {
                FilterParams = @params,
                Data = result.Skip(skip).Take(@params.take).Select(d => d.MapData()).ToList()
            };
            productResult.GeneratePaging(result, @params.take, @params.PageId);
            return productResult;
        }
    }
}
