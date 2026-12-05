#if !NET11_0_OR_GREATER

using System.ComponentModel;

// ReSharper disable once CheckNamespace
namespace System.Runtime.CompilerServices;

[EditorBrowsable(EditorBrowsableState.Never)]
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
[UsedImplicitly(ImplicitUseKindFlags.InstantiatedWithFixedConstructorSignature, ImplicitUseTargetFlags.WithMembers)]
public sealed class IsClosedTypeAttribute : Attribute
{
    public Type[] DerivedTypes
    {
        get;
        set;
    } = Type.EmptyTypes;
}

#endif