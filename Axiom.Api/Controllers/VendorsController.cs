using AutoMapper;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.Api.Controllers;

public class VendorsController : GenericController<Vendor, VendorDto>
{
    public VendorsController(IVendorRepository repository, IMapper mapper) : base(repository, mapper)
    {
    }
}
