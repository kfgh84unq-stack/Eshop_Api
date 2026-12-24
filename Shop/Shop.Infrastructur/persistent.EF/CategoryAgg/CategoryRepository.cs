using Microsoft.EntityFrameworkCore;
using Shop.Domain.CategoryAgg;
using Shop.Infrastructur._Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Infrastructur.Persistent.EF.CategoryAgg
{
    internal class CategoryRepository : BaseRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(ShopContext context) : base(context)
        {
        }

        public async Task<bool> Remove(long id)
        {
            var category = await Context.Categories.Include(c => c.Childs).ThenInclude(c => c.Childs)
                .FirstOrDefaultAsync(d => d.Id == id);
            if (category == null)
                return false;

            var product = await Context.Products
                .AnyAsync(d => d.CategoryId == id 
                || d.SubCategoryId == id 
                || d.SecondarySubCategoryId == id);

            if (product) 
                return false;

            if (category.Childs.Any(c => c.Childs.Any()))
            {
                Context.RemoveRange(category.Childs.SelectMany(c => c.Childs));
            }
            Context.RemoveRange(category.Childs);
            Context.RemoveRange(category);
            return true;
        }
    }
}
