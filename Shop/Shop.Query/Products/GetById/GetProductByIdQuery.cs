using Common.Query;
using Shop.Query.Products.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Products.GetById
{
    public record GetProductByIdQuery(long Id) : IQuery<ProductDto?>;
}
