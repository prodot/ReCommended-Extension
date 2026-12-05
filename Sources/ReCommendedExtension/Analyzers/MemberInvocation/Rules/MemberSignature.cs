namespace ReCommendedExtension.Analyzers.MemberInvocation.Rules;

internal closed record MemberSignature
{
    public bool IsStatic { get; init; }
}