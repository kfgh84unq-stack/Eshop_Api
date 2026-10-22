using Common.Query.Filter;

namespace Common.Query;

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
