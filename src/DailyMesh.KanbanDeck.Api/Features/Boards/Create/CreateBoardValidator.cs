using FastEndpoints;
using FluentValidation;

namespace DailyMesh.KanbanDeck.Api.Features.Boards.Create;

public class CreateBoardValidator : Validator<CreateBoardRequest>
{
    public CreateBoardValidator()
    {
        RuleFor(t => t.Id)
            .NotEmpty()
            .WithMessage("Id cannot be empty");
        
        RuleFor(t=>t.OwnerId)
            .NotEmpty()
            .WithMessage("OwnerId cannot be empty");
        
        RuleFor(x => x.CreatedAt)
            .NotEmpty()
            .WithMessage("CreatedAt cannot be empty");
    }
}