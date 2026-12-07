namespace MediaWatchlist.Server.Common.Infrastructure;

public interface IEndpoint
{
    void MapEndpoints(IEndpointRouteBuilder app);
}
