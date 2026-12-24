using Shop.Domain.CategoryAgg;
using Shop.Domain.CategoryAgg.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Application.Categories
{
    public class CategoryDomainService : ICategoryDomainService
    {
        private readonly ICategoryRepository _reopsitory;

        public CategoryDomainService(ICategoryRepository reopsitory)
        {
            _reopsitory = reopsitory;
        }

        public bool IsSlugExist(string slug)
        {
           return _reopsitory.Exists(d => d.Slug == slug);
        }
    }
}
