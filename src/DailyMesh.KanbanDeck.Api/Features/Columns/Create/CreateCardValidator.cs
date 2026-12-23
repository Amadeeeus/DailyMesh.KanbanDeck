using FastEndpoints;
using FluentValidation;

namespace DailyMesh.KanbanDeck.Api.Features.Columns.Create;

public class CreateColumnValidator : Validator<CreateColumnRequest>
{
    public CreateColumnValidator()
    {
        RuleFor(t => t.Id)
            .NotEmpty()
            .WithMessage("Id cannot be empty");
        
        RuleFor(t=>t.BoardId)
            .NotEmpty()
            .WithMessage("BoardId cannot be empty");
        
        RuleFor(t=>t.Name)
            .NotEmpty()
            .WithMessage("Name cannot be empty");
        
        RuleFor(x=>x.Position).NotNull()
            .WithMessage("Position cannot be empty");

        RuleFor(x => x.IsCompletionColumn)
            .NotNull();
        
        RuleFor(x => x.CreatedAt)
            .NotNull().WithMessage("CreatedAt cannot be null");
    }
}