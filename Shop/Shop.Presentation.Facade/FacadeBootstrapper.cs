using Microsoft.Extensions.DependencyInjection;
using Shop.Presentation.Facade.Categories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Presentation.Facade
{
    public static class FacadeBootstrapper
    {
        public static void InitFacadeDependency(this IServiceCollection services)
        {
            services.AddScoped<ICategoryFacade, CategoryFacade>();
        }
    }
}
