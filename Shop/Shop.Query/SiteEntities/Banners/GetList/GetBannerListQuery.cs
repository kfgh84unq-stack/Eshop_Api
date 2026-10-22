using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.SiteEntities;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.SiteEntities.Banners.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.SiteEntities.Banners.GetList
{
    public class GetBannerListQuery : IQuery<List<BannerDto>>
    {
    }
    public class GetBannerListQueryHandler : IQueryHandler<GetBannerListQuery, List<BannerDto>>
    {
        private readonly ShopContext _context;

        public GetBannerListQueryHandler(ShopContext context)
        {
            _context = context;
        }

        public async Task<List<BannerDto>> Handle(GetBannerListQuery request, CancellationToken cancellationToken)
        {
           return await _context.Banners.Select(banner => new BannerDto()
           {
               Id = banner.Id,
               CreationDate = banner.CreationDate,
               ImageName = banner.ImageName,
               Link = banner.Link,
               Position = banner.Position,
           }).ToListAsync(cancellationToken);
        }
    }
}
