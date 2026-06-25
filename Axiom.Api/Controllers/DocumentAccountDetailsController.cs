using AutoMapper;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.Api.Controllers;

public class DocumentAccountDetailsController : GenericController<DocumentAccountDetail, DocumentAccountDetailDto>
{
    public DocumentAccountDetailsController(IDocumentAccountDetailRepository repository, IMapper mapper) : base(repository, mapper)
    {
    }
}
