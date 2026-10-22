using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.Users.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Users.GetByPhoneNumber
{
    public class GetUserByPhoneNumberQuery : IQuery<UserDto?>
    {
        public string PhoneNumber { get; set; }

        public GetUserByPhoneNumberQuery(string phoneNumber)
        {
            PhoneNumber = phoneNumber;
        }
    }
    public class GetUserByPhoneNumberQueryHandler : IQueryHandler<GetUserByPhoneNumberQuery, UserDto?>
    {
        private readonly ShopContext _context;

        public GetUserByPhoneNumberQueryHandler(ShopContext context)
        {
            _context = context;
        }
        public async Task<UserDto?> Handle(GetUserByPhoneNumberQuery request, CancellationToken cancellationToken)
        {
            var user = await _context.Users.FirstOrDefaultAsync(d => d.PhoneNumber == request.PhoneNumber,cancellationToken);
            if (user == null)
                return null;
            var model = user.Map().SetRoleTitle(_context);
            return await model;
        }
    }
}
