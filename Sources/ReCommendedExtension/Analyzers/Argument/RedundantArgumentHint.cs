using JetBrains.Application.Progress;
using JetBrains.DocumentModel;
using JetBrains.ProjectModel;
using JetBrains.ReSharper.Feature.Services.Daemon;
using JetBrains.ReSharper.Feature.Services.Daemon.Attributes;
using JetBrains.ReSharper.Feature.Services.QuickFixes;
using JetBrains.ReSharper.Psi;
using JetBrains.ReSharper.Psi.CSharp;
using JetBrains.ReSharper.Psi.CSharp.Tree;
using JetBrains.ReSharper.Psi.Resolve;
using JetBrains.ReSharper.Resources.Shell;
using JetBrains.TextControl;
using JetBrains.Util;
using ReCommendedExtension.Extensions;

namespace ReCommendedExtension.Analyzers.Argument;

[RegisterConfigurableSeverity(
    SeverityId,
    null,
    HighlightingGroupIds.CodeRedundancy,
    "The argument is redundant" + ZoneMarker.Suffix,
    "",
    Severity.SUGGESTION)]
[ConfigurableSeverityHighlighting(
    SeverityId,
    CSharpLanguage.Name,
    AttributeId = AnalysisHighlightingAttributeIds.DEADCODE,
    OverlapResolve = OverlapResolveKind.DEADCODE)]
public sealed class RedundantArgumentHint(string message) : Highlighting(message)
{
    const string SeverityId = "RedundantArgument";

    public required ICSharpArgument Argument { get; init; }

    public override DocumentRange CalculateRange() => Argument.GetDocumentRange();

    [QuickFix]
    public sealed class Fix(RedundantArgumentHint highlighting) : QuickFixBase
    {
        [Pure]
        static IReferenceExpression? TryGetMethodReferenceToSetInferredTypeArguments(ICSharpArgument argument)
            => argument is
                {
                    MatchingParameter: { Substitution: var substitution, Element.ContainingParametersOwner: IMethod { TypeParameters: [_, ..] } },
                    Invocation: IInvocationExpression { InvokedExpression: IReferenceExpression { TypeArguments: [] } methodReference },
                }
                && !substitution.IsEmpty()
                    ? methodReference
                    : null;

        public override bool IsAvailable(IUserDataHolder cache) => true;

        public override string Text => "Remove argument";

        protected override Action<ITextControl>? ExecutePsiTransaction(ISolution solution, IProgressIndicator progress)
        {
            using (WriteLockCookie.Create())
            {
                var methodReferenceToSetInferredTypeArguments = TryGetMethodReferenceToSetInferredTypeArguments(highlighting.Argument);
                var inferredTypeArguments = null as List<IType>;

                if (methodReferenceToSetInferredTypeArguments is { })
                {
                    var (declaredElement, substitution) = methodReferenceToSetInferredTypeArguments.Reference.Resolve().Result;

                    if (declaredElement is ITypeParametersOwner typeParametersOwner)
                    {
                        inferredTypeArguments =
                        [
                            with(typeParametersOwner.TypeParametersCount),
                            ..from typeParameter in typeParametersOwner.TypeParameters select substitution[typeParameter],
                        ];
                    }
                }

                highlighting.Argument.Remove();

                if (methodReferenceToSetInferredTypeArguments is { })
                {
                    var (declaredElement, substitution) = methodReferenceToSetInferredTypeArguments.Reference.Resolve().Result;

                    if (declaredElement is ITypeParametersOwner typeParametersOwner)
                    {
                        List<IType> typeArguments =
                        [
                            with(typeParametersOwner.TypeParametersCount),
                            ..from typeParameter in typeParametersOwner.TypeParameters select substitution[typeParameter],
                        ];

                        Debug.Assert(typeArguments is [_, ..]);
                        Debug.Assert(inferredTypeArguments is [_, ..]);
                        Debug.Assert(typeArguments.Count == inferredTypeArguments.Count);

                        if (!inferredTypeArguments.SequenceEqual(typeArguments))
                        {
                            methodReferenceToSetInferredTypeArguments.SetTypeArguments(inferredTypeArguments);
                        }
                    }
                }
            }

            return null;
        }
    }
}