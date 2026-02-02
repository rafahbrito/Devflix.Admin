//using FluentAssertions;
//using Moq;
//using UseCase = Devflix.Admin.Application.UseCases.Category.GetCategory;

//namespace Devflix.Admin.UnitTests.Application.Category.GetCategory;

//[Collection(nameof(GetCategoryTestFixture))]
//public class GetCategoryTest
//{
//    private readonly GetCategoryTestFixture _fixture;

//    public GetCategoryTest(GetCategoryTestFixture fixture) => _fixture = fixture;

//    [Fact(DisplayName = nameof(GetCategory))]
//    [Trait("Application", "GetCategory - UseCases")]
//    public async Task GetCategory()
//    {
//        var repositoryMock = _fixture.GetRepositoryMock();
//        var exampleCategory = _fixture.GetValidCategory();

//        repositoryMock
//            .Setup(x => x.Get(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
//            .ReturnsAsync(exampleCategory);

//        var useCase = new UseCase.GetCategoryHandler(repositoryMock.Object);

//        var input = new UseCase.GetCategoryRequest(exampleCategory.Id);

//        var output = await useCase.Handle(input, CancellationToken.None);

//        repositoryMock.Verify(
//            x => x.Get(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
//            Times.Once
//        );

//        output.Should().NotBeNull();
//        output.Name.Should().Be(exampleCategory.Name);
//        output.Description.Should().Be(exampleCategory.Description);
//        output.IsActive.Should().Be(exampleCategory.IsActive);
//        output.Id.Should().Be(exampleCategory.Id);
//        output.CreatedAt.Should().Be(exampleCategory.CreatedAt);
//    }
//}
