using RestSharp;
using Toolshop.Core.Api.Models.Brands;

namespace Toolshop.Core.Clients;

public class BrandsClient
{
    private readonly RestClient _client;

    public BrandsClient(RestClient client)
    {
        _client = client;
    }

    public Task<RestResponse<IReadOnlyCollection<Brand>>> GetBrandsAsync(CancellationToken ct = default)
    {
        var request = new RestRequest("/brands");

        return _client.ExecuteAsync<IReadOnlyCollection<Brand>>(request, ct);
    }

    public Task<RestResponse<Brand>> GetBrandByIdAsync(string id, CancellationToken ct = default)
    {
        var request = new RestRequest("/brands/{id}")
            .AddUrlSegment("id", id);

        return _client.ExecuteAsync<Brand>(request, ct);
    }

    public Task<RestResponse<IReadOnlyCollection<Brand>>> SearchBrandsByNameAsync(string query,
        CancellationToken ct = default)
    {
        var request = new RestRequest("/brands/search").AddQueryParameter("q", query);

        return _client.ExecuteAsync<IReadOnlyCollection<Brand>>(request, ct);
    }
}