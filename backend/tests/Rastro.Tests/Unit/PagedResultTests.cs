using System.Text.Json;
using Rastro.API.Shared.Responses;

namespace Rastro.Tests.Unit;

public sealed class PagedResultTests
{
    [Fact]
    public void PaginationQuery_ShouldNormalizeOutOfRangeValues()
    {
        var query = new PaginationQuery { Pagina = -3, TamanoPagina = 500 };

        Assert.Equal(1, query.NormalizedPage);
        Assert.Equal(100, query.NormalizedPageSize);
        Assert.Equal(0, query.Skip);
    }

    [Fact]
    public void PagedResult_ShouldSerializeWithFrontendContractPropertyNames()
    {
        var paged = PagedResult<string>.Create(["uno", "dos"], total: 10, page: 2, pageSize: 2);
        var json = JsonSerializer.Serialize(paged);

        Assert.Contains("\"items\":", json);
        Assert.Contains("\"total\":10", json);
        Assert.Contains("\"pagina\":2", json);
        Assert.Contains("\"tamanoPagina\":2", json);
    }
}
