using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.Sellers.DTOs;
using Shop.Query.SiteEntities.Banners.DTOs;
using Shop.Query.SiteEntities.Sliders.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.SiteEntities.Sliders.GetById
{
    public class GetSliderByIdQuery : IQuery<SliderDto?>
    {
        public long Id { get; set; }

        public GetSliderByIdQuery(long id)
        {
            Id = id;
        }
    }
    public class GetSliderByIdQueryHandler : IQueryHandler<GetSliderByIdQuery, SliderDto?>
    {
        private readonly ShopContext _context;

        public GetSliderByIdQueryHandler(ShopContext context)
        {
            _context = context;
        }

        public async Task<SliderDto?> Handle(GetSliderByIdQuery request, CancellationToken cancellationToken )
        {
            var slider = await _context.Sliders.FirstOrDefaultAsync(d => d.Id == request.Id,cancellationToken);
            if (slider==null)
                return null;

            var model = new SliderDto()
            {
                Id = slider.Id,
                CreationDate = slider.CreationDate,
                ImageName = slider.ImageName,
                Link = slider.Link,
                Title = slider.Title,
            };
            return model;
        }
    }
}
