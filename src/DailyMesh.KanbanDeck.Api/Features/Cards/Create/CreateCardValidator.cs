using FastEndpoints;
using FluentValidation;

namespace DailyMesh.KanbanDeck.Api.Features.Cards.Create;

public class CreateCardValidator : Validator<CreateCardRequest>
{
    public CreateCardValidator()
    {
        RuleFor(t => t.Id)
            .NotEmpty()
            .WithMessage("Id cannot be empty");
        
        RuleFor(t=>t.ColumnId)
            .NotEmpty()
            .WithMessage("ColumnId cannot be empty");
        
        RuleFor(t=>t.Title)
            .NotEmpty()
            .WithMessage("Title cannot be empty");
        
        RuleFor(x=>x.Position).NotNull()
            .WithMessage("Position cannot be empty");
        
        RuleFor(x=>x.Priority)
            .IsInEnum()
            .WithMessage("Priority is not valid");

        RuleFor(x => x.IsArchived)
            .NotNull();
        
        RuleFor(x => x.CreatedAt)
            .NotNull().WithMessage("CreatedAt cannot be null");
    }
}