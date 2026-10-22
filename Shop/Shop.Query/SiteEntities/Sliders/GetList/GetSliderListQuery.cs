using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.SiteEntities;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.SiteEntities.Sliders.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.SiteEntities.Sliders.GetList
{
    public class GetSliderListQuery : IQuery<List<SliderDto>>
    {
    }

    public class GetSliderListQueryHandler : IQueryHandler<GetSliderListQuery, List<SliderDto>>
    {
        private readonly ShopContext _context;

        public GetSliderListQueryHandler(ShopContext context)
        {
            _context = context;
        }
        public async Task<List<SliderDto>> Handle(GetSliderListQuery request, CancellationToken cancellationToken)
        {
            return await _context.Sliders.Select(slider => new SliderDto()
            {
                Id = slider.Id,
                CreationDate = slider.CreationDate,
                ImageName = slider.ImageName,
                Link = slider.Link,
                Title = slider.Title,
            }).ToListAsync(cancellationToken);
        }
    }
}
