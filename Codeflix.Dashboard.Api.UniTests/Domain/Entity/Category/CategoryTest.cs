

using DomainEntity = Codeflix.Dashboard.Api.Domain.Entity;

namespace Codeflix.Dashboard.Api.UniTests.Domain.Entity.Category;

public class CategoryTest
{
    [Fact(DisplayName = nameof(Instantiate))]
    [Trait("Domain", "Category - Aggregate")]
    public void Instantiate() 
    {
        //arrange
        var validaData = new
        {
            Name = "Name Category",
            Description = "Description Category"
        };

        var dataTimeBefore = DateTime.Now;

        //act
        var category = new DomainEntity.Category(validaData.Name, validaData.Description);

        var dataTimeAfter = DateTime.Now;

        //assert
        Assert.NotNull(category);
        Assert.Equal(validaData.Name, category.Name);
        Assert.Equal(validaData.Description, category.Description);
        Assert.NotEqual(default(Guid), category.Id);
        Assert.NotEqual(default(DateTime), category.CreatedAt);
        Assert.True(category.CreatedAt > dataTimeBefore);
        Assert.True(category.CreatedAt < dataTimeAfter);
        Assert.True(category.IsActive);
    }
}
