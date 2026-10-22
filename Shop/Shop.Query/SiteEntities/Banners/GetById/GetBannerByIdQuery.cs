using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.SiteEntities.Banners.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.SiteEntities.Banners.GetById
{
    public class GetBannerByIdQuery : IQuery<BannerDto?>
    {
        public GetBannerByIdQuery(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }
    public class GetBannerByIdQueryHandler : IQueryHandler<GetBannerByIdQuery, BannerDto?>
    {
        private readonly ShopContext _shopContext;

        public GetBannerByIdQueryHandler(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }

        public async Task<BannerDto?> Handle(GetBannerByIdQuery request, CancellationToken cancellationToken)
        {
           var banner = await _shopContext.Banners.FirstOrDefaultAsync(d => d.Id == request.Id,cancellationToken);
            if (banner == null)
                return null;

            var model = new BannerDto()
            {
                Id = banner.Id,
                CreationDate = banner.CreationDate,
                ImageName = banner.ImageName,
                Link = banner.Link,
                Position = banner.Position,
            };
            return model;
        }
    }
}
