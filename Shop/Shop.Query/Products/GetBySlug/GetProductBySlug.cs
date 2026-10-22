using Common.Query;
using Shop.Query.Products.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Products.GetBySlug
{
    public class GetProductBySlug : IQuery<ProductDto?>
    {
        public string Slug { get;private set; }

        public GetProductBySlug(string slug)
        {
            Slug = slug;
        }
    }
}
