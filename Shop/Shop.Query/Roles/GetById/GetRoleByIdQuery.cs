using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.Roles.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Roles.GetById;

public class GetRoleByIdQuery : IQuery <RoleDto?>
{
    public long Id { get; set; }

    public GetRoleByIdQuery(long id)
    {
        Id = id;
    }
}
public class GetRoleByIdQueryHandler : IQueryHandler<GetRoleByIdQuery, RoleDto?>
{
    private readonly ShopContext _shopContext;

    public GetRoleByIdQueryHandler(ShopContext shopContext)
    {
        _shopContext = shopContext;
    }

    public async Task<RoleDto?> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var role = await _shopContext.Roles.FirstOrDefaultAsync(r => r.Id == request.Id,cancellationToken);
        if (role == null)
            return null;
        var model = new RoleDto()
        {
            Title = role.Title,
            CreationDate = role.CreationDate,
            Id = role.Id,
            Permissions = role.RolePermissions.Select(s => s.Permission).ToList( )
        };
        return model;
    }
}
