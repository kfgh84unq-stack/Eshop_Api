using Common.Query.Filter;
using MediatR;

namespace Common.Query;

public interface IQuery<TResponse>: IRequest<TResponse> where TResponse : class
{

}

public class QueryFilter<TResponse, TParams> : IQuery<TResponse> 
    where TResponse : BaseFilter
    where TParams : BaseFilterParams
{
    public QueryFilter(TParams filterParams)
    {
        FilterParams = filterParams;
    }

    public TParams FilterParams { get; set; }
}
