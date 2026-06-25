using AutoMapper;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.Api.Controllers;

public class DocumentTypesController : GenericController<DocumentType, DocumentTypeDto>
{
    public DocumentTypesController(IDocumentTypeRepository repository, IMapper mapper) : base(repository, mapper)
    {
    }
}
