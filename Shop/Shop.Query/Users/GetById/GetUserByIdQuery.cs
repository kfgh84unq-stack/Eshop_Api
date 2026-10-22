using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.Users.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Users.GetById;

public class GetUserByIdQuery : IQuery<UserDto?>
{
    public long UserId { get; set; }

    public GetUserByIdQuery(long userId)
    {
        UserId = userId;
    }
}
public class GetUserByIdQueryHandler : IQueryHandler<GetUserByIdQuery, UserDto?>
{
    private readonly ShopContext _context;

    public GetUserByIdQueryHandler(ShopContext context)
    {
        _context = context;
    }

    public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user= await _context.Users.FirstOrDefaultAsync(d => d.Id == request.UserId,cancellationToken);
        if (user == null)
            return null; 
        var model = user.Map().SetRoleTitle(_context);
        return await model;
    }
}
