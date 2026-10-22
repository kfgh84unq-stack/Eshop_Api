using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.Users.DTOs;

namespace Shop.Query.Users.GetByFilter;

public class GetUserByFilterQueryHandler : IQueryHandler<GetUserByFilterQuery, UserFilterResult>
{
    private readonly ShopContext _context;

    public GetUserByFilterQueryHandler(ShopContext context)
    {
        _context = context;
    }

    public async Task<UserFilterResult> Handle(GetUserByFilterQuery request, CancellationToken cancellationToken)
    {
        var result = _context.Users.OrderByDescending(x => x.Id).AsQueryable();
        var @params = request.FilterParams;

        if (string.IsNullOrEmpty(@params.PhoneNumber)!=false)
            result = result.Where(r => r.PhoneNumber.Contains( @params.PhoneNumber));

        if (string.IsNullOrEmpty(@params.Email) != false)
            result = result.Where(r => r.PhoneNumber.Contains(@params.Email));

        if (@params.Id != null)
            result = result.Where(r => r.Id == @params.Id);

        var skip = (@params.PageId - 1) * @params.take;
        var model = new UserFilterResult()
        {
            Data = await result.Skip(skip).Take(@params.take).Select(d => d.MapFilter()).ToListAsync(cancellationToken),
            FilterParams = @params,
        };
        model.GeneratePaging(result,@params.take,@params.PageId);
        return model;
    }
}
