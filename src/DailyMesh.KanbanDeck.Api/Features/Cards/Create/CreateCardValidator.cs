using DailyMesh.KanbanDeck.Api.Features.TemplateFeature;
using FastEndpoints;
using FluentValidation;

namespace DailyMesh.KanbanDeck.Api.Features.Cards.Create;

public class CreateCardValidator : Validator<TemplateRequest>
{
    public CreateCardValidator()
    {
        RuleFor(t => t.Message)
            .NotEmpty()
            .WithMessage("The message cannot be empty");
    }
}