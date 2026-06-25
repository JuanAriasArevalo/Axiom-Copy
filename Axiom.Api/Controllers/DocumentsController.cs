using AutoMapper;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.Api.Controllers;

public class DocumentsController : GenericController<Document, DocumentDto>
{
    public DocumentsController(IDocumentRepository repository, IMapper mapper) : base(repository, mapper)
    {
    }
}
