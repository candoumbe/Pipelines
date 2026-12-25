using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Xml.Linq;
using Fallout.Common;
using Fallout.Common.IO;
using NuGet.Packaging;
using NuGet.Packaging.Core;
using NuGet.Versioning;

namespace Candoumbe.Pipelines.Components.NuGet;

/// <summary>
/// Validates NuGet packages before they are published.
/// </summary>
public interface IValidateNugetRelease : IFalloutBuild
{
    /// <summary>
    /// Validates the package archive files before a release is published.
    /// </summary>
    /// <param name="packageFiles">Package archives to validate.</param>
    /// <exception cref="InvalidOperationException">Thrown when no package is valid or a package is not publishable.</exception>
    void ValidateNugetRelease(AbsolutePath[] packageFiles)
    {
        AbsolutePath[] nupkgFiles = packageFiles
            .Where(packageFile => packageFile.ToString().EndsWith(".nupkg", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        if (nupkgFiles.Length == 0)
        {
            throw new InvalidOperationException("No NuGet package (.nupkg) was found to validate.");
        }

        List<string> errors = [];
        IHaveGitVersion? gitVersion = this.As<IHaveGitVersion>();
        IPack? pack = this.As<IPack>();

        foreach (AbsolutePath packageFile in nupkgFiles)
        {
            if (!packageFile.FileExists())
            {
                errors.Add($"Package file '{packageFile}' does not exist.");
                continue;
            }

            try
            {
                using PackageArchiveReader packageReader = new(packageFile);
                NuspecReader nuspec = packageReader.NuspecReader;
                PackageIdentity identity = nuspec.GetIdentity();

                if (identity is null || string.IsNullOrWhiteSpace(identity.Id))
                {
                    errors.Add($"Package '{packageFile}' does not contain a valid PackageIdentity.");
                    continue;
                }

                if (identity.Version is null)
                {
                    errors.Add($"Package '{packageFile}' does not contain a valid package version.");
                    continue;
                }

                if (gitVersion is not null
                    && NuGetVersion.TryParse(gitVersion.PackageVersion, out NuGetVersion? expectedVersion)
                    && !identity.Version.Equals(expectedVersion))
                {
                    errors.Add($"Package '{identity.Id}' has version '{identity.Version}', but release version is '{expectedVersion}'.");
                }

                IReadOnlyCollection<string> expectedPackageIds = GetExpectedPackageIds(pack);
                if (expectedPackageIds.Count > 0
                    && !expectedPackageIds.Contains(identity.Id, StringComparer.OrdinalIgnoreCase))
                {
                    errors.Add($"Package '{identity.Id}' does not match any local package ID ({string.Join(", ", expectedPackageIds)}).");
                }
            }
            catch (Exception exception) when (exception is InvalidDataException
                                              or IOException
                                              or PackagingException)
            {
                errors.Add($"Package '{packageFile}' is not a valid NuGet package: {exception.Message}");
            }
        }

        if (errors.Count > 0)
        {
            throw new InvalidOperationException($"NuGet release validation failed:{Environment.NewLine}- {string.Join($"{Environment.NewLine}- ", errors)}");
        }
    }

    private static IReadOnlyCollection<string> GetExpectedPackageIds(IPack? pack)
    {
        if (pack is null)
        {
            return [];
        }

        HashSet<string> packageIds = new(StringComparer.OrdinalIgnoreCase);

        foreach (AbsolutePath projectFile in pack.PackableProjects)
        {
            if (!projectFile.FileExists())
            {
                continue;
            }

            try
            {
                XDocument project = XDocument.Load(projectFile);
                string? packageId = project.Descendants().FirstOrDefault(element => element.Name.LocalName == "PackageId")?.Value.Trim();
                if (string.IsNullOrWhiteSpace(packageId))
                {
                    packageId = project.Descendants().FirstOrDefault(element => element.Name.LocalName == "AssemblyName")?.Value.Trim();
                }

                if (string.IsNullOrWhiteSpace(packageId))
                {
                    packageId = projectFile.NameWithoutExtension;
                }

                if (!string.IsNullOrWhiteSpace(packageId))
                {
                    packageIds.Add(packageId);
                }
            }
            catch (IOException)
            {
                // The package identity still can be validated from the archive.
            }
            catch (System.Xml.XmlException)
            {
                // The package identity still can be validated from the archive.
            }
        }

        return packageIds;
    }
}
