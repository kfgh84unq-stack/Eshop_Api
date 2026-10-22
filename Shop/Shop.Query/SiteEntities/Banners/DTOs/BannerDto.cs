using Common.Query;
using Shop.Domain.SiteEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.SiteEntities.Banners.DTOs
{
    public class BannerDto : BaseDto
    {
        public string Link { get;  set; }
        public string ImageName { get;  set; }
        public BannerPosition Position { get;  set; }
    }
}
