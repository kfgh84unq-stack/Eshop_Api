using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.Sellers.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Sellers.GetById
{
    public class GetSellerByIdQuery : IQuery <SellerDto?>
    {
        public long Id { get; set; }

        public GetSellerByIdQuery(long id)
        {
            Id = id;
        }
    }
    public class GetSellerByIdQueryHandler : IQueryHandler<GetSellerByIdQuery, SellerDto?>
    {
        private readonly ShopContext _context;
            
        public GetSellerByIdQueryHandler(ShopContext context)
        {
            _context = context;
        }

        public async Task<SellerDto?> Handle(GetSellerByIdQuery request, CancellationToken cancellationToken)
        {
           var seller = await _context.Sellers.FirstOrDefaultAsync(d => d.Id == request.Id,cancellationToken);

            return seller.Map();
        }
    }
}
