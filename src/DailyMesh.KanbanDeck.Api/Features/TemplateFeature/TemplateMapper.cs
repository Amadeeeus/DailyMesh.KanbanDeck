using AutoMapper;

namespace DailyMesh.KanbanDeck.Api.Features.TemplateFeature;

public class TemplateMapper : Profile
{
    public TemplateMapper()
    {
        CreateMap<TemplateRequest, TemplateResponse>();
    }
}