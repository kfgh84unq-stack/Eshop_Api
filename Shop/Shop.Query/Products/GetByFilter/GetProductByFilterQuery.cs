using Common.Query;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Shop.Query.Products.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Products.GetByFilter
{
    public class GetProductByFilterQuery : QueryFilter<ProductFilterResult, ProductFilterParams>
    {
        public GetProductByFilterQuery(ProductFilterParams filterParams) : base(filterParams)
        {
        }
    }
}
