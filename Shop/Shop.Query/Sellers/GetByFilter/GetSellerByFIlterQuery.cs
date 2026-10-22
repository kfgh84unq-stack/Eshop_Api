using Common.Query;
using Common.Query.Filter;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.Sellers.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Sellers.GetByFilter
{
    public class GetSellerByFIlterQuery : QueryFilter<SellerFilterResult, SellerFilterParams>
    {
        public GetSellerByFIlterQuery(SellerFilterParams filterParams) : base(filterParams)
        {
        }
    }
    public class GetSellerByFIlterQueryHanlder : IQueryHandler<GetSellerByFIlterQuery, SellerFilterResult>
    {
        private readonly ShopContext _shopContext;

        public GetSellerByFIlterQueryHanlder(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }

        public async Task<SellerFilterResult> Handle(GetSellerByFIlterQuery request, CancellationToken cancellationToken)
        {
            var result = _shopContext.Sellers.OrderByDescending(d => d.Id).AsQueryable();
            var @params = request.FilterParams;

            if (string.IsNullOrWhiteSpace(@params.ShopName) != false)
                result = result.Where(r => r.ShopName.Contains(@params.ShopName));

            if (string.IsNullOrWhiteSpace(@params.NationalCode) != false)
                result = result.Where(r => r.NationalCode.Contains(@params.NationalCode));

            var skip = (@params.PageId - 1) * @params.take;
            var model = new SellerFilterResult()
            {
                Data = await result.Skip(skip).Take(@params.take).Select(d => d.MapForFilter()).ToListAsync(cancellationToken),
                FilterParams = @params,
            };

            model.GeneratePaging(result, @params.take, @params.PageId);
            return model;
        }
    }
}
 