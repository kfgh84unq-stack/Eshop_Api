using Shop.Query.Categories.DTOs;
using Shop.Domain.CategoryAgg;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Categories;

internal static class CategoryMapper
{
    public static CategoryDto Map(this Category? category)
    {
        if (category == null)
            return null;

        return new CategoryDto()
        {
            Title = category.Title,
            SeoData = category.SeoData,
            Slug = category.Slug,
            Id = category.Id,
            CreationDate = category.CreationDate,
            Childs = category.Childs.MapChildern()
        };
    }

    public static List<CategoryDto> Map(this List<Category> categories)
    {
        var model = new List<CategoryDto>();
        categories.ForEach(c =>
        {
            model.Add(new CategoryDto()
            {
                Id = c.Id,
                CreationDate = c.CreationDate,
                Title = c.Title,
                SeoData = c.SeoData,
                Slug = c.Slug,
                Childs = c.Childs.MapChildern(),
            });
        });

        return model;
    }
    public static List<ChildCategoryDto> MapChildern(this List<Category> categories)
    {
        var model = new List<ChildCategoryDto>();
        categories.ForEach(c =>
        {
            model.Add(new ChildCategoryDto()
            {
                Id = c.Id,
                CreationDate = c.CreationDate,
                Title = c.Title,
                SeoData = c.SeoData,
                Slug = c.Slug,
                ParentId = (long)c.ParentId,
                Childs = c.Childs.MapSecondaryChildern()
            });
        });

        return model;
    }

    private static List<SecondaryChildCategoryDto> MapSecondaryChildern(this List<Category> categories)
    {
        var model = new List<SecondaryChildCategoryDto>();
        categories.ForEach(c =>
        {
            model.Add(new SecondaryChildCategoryDto()
            {
                Id = c.Id,
                CreationDate = c.CreationDate,
                Title = c.Title,
                SeoData = c.SeoData,
                Slug = c.Slug,
                ParentId = (long)c.ParentId,

            });
        });

        return model;
    }
}

