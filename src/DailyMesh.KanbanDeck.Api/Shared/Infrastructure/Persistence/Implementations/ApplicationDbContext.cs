using DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Entities;
using DailyMesh.KanbanDeck.Api.Features.Cards.Shared.Entities;
using DailyMesh.KanbanDeck.Api.Features.Columns.Shared.Entities;
using DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Messaging.Inbox;
using DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Messaging.Outbox;
using Microsoft.EntityFrameworkCore;

namespace DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<OutboxMessage> OutboxMessages =>
        Set<OutboxMessage>();

    public DbSet<InboxMessage> InboxMessages =>
        Set<InboxMessage>();

    public DbSet<BoardEntity> Boards => Set<BoardEntity>();
    public DbSet<ColumnEntity> Columns => Set<ColumnEntity>();
    public DbSet<CardEntity> Cards => Set<CardEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<BoardEntity>()
            .HasKey(x => x.Id);
        
        modelBuilder.Entity<ColumnEntity>()
            .HasKey(x => x.Id);
        
        modelBuilder.Entity<CardEntity>()
            .HasKey(x => x.Id);

        modelBuilder.Entity<BoardEntity>()
            .HasMany(x=>x.Columns)
            .WithOne(x => x.Board)
            .HasForeignKey(x => x.BoardId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<ColumnEntity>()
            .HasMany(x=>x.Cards)
            .WithOne(x => x.Column)
            .HasForeignKey(x => x.ColumnId)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }
}