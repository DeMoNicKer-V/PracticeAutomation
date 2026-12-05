using System.Net;
using Toolshop.Core.Api.Extensions;

namespace Toolshop.Tests.Api.Tests.Brands;

public class SearchBrandsTests : ApiTestBase
{
    [Test]
    public async Task SearchBrand_ByExistentName_ReturnsMatchingBrands()
    {
        //Arrange
        var firstResponse = await Api.Brands.GetBrandsAsync();
        Assert.That(firstResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), firstResponse.Describe());
        Assert.That(firstResponse.Data, Is.Not.Null, firstResponse.ErrorMessage);

        var brands = firstResponse.Data!;
        Assert.That(brands, Is.Not.Empty);

        var brand = brands.First();

        //Act
        var secondResponse = await Api.Brands.SearchBrandsByNameAsync(brand.Name);

        //Assert
        Assert.That(secondResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), secondResponse.Describe());
        Assert.That(secondResponse.Data, Is.Not.Null, secondResponse.ErrorMessage);

        var brandsByName = secondResponse.Data!;
        Assert.That(brandsByName, Is.Not.Empty);
        Assert.That(brandsByName, Does.Contain(brand));
    }

    [Test]
    public async Task SearchBrands_ByNonExistentName_ReturnsEmptyList()
    {
        //Arrange 
        var random = TestContext.CurrentContext.Random;
        var nonExistentName = random.GetString(15);

        //Act
        var response = await Api.Brands.SearchBrandsByNameAsync(nonExistentName);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Describe());
        Assert.That(response.Data, Is.Not.Null, response.ErrorMessage);

        var brands = response.Data!;
        Assert.That(brands, Is.Empty);
    }
}