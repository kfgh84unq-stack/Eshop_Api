using Common.Query;
using Shop.Domain.SellerAgg;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Sellers.DTOs;

public class SellerDto : BaseDto
{
    public long UserId { get; set; }
    public string ShopName { get; set; }
    public string NationalCode { get; set; }
    public DateTime? LastUpdate { get; set; }
}
