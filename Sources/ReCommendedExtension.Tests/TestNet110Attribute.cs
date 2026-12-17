using JetBrains.Application.platforms;
using JetBrains.ReSharper.TestFramework;
using JetBrains.TestFramework;
using JetBrains.Util.Dotnet.TargetFrameworkIds;

namespace ReCommendedExtension.Tests;

internal sealed class TestNet110Attribute(params string[] packages) : TestPackagesAttribute(["Microsoft.NETCore.App.Ref/11.0.0", ..packages]),
    ITestDataPackagesProvider,
    ITestTargetFrameworkIdProvider,
    ITestFlavoursProvider
{
    // TODO: remove the class when the built-in attribute is no longer referencing the .NET 11 Preview

    static readonly TargetFrameworkId targetFrameworkId = TargetFrameworkId.Create(FrameworkIdentifier.NetCoreApp, new Version(11, 0));

    TargetFrameworkId ITestTargetFrameworkIdProvider.GetTargetFrameworkId() => targetFrameworkId;

    Guid[] ITestFlavoursProvider.GetProjectTypeGuids() => [];
}