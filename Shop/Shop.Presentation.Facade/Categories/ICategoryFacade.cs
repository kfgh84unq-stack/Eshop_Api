using Common.Application;
using Shop.Application.Categories.AddChild;
using Shop.Application.Categories.Create;
using Shop.Application.Categories.Edit;
using Shop.Application.Categories.Remove;
using Shop.Domain.CategoryAgg;
using Shop.Query.Categories.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Presentation.Facade.Categories
{
    public interface ICategoryFacade
    {
        Task<OperationResult<long>> AddChild(AddChildCategoryCommand command);
        Task<OperationResult> Edit(EditCategoryCommand command);
        Task<OperationResult<long>> Create(CreateCategoryCommand command);
        Task<OperationResult> Remove(RemoveCategoryCommand command);


        Task<CategoryDto> GetCategoryById(long  id);
        Task<List<ChildCategoryDto>> GetCategoriesByParentId(long parentId);
        Task<List<CategoryDto>> GetCategories();
    }
}
