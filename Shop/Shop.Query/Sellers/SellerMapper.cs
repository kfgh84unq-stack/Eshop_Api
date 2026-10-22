using Shop.Domain.SellerAgg;
using Shop.Query.Sellers.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Sellers
{
    public static class SellerMapper
    {
        public static SellerDto? Map (this Seller seller)
        {
            if (seller == null)
                return null;
            return new SellerDto()
            {
                Id = seller.Id,
                CreationDate = seller.CreationDate,
                LastUpdate = seller.LastUpdate,
                NationalCode = seller.NationalCode,
                ShopName = seller.ShopName,
                UserId = seller.UserId,
            };
        }
        public static SellerDto MapForFilter(this Seller seller)
        {
         
            return new SellerDto()
            {
                Id = seller.Id,
                CreationDate = seller.CreationDate,
                LastUpdate = seller.LastUpdate,
                NationalCode = seller.NationalCode,
                ShopName = seller.ShopName,
                UserId = seller.UserId,
            };
        }
    }
}
