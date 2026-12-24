using Common.Application;
using Shop.Domain.CategoryAgg;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Application.Categories.Remove
{
    public record class RemoveCategoryCommand(long categoryId) : IBaseCommand;
    internal class RemoveCategoryCommandHandler : IBaseCommandHandler<RemoveCategoryCommand>
    {
        private readonly ICategoryRepository _categoryRepository;

        public RemoveCategoryCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<OperationResult> Handle(RemoveCategoryCommand request, CancellationToken cancellationToken)
        {
            var result = await _categoryRepository.Remove(request.categoryId);
            if (!result)
                return OperationResult.Error("امکان حذف این مورد وجود ندارد.");
            return OperationResult.Success();
        }
    }
}
