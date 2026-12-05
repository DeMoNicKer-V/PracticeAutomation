using System.Net;
using Toolshop.Core.Api.Constants;
using Toolshop.Core.Api.Extensions;

namespace Toolshop.Tests.Api.Tests.Brands;

public class GetBrandsByIdTests : ApiTestBase
{
    [Test]
    public async Task GetBrand_FromListById_ReturnsBrand()
    {
        //Arrange
        var firstResponse = await Api.Brands.GetBrandsAsync();

        Assert.That(firstResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), firstResponse.Describe());
        Assert.That(firstResponse.Data, Is.Not.Null, firstResponse.ErrorMessage);

        var brandsList = firstResponse.Data!;
        Assert.That(brandsList, Is.Not.Empty);
        var firstBrand = brandsList.First();

        //Act
        var secondResponse = await Api.Brands.GetBrandByIdAsync(firstBrand.Id);

        //Assert
        Assert.That(secondResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK),
            secondResponse.Describe());
        Assert.That(secondResponse.Data, Is.Not.Null, secondResponse.ErrorMessage);

        var brandById = secondResponse.Data!;
        using (Assert.EnterMultipleScope())
        {
            Assert.That(brandById.Id, Is.EqualTo(firstBrand.Id));
            Assert.That(brandById.Name, Is.EqualTo(firstBrand.Name));
            Assert.That(brandById.Slug, Is.EqualTo(firstBrand.Slug));
        }
    }

    [Test]
    public async Task GetBrand_NonExistentId_Returns404Error()
    {
        //Arrange
        var random = TestContext.CurrentContext.Random;
        var nonExistentId = random.GetString(26);

        //Act
        var response = await Api.Brands.GetBrandByIdAsync(nonExistentId);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound), response.Describe());
        Assert.That(response.GetError()?.Message, Is.EqualTo(ErrorsText.ItemNotFound));
    }
}