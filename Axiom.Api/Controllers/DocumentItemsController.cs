using AutoMapper;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.Api.Controllers;

public class DocumentItemsController : GenericController<DocumentItem, DocumentItemDto>
{
    public DocumentItemsController(IDocumentItemRepository repository, IMapper mapper) : base(repository, mapper)
    {
    }
}
