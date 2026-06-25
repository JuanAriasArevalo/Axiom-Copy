namespace Axiom.Shared.Extensions;

using FastCloner;

public static class CloningExtensions
{
    public static T? DeepCopy<T>(this T source)
    {
        return source == null 
            ? source 
            : FastCloner.DeepClone(source);
    }
}