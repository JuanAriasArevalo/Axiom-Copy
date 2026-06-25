using Axiom.Database.Enums;

namespace Axiom.Database.Entities;

public class DocumentTypeModuleEffect : BaseEntity
{
    public long DocumentTypeId { get; set; }
    public DocumentModule Module { get; set; }
    public DocumentEffect Effect { get; set; }

    public DocumentType? DocumentType { get; set; }
}
