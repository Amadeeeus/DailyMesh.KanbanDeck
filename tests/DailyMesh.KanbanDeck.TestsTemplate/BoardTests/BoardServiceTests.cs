using DailyMesh.KanbanDeck.Api.Features.Boards.Create;
using DailyMesh.KanbanDeck.Api.Features.Boards.Create.Entities;
using DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Domain.Services.Implementations;
using DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Entities;
using DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Infrastructure.Repositories.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace DailyMesh.KanbanDeck.TestsTemplate.BoardTests;

public sealed class BoardServiceTests
{
    // ReSharper disable once PrivateFieldCanBeConvertedToLocalVariable
    private readonly Mock<IBoardRepository> _repository;
    private readonly BoardService _service;
    private readonly ILogger<CreateBoardEndpoint> _logger;

    public BoardServiceTests()
    {
        _repository = new Mock<IBoardRepository>();
        _service = new BoardService(_repository.Object, NullLogger<BoardService>.Instance);
        _logger = new NullLogger<CreateBoardEndpoint>();
    }

    [Fact] 
    public async Task CreateBoardAsync_WhenCalled_ReturnsRepositoryResult()
    {
        // Arrange
        var entity = new BoardEntity
        {
            Id = Guid.NewGuid(),
            OwnerId = Guid.NewGuid(),
            CreatedAt = DateTimeOffset.UtcNow
        };

        using var cts = new CancellationTokenSource();
        var ct = cts.Token;

        var expected = new CreateBoardResponseEntity
        {
            BoardId = entity.Id
        };
        
        _repository
            .Setup(x=>x
            .CreateBoardAsync(entity, ct))
            .ReturnsAsync(expected);
        
        //ACT
        var result = await _service.CreateBoardAsync(entity, ct);
        
        Assert.Same(expected, result);
        
        _repository
            .Verify(x=>x
                .CreateBoardAsync(entity, ct), 
                Times.Once);
    }

    [Fact]
    public async Task CreateBoardAsync_WhenRepositoryThrows_PropagatesException()
    {
        //arrange
        var entity = new BoardEntity
        {
            Id = Guid.NewGuid(),
            OwnerId = Guid.NewGuid(),
            CreatedAt = DateTimeOffset.UtcNow
        };

        var ct = CancellationToken.None;

        var expected = new InvalidOperationException("Repository error");
        
        _repository
            .Setup(x=>x
                .CreateBoardAsync(entity, ct))
            .ThrowsAsync(expected);
        
        //Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _service.CreateBoardAsync(entity, ct));
        
        //Assert
        Assert.Same(expected, exception);
    }
}