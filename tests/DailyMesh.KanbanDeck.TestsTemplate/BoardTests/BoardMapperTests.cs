using DailyMesh.KanbanDeck.Api.Features.Boards.Create;
using DailyMesh.KanbanDeck.Api.Features.Boards.Create.Entities;

namespace DailyMesh.KanbanDeck.TestsTemplate.BoardTests;

public sealed class CreateBoardMapperTests
{
    private readonly CreateBoardMapper _mapper = new();

    [Fact]
    public void ToEntity_WhenRequestIsProvided_MapsAllProperties()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        var request = new CreateBoardRequest(
            Id: Guid.NewGuid(),
            OwnerId: Guid.NewGuid(),
            Description: "Test board",
            IsArchived: true,
            ArchivedAt: now,
            CreatedAt: now.AddDays(-1),
            UpdatedAt: now
        );

        // Act
        var result = _mapper.ToEntity(request);

        // Assert
        Assert.Equal(request.Id, result.Id);
        Assert.Equal(request.OwnerId, result.OwnerId);
        Assert.Equal(request.Description, result.Description);
        Assert.Equal(request.IsArchived, result.IsArchived);
        Assert.Equal(request.ArchivedAt, result.ArchivedAt);
        Assert.Equal(request.CreatedAt, result.CreatedAt);
        Assert.Equal(request.UpdatedAt, result.UpdatedAt);
    }

    [Fact]
    public void ToCreateBoardResponse_WhenEntityIsProvided_MapsBoardId()
    {
        // Arrange
        var entity = new CreateBoardResponseEntity
        {
            BoardId = Guid.NewGuid()
        };

        // Act
        var result = _mapper.ToCreateBoardResponse(entity);

        // Assert
        Assert.Equal(entity.BoardId, result.BoardId);
    }
}