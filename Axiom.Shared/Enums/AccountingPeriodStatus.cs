namespace Axiom.Shared.Enums;

public class AccountingPeriodStatus
{
    public const string Open = "Open";
    public const string Closed = "Closed";
    public const string Locked = "Locked";
    
    public static readonly string[] AllStatuses = { Open, Closed, Locked };
}