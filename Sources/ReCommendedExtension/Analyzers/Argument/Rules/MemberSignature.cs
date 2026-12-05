using ReCommendedExtension.Extensions.MemberFinding;

namespace ReCommendedExtension.Analyzers.Argument.Rules;

internal closed record MemberSignature
{
    public required IReadOnlyList<Parameter> Parameters { get; init; }
}