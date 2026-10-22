using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.RoleAgg;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.Roles.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Roles.GetList
{
    public class GetListRoleQuery : IQuery <List<RoleDto>>
    {
    }
    public class GetListRoleQueryHandler : IQueryHandler<GetListRoleQuery, List<RoleDto>>
    {
        private readonly ShopContext _shopContext;

        public GetListRoleQueryHandler(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }
        public async Task<List<RoleDto>> Handle(GetListRoleQuery request, CancellationToken cancellationToken)
        {
            return await _shopContext.Roles.Select(role => new RoleDto()
            {
                Title = role.Title,
                CreationDate = role.CreationDate,
                Id = role.Id,
                Permissions = role.RolePermissions.Select(s => s.Permission).ToList()
            }).ToListAsync(cancellationToken);
        }
    }
}
