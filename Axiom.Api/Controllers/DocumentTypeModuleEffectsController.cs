using AutoMapper;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.Api.Controllers;

public class DocumentTypeModuleEffectsController : GenericController<DocumentTypeModuleEffect, DocumentTypeModuleEffectDto>
{
    public DocumentTypeModuleEffectsController(IDocumentTypeModuleEffectRepository repository, IMapper mapper) : base(repository, mapper)
    {
    }
}
