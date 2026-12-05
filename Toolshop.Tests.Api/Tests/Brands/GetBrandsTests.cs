using System.Net;
using Toolshop.Core.Api.Extensions;

namespace Toolshop.Tests.Api.Tests.Brands;

public class GetBrandsTests : ApiTestBase
{
    [Test]
    public async Task GetBrands_FirstPage_ReturnsNonEmptList()
    {
        // Act
        var response = await Api.Brands.GetBrandsAsync();

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Describe());
        Assert.That(response.Data, Is.Not.Null, response.ErrorMessage);

        var brands = response.Data!;
        Assert.That(brands, Is.Not.Empty);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(brands.First().Id, Is.Not.Empty);
            Assert.That(brands.First().Name, Is.Not.Empty);
            Assert.That(brands.First().Slug, Is.Not.Empty);
        }
    }
}