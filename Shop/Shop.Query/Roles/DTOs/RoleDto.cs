using Common.Query;
using Shop.Domain.RoleAgg;
using Shop.Domain.RoleAgg.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Roles.DTOs
{
    public class RoleDto : BaseDto
    {
        public string Title { get;  set; }
        public List<Permission> Permissions { get;  set; }
    }
}
