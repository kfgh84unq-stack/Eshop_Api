using Common.Query;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.SiteEntities.Sliders.DTOs
{
    public class SliderDto : BaseDto
    {
        public string Title { get;  set; }
        public string Link { get;  set; }
        public string ImageName { get;  set; }
    }
}
