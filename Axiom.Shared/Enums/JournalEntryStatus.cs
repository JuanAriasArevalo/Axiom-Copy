namespace Axiom.Shared.Enums;

public class JournalEntryStatus
{
    public const string Draft = "Draft";
    public const string Posted = "Posted";
    public const string Voided = "Voided";
    
    public static readonly string[] AllStatuses = { Draft, Posted, Voided };
}