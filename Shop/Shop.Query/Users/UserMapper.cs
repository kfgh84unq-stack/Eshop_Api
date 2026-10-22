using Shop.Domain.UserAgg;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.Users.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Users;

public static class UserMapper
{
    public static UserDto Map(this User user)
    {
        return new UserDto()
        {
            Id = user.Id,
            CreationDate = user.CreationDate,
            Name = user.Name,
            Family = user.Family,
            Email = user.Email,
            Password = user.Password,
            PhoneNumber = user.PhoneNumber,
            AvatarName = user.Avatar,
            Gender = user.Gender,
            Roles = user.Roles.Select(d => new UserRoleDto()
            {
                RoleId = d.Id
            }).ToList(),
        };
    }
    public static async Task<UserDto> SetRoleTitle(this UserDto userDto, ShopContext _context)
    {
        var roleIds = userDto.Roles.Select(d => d.RoleId);
        var result = _context.Roles.Where(d => roleIds.Contains(d.Id)).ToList();
        var roles = new List<UserRoleDto>();
        foreach (var role in result) 
        {
            roles.Add(new UserRoleDto()
            {
                RoleId = role.Id,
                RoleTitle = role.Title
            });
        }
        userDto.Roles = roles;

        return userDto;
    }
    public static UserFilterData MapFilter(this User user)
    {
        return new UserFilterData()
        {
            Id = user.Id,
            CreationDate = user.CreationDate,
            Name = user.Name,
            Family = user.Family,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            AvatarName = user.Avatar,
            Gender = user.Gender
        };
    }
   
}
