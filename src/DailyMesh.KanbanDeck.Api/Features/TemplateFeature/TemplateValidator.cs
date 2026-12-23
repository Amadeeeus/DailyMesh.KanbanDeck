using FastEndpoints;
using FluentValidation;

namespace DailyMesh.KanbanDeck.Api.Features.TemplateFeature;

public class TemplateValidator : Validator<TemplateRequest>
{
    public TemplateValidator()
    {
        RuleFor(t => t.Message)
            .NotEmpty()
            .WithMessage("The message cannot be empty");
    }
}