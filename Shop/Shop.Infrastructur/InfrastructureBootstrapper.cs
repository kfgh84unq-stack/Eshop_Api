using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shop.Domain.CategoryAgg;
using Shop.Domain.CommentAgg;
using Shop.Domain.OrderAgg.Repository;
using Shop.Domain.ProductAgg.Repository;
using Shop.Domain.RoleAgg.Repository;
using Shop.Domain.SellerAgg;
using Shop.Domain.SiteEntities.Repositories;
using Shop.Domain.UserAgg.Repository;
using Shop.Infrastructur.Persistent.Dapper;
using Shop.Infrastructur.Persistent.EF;
using Shop.Infrastructur.Persistent.EF.CategoryAgg;
using Shop.Infrastructur.Persistent.EF.CommentAgg;
using Shop.Infrastructur.Persistent.EF.OrderAgg;
using Shop.Infrastructur.Persistent.EF.ProductAgg;
using Shop.Infrastructur.Persistent.EF.RoleAgg;
using Shop.Infrastructur.Persistent.EF.SellerAgg;
using Shop.Infrastructur.Persistent.EF.SiteEntities.Repositories;
using Shop.Infrastructur.Persistent.EF.UserAgg;

namespace Shop.Infrastructur
{
    public static class InfrastructureBootstrapper
    {
        public static void Init(this IServiceCollection services, string connectionString)
        {
            services.AddTransient<ICategoryRepository, CategoryRepository>();
            services.AddTransient<IOrdreRepository, OrderRepository>();
            services.AddTransient<IProductRepository, ProductRepository>();
            services.AddTransient<IRoleRepository, RoleRepository>();
            services.AddTransient<ISellerRepository, SellerRepository>();
            services.AddTransient<IBannerRepository, BannerRepository>();
            services.AddTransient<ISliderRepository, SliderRepository>();
            services.AddTransient<IUserRepository, UserRepository>();
            services.AddTransient<ICommentRepository, CommentRepository>();

            services.AddTransient(_ => new DapperContext(connectionString));
            services.AddDbContext<ShopContext>(option =>
            {
                option.UseSqlServer(connectionString);
            });
        }
    }
}
