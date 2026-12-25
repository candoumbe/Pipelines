using System;
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using System.Xml.Linq;
using AwesomeAssertions;
using Candoumbe.Pipelines.Components;
using Candoumbe.Pipelines.Components.NuGet;
using Fallout.Common;
using Fallout.Common.IO;
using Fallout.Common.Tools.GitVersion;
using Xunit;

namespace Candoumbe.Pipelines.Tests;

public class IValidateNugetReleaseTests
{
    [Fact]
    public void Given_MissingPackageFile_When_Validating_Then_ThrowsClearException()
    {
        IValidateNugetRelease sut = new NuGetReleaseValidationBuild();
        AbsolutePath missingPackage = AbsolutePath.Create(Path.GetTempPath()) / $"missing-{Guid.NewGuid():N}.nupkg";

        Action action = () => sut.ValidateNugetRelease([missingPackage]);

        action.Should().Throw<InvalidOperationException>()
            .WithMessage($"*{missingPackage}*does not exist*");
    }

    [Fact]
    public void Given_FileWithoutNupkgExtension_When_Validating_Then_ThrowsClearException()
    {
        IValidateNugetRelease sut = new NuGetReleaseValidationBuild();
        AbsolutePath package = AbsolutePath.Create(Path.GetTempPath()) / $"package-{Guid.NewGuid():N}.txt";

        Action action = () => sut.ValidateNugetRelease([package]);

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("*No NuGet package (.nupkg)*");
    }

    [Fact]
    public void Given_InvalidPackageArchive_When_Validating_Then_ThrowsClearException()
    {
        IValidateNugetRelease sut = new NuGetReleaseValidationBuild();
        AbsolutePath package = AbsolutePath.Create(Path.GetTempPath()) / $"invalid-{Guid.NewGuid():N}.nupkg";

        try
        {
            File.WriteAllText(package, "not a zip archive");

            Action action = () => sut.ValidateNugetRelease([package]);

            action.Should().Throw<InvalidOperationException>()
                .WithMessage("*not a valid NuGet package*");
        }
        finally
        {
            if (package.FileExists())
            {
                File.Delete(package);
            }
        }
    }

    [Fact]
    public void Given_ValidPackageArchive_When_Validating_Then_DoesNotThrow()
    {
        IValidateNugetRelease sut = new NuGetReleaseValidationBuild();
        AbsolutePath package = AbsolutePath.Create(Path.GetTempPath()) / $"valid-{Guid.NewGuid():N}.nupkg";

        try
        {
            CreatePackage(package, "Candoumbe.Pipelines", "3.2.1");

            Action action = () => sut.ValidateNugetRelease([package]);

            action.Should().NotThrow();
        }
        finally
        {
            if (package.FileExists())
            {
                File.Delete(package);
            }
        }
    }

    [Fact]
    public void Given_PackageVersionDifferentFromRelease_When_Validating_Then_ThrowsClearException()
    {
        IValidateNugetRelease sut = new VersionedNuGetReleaseValidationBuild();
        AbsolutePath package = AbsolutePath.Create(Path.GetTempPath()) / $"version-mismatch-{Guid.NewGuid():N}.nupkg";

        try
        {
            CreatePackage(package, "Candoumbe.Pipelines", "3.2.2");

            Action action = () => sut.ValidateNugetRelease([package]);

            action.Should().Throw<InvalidOperationException>()
                .WithMessage("*has version '3.2.2'*release version is '3.2.1'*");
        }
        finally
        {
            if (package.FileExists())
            {
                File.Delete(package);
            }
        }
    }

    private static void CreatePackage(AbsolutePath packageFile, string packageId, string version)
    {
        XNamespace nuspecNamespace = "http://schemas.microsoft.com/packaging/2013/05/nuspec.xsd";
        XDocument nuspec = new(
            new XElement(nuspecNamespace + "package",
                new XElement(nuspecNamespace + "metadata",
                    new XElement(nuspecNamespace + "id", packageId),
                    new XElement(nuspecNamespace + "version", version),
                    new XElement(nuspecNamespace + "authors", "Candoumbe"),
                    new XElement(nuspecNamespace + "description", "Test package"))));

        using ZipArchive archive = ZipFile.Open(packageFile, ZipArchiveMode.Create);
        ZipArchiveEntry nuspecEntry = archive.CreateEntry($"{packageId}.nuspec");
        using StreamWriter writer = new(nuspecEntry.Open());
        nuspec.Save(writer);
    }

    private sealed class NuGetReleaseValidationBuild : FalloutBuild, IValidateNugetRelease;

    private sealed class VersionedNuGetReleaseValidationBuild : FalloutBuild, IValidateNugetRelease, IHaveGitVersion, IPack
    {
        public GitVersion GitVersion => JsonSerializer.Deserialize<GitVersion>(
            """{"Major":3,"Minor":2,"Patch":1,"NuGetVersion":"3.2.1","MajorMinorPatch":"3.2.1"}""");

        public System.Collections.Generic.IEnumerable<AbsolutePath> PackableProjects => [];
    }
}
