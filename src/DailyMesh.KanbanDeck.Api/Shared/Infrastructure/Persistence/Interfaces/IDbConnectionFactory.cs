using System.Data.Common;

namespace DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Persistence.Interfaces;

public interface IDbConnectionFactory
{
    ValueTask<DbConnection> OpenConnectionAsync(CancellationToken cancellationToken = default);
}