using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Shop.Application._Utilities;
using Shop.Application.Categories;
using Shop.Application.Products;
using Shop.Application.Roles.Create;
using Shop.Application.Sellers;
using Shop.Application.Users;
using Shop.Domain.CategoryAgg.Services;
using Shop.Domain.ProductAgg.Services;
using Shop.Domain.SellerAgg.Services;
using Shop.Domain.UserAgg.Services;
using Shop.Infrastructur;
using Shop.Presentation.Facade;
using Shop.Query.Categories.GetById;
using System.Collections;

namespace Shop.Config
{
    public static class ShopBootstrapper
    {
        public static void RegisterShopDependency(this IServiceCollection services, string connectionString)
        {
            InfrastructureBootstrapper.Init(services, connectionString);
            services.InitFacadeDependency();

            services.AddMediatR(c =>
            {
                c.RegisterServicesFromAssembly(typeof(GetCategoryByIdQuery).Assembly);
            });

            services.AddMediatR(c =>
            {
                c.RegisterServicesFromAssembly(typeof(Directories).Assembly);
            });


            services.AddTransient<IProductDomainService, ProductDomainService>();
            services.AddTransient<ICategoryDomainService, CategoryDomainService>();
            services.AddTransient<IUserDomainService, UserDomainService>();
            services.AddTransient<ISellerDomainService, SellerDomainService>();

            services.AddValidatorsFromAssembly(typeof(CreateRoleCommandValidator).Assembly);
        }
    }
}
