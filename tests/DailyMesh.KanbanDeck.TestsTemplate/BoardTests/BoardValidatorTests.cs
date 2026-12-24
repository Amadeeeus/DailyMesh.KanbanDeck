using DailyMesh.KanbanDeck.Api.Features.Boards.Create;

namespace DailyMesh.KanbanDeck.TestsTemplate.BoardTests;

public sealed class BoardValidatorTests
{
    private readonly CreateBoardValidator _validator = new();

    private static CreateBoardRequest CreateValidRequest() =>
        new(
            Id: Guid.NewGuid(),
            OwnerId: Guid.NewGuid(),
            Description: "Description",
            IsArchived: false,
            ArchivedAt: null,
            CreatedAt: DateTimeOffset.UtcNow,
            UpdatedAt: null
        );

    [Fact]
    public void Validate_WhenRequestIsValid_ReturnsNoError()
    {
        //Arrange
        var request = CreateValidRequest();
        
        //Act
        var result = _validator.Validate(request);
        
        //assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }
    
    [Fact]
    public void Validate_WhenIdIsEmpty_ReturnsError()
    {
        // Arrange
        var request = CreateValidRequest() with { Id = Guid.Empty };
        
        //Act
        var result = _validator.Validate(request);
        
        //Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => 
            x.PropertyName == nameof(CreateBoardRequest.Id) &&
            x.ErrorMessage == "Id cannot be empty");
    }

    [Fact]
    public void Validate_WhenOwnerIdIsEmpty_ReturnsError()
    {
        // Arrange
        var request = CreateValidRequest() with {OwnerId = Guid.Empty};
        
        //Act
        var result = _validator.Validate(request);
        
        //Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x=> 
            x.PropertyName == nameof(CreateBoardRequest.OwnerId) && 
            x.ErrorMessage == "OwnerId cannot be empty");
    }

    [Fact]
    public void Validate_WhenCreatedAtIsEmpty_ReturnsError()
    {
        //Arrange
        var request = CreateValidRequest() with { CreatedAt = default };
        
        //Act 
        var result = _validator.Validate(request);
        
        //assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x=> 
            x.PropertyName == nameof(CreateBoardRequest.CreatedAt) &&
            x.ErrorMessage == "CreatedAt cannot be empty");
    }

    [Fact]
    public void Validate_WhenAllPropertyIsEmpty_ReturnsError()
    {
        //Arrange
        var request = CreateValidRequest() with
        {
            Id =  Guid.Empty,
            OwnerId = Guid.Empty,
            CreatedAt = default
        };
        
        //Act
        var result = _validator.Validate(request);
        
        Assert.False(result.IsValid);
        Assert.Equal(3, result.Errors.Count);
        
        Assert.Contains(result.Errors, x=> 
            x.PropertyName == nameof(CreateBoardRequest.Id));
        
        Assert.Contains(result.Errors, x=> 
            x.PropertyName == nameof(CreateBoardRequest.OwnerId));
        
        Assert.Contains(result.Errors, x=>
            x.PropertyName == nameof(CreateBoardRequest.CreatedAt));
    }
}