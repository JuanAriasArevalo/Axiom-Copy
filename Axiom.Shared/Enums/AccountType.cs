namespace Axiom.Shared.Enums;

public static class AccountType
{
    public const string Asset = "Asset";
    public const string Liability = "Liability";
    public const string Equity = "Equity";
    public const string Revenue = "Revenue";
    public const string Expense = "Expense";
    
    public static readonly List<string> AllTypes = [ Asset, Liability, Equity, Revenue, Expense ];
}