using Shop.Domain.SellerAgg;
using Shop.Infrastructur._Utilities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Shop.Infrastructur.Persistent.Dapper;
using Dapper;

namespace Shop.Infrastructur.Persistent.EF.SellerAgg
{
    internal class SellerRepository : BaseRepository<Seller>, ISellerRepository
    {
        private DapperContext _dapperContext;
        public SellerRepository(ShopContext context, DapperContext dapperContext) : base(context)
        {
            _dapperContext = dapperContext;
        }

        //public async Task<InventoryResult?> GetInventoryById(long id)
        //{
        //    return await Context.Inventories.Where(r => r.Id == id)
        //   .Select(i => new InventoryResult()
        //   {
        //       Count = i.Count,
        //       Id = i.Id,
        //       Price = i.Price,
        //       ProductId = i.ProductId,
        //       SellerId = i.SellerId
        //   }).FirstOrDefaultAsync();
        //}

        public async Task<InventoryResult?> GetInventoryById(long id)
        {
            using var connection = _dapperContext.CreateConnection();
            var sql = $"SELECT * from {_dapperContext.Inventories} where InventoryId=@id";
            return await connection.QueryFirstOrDefaultAsync<InventoryResult>
                (sql, new { InventoryId = id });
        }
    }
}
