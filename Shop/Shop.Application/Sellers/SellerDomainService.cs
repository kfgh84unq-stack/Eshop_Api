using Shop.Domain.SellerAgg;
using Shop.Domain.SellerAgg.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Application.Sellers
{
    public class SellerDomainService : ISellerDomainService
    {
        public bool CheckOutInfo(Seller seller)
        {
            throw new NotImplementedException();
        }

        public bool IsNationalCodeExistInDataBase(string nationalCode)
        {
            throw new NotImplementedException();
        }
    }
}
