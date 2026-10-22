using Microsoft.EntityFrameworkCore;
using Shop.Domain.ProductAgg;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.Products.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Products;

public static class ProductMapper
{
    public static ProductDto? Map(this Product product)
    {
        if (product == null) 
            return null;
        return new ProductDto()
        {
            CreationDate = product.CreationDate,
            Id = product.Id,
            Description = product.Description,
            ImageName = product.ImageName,
            SeoData = product.SeoData,
            Slug = product.Slug,
            Title = product.Title,
            Images = product.Images.Select(img => new ProductImageDto()
            {
                Id = img.Id,
                CreationDate = img.CreationDate,
                ImageName = img.ImageName,
                ProductId = img.ProductId,
                Sequence = img.Sequence,

            }).ToList(),
            Specifications = product.Specifications.Select(spec => new ProductSpecificationDto()
            {
                Key = spec.Key,
                Value = spec.Value,

            }).ToList(),
            Category = new ProductCategoryDto()
            {
                Id = product.CategoryId
            },
            SubCategory = new ProductCategoryDto()
            {
                Id = product.SubCategoryId
            },
            SecondarySubCategory = product.SecondarySubCategoryId != null ? new ProductCategoryDto()
            {
                Id =(long) product.SecondarySubCategoryId
            } : null
        };
    }

    public static ProductFilterData MapData(this Product product)
    {
        return new ProductFilterData()
        {
            Id = product.Id,
            CreationDate = product.CreationDate,
            ImageName = product.ImageName,
            Slug = product.Slug,
            Title = product.Title
        };
    }
    public static async Task SetCategories (this ProductDto product ,ShopContext shopContext)
    {
        var categories = await shopContext.Categories.
            Where(r => r.Id == product.Category.Id || r.Id == product.SubCategory.Id)
            .Select(c => new ProductCategoryDto()
            {
                Id = c.Id,
                CreationDate = c.CreationDate,
                ParentId = c.ParentId,
                SeoData = product.SeoData,
                Slug = product.Slug,
                Title = product.Title
            }).ToListAsync();

       
        if (product.SecondarySubCategory != null)
        {
            var secondarySubCategory = await shopContext.Categories.
               Where(c => c.Id == product.SecondarySubCategory.Id)
               .Select(c => new ProductCategoryDto()
               {
                   Id = c.Id,
                   CreationDate = c.CreationDate,
                   ParentId = c.ParentId,
                   SeoData = product.SeoData,
                   Slug = product.Slug,
                   Title = product.Title
               }).FirstOrDefaultAsync();

            if (secondarySubCategory != null)
                product.Category = secondarySubCategory;

        }

       
            product.Category = categories.First(r => r.Id == product.Category.Id);

            product.SubCategory = categories.First(r => r.Id == product.SubCategory.Id);

    }
}
