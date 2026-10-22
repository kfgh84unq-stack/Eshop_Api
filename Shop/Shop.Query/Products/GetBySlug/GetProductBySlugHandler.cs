using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.Products.DTOs;

namespace Shop.Query.Products.GetBySlug
{
    public class GetProductBySlugHandler : IQueryHandler<GetProductBySlug, ProductDto?>
    {
        private readonly ShopContext _shopContext;

        public GetProductBySlugHandler(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }
        public async Task<ProductDto?> Handle(GetProductBySlug request, CancellationToken cancellationToken)
        {
            var product = await _shopContext.Products.FirstOrDefaultAsync(p => p.Slug == request.Slug, cancellationToken);

            if (product == null)
                return null;

            var model = product.Map();
            if (model == null)
                return null;

            await model.SetCategories(_shopContext);
            return model;
        }
    }
}
