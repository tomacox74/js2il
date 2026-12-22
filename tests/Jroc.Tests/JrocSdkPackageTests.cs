using System.Diagnostics;
using System.IO.Compression;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.Json;
using System.Xml.Linq;

namespace Jroc.Tests;

[Collection("RepoDotnetCli")]
public class JrocSdkPackageTests(Xunit.Abstractions.ITestOutputHelper outputHelper)
{
    [Fact]
    [Trait("CiShard", "metadata")]
    public void Pack_CoordinatedPackages_ShipMatchingSourceLinkSymbols()
    {
        var repoRoot = FindRepoRoot();
        var git = RunProcess("git", "rev-parse HEAD", repoRoot, timeoutSeconds: 30);
        Assert.True(git.ExitCode == 0, git.StdErr);
        var sourceSha = git.StdOut.Trim();

        var candidateFeed = Environment.GetEnvironmentVariable("JROC_SDK_TEST_FEED");
        var candidateVersion = Environment.GetEnvironmentVariable("JROC_SDK_TEST_PACKAGE_VERSION");
        Assert.True((candidateFeed == null) == (candidateVersion == null),
            "JROC_SDK_TEST_FEED and JROC_SDK_TEST_PACKAGE_VERSION must be provided together.");
        var tempRoot = candidateFeed == null ? Directory.CreateTempSubdirectory("jroc-symbols-") : null;
        try
        {
            var feed = candidateFeed ?? tempRoot!.FullName;
            var version = candidateVersion ?? PackLocalFeed(repoRoot, feed, continuousIntegrationBuild: true);
            if (tempRoot != null)
            {
                PackProject(repoRoot, "src/Cli/Jroc.csproj", feed, version, continuousIntegrationBuild: true);
            }

            var compiler = (Name: "Jroc.Compiler", Source: "src/Compiler/JrocInMemoryCompiler.cs");
            var runtime = (Name: "JavaScriptRuntime", Source: "src/JavaScriptRuntime/Hosting/JsEngine.cs");
            var packages = new[]
            {
                (Id: "Jroc.Core", Layout: "lib/net10.0", Assemblies: new[] { compiler }),
                (Id: "Jroc.Runtime", Layout: "lib/net10.0", Assemblies: new[] { runtime }),
                (Id: "Jroc.SDK", Layout: "tasks/net10.0", Assemblies: new[] { ("Jroc.SDK", "src/Jroc.SDK/JrocCompileTask.cs"), compiler, runtime }),
                (Id: "jroc", Layout: "tools/net10.0/any", Assemblies: new[] { ("Jroc", "src/Cli/Program.cs"), compiler, runtime })
            };
            foreach (var (id, layout, assemblies) in packages)
            {
                var packagePath = Path.Combine(feed, $"{id}.{version}.nupkg");
                var package = ReadPackedPackage(packagePath);
                XNamespace ns = package.Nuspec.Root!.Name.Namespace;
                Assert.Equal(sourceSha, (string?)Assert.Single(package.Nuspec.Descendants(ns + "repository")).Attribute("commit"));

                using var archive = ZipFile.OpenRead(packagePath);
                string[] expectedPdbs = id == "jroc" ? [$"{layout}/Jroc.pdb"] : [];
                Assert.Equal(expectedPdbs, package.EntryNames.Where(name => name.EndsWith(".pdb", StringComparison.OrdinalIgnoreCase)));
                foreach (var (name, source) in assemblies)
                {
                    AssertPackedSourceLinkSymbols(archive, $"{layout}/{name}", source, sourceSha, embedded: name != "Jroc");
                }
            }
            Assert.Empty(Directory.EnumerateFiles(feed, "*.snupkg"));
        }
        finally
        {
            tempRoot?.Delete(recursive: true);
        }
    }

    private static void AssertPackedSourceLinkSymbols(
        ZipArchive archive, string assemblyPath, string source, string sourceSha, bool embedded)
    {
        static MemoryStream ReadEntry(ZipArchive archive, string path)
        {
            var entry = archive.GetEntry(path);
            Assert.True(entry != null, $"Missing package entry: {path}");
            using var stream = entry!.Open();
            var buffer = new MemoryStream();
            stream.CopyTo(buffer);
            buffer.Position = 0;
            return buffer;
        }

        using var pe = new PEReader(ReadEntry(archive, $"{assemblyPath}.dll"));
        var entries = pe.ReadDebugDirectory();
        var codeView = Assert.Single(entries, entry => entry.Type == DebugDirectoryEntryType.CodeView);
        Assert.True(codeView.IsPortableCodeView, $"{assemblyPath}.dll has no portable CodeView record.");
        using var provider = embedded
            ? pe.ReadEmbeddedPortablePdbDebugDirectoryData(
                Assert.Single(entries, entry => entry.Type == DebugDirectoryEntryType.EmbeddedPortablePdb))
            : MetadataReaderProvider.FromPortablePdbStream(ReadEntry(archive, $"{assemblyPath}.pdb"));
        var pdb = provider.GetMetadataReader();
        Assert.Equal(new BlobContentId(pe.ReadCodeViewDebugDirectoryData(codeView).Guid, codeView.Stamp),
            new BlobContentId(pdb.DebugMetadataHeader!.Id));
        Assert.Contains(pdb.Documents, document => pdb.GetString(pdb.GetDocument(document).Name) == $"/_/{source}");

        var sourceLinkKind = new Guid("CC110556-A091-4D38-9FEC-25AB9A351A6A");
        var sourceLink = Assert.Single(
            pdb.CustomDebugInformation.Select(pdb.GetCustomDebugInformation),
            info => info.Parent.Kind == HandleKind.ModuleDefinition && pdb.GetGuid(info.Kind) == sourceLinkKind);
        using var mappings = JsonDocument.Parse(pdb.GetBlobBytes(sourceLink.Value));
        Assert.Equal($"https://raw.githubusercontent.com/tomacox74/js2il/{sourceSha}/*",
            mappings.RootElement.GetProperty("documents").GetProperty("/_/*").GetString());
    }

    [Fact]
    [Trait("CiShard", "metadata")]
    public void Pack_JrocSdk_ContainsBuildAssetsSamplesAndRuntimeDependency()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), "jroc-sdk-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempRoot);

        try
        {
            var repoRoot = FindRepoRoot();
            var feedDir = Path.Combine(tempRoot, "feed");
            Directory.CreateDirectory(feedDir);

            var packageVersion = PackLocalFeed(repoRoot, feedDir);
            var sdkPackagePath = Path.Combine(feedDir, $"Jroc.SDK.{packageVersion}.nupkg");
            Assert.True(File.Exists(sdkPackagePath), $"Expected package was not produced: {sdkPackagePath}");

            var package = ReadPackedPackage(sdkPackagePath);
            var entryNames = package.EntryNames;

            Assert.Contains("build/Jroc.SDK.props", entryNames);
            Assert.Contains("build/Jroc.SDK.targets", entryNames);
            Assert.Contains("tasks/net10.0/Jroc.SDK.dll", entryNames);
            Assert.Contains("tasks/net10.0/Jroc.Compiler.dll", entryNames);
            Assert.Contains("tasks/net10.0/JavaScriptRuntime.dll", entryNames);
            Assert.DoesNotContain(entryNames, name => name.StartsWith("tasks/", StringComparison.Ordinal) &&
                Path.GetFileName(name).StartsWith("Microsoft.Build.", StringComparison.Ordinal));
            Assert.Contains("README.md", entryNames);
            Assert.Contains("icon.jpg", entryNames);
            Assert.Contains("samples/Directory.Build.props", entryNames);
            Assert.Contains("samples/Directory.Packages.props", entryNames);
            Assert.Contains("samples/Basic/host/Basic.csproj", entryNames);
            Assert.Contains("samples/Basic/compiler/JavaScript/HostedMathModule.js", entryNames);
            Assert.DoesNotContain("samples/Basic/compiler/HostedMathModule.proj", entryNames);
            Assert.Contains("samples/Typed/host/Typed.csproj", entryNames);
            Assert.Contains("samples/Typed/compiler/JavaScript/HostedCounterModule.js", entryNames);
            Assert.DoesNotContain("samples/Typed/compiler/HostedCounterModule.proj", entryNames);
            Assert.Contains("samples/Picocolors/Picocolors.csproj", entryNames);
            Assert.Contains("samples/Picocolors/Program.cs", entryNames);
            Assert.Contains("samples/NpmRunAll2/NpmRunAll2.csproj", entryNames);
            Assert.Contains("samples/NpmRunAll2/Program.cs", entryNames);
            Assert.Contains("samples/NpmRunAll2/index.js", entryNames);
            Assert.Contains("samples/Domino/Domino.csproj", entryNames);
            Assert.Contains("samples/Domino/Program.cs", entryNames);
            Assert.Contains("samples/Domino/sample.html", entryNames);
            Assert.Contains("samples/Domino/package.json", entryNames);
            Assert.Contains("samples/Domino/package-lock.json", entryNames);
            Assert.DoesNotContain("samples/Domino/compiler/package.json", entryNames);
            Assert.DoesNotContain("samples/Domino/compiler/package-lock.json", entryNames);
            Assert.DoesNotContain(entryNames, name => name.Contains("/jroc/", StringComparison.OrdinalIgnoreCase));

            AssertPackagePageMetadata(
                package,
                expectedId: "Jroc.SDK",
                expectedDescription: "MSBuild SDK package for compiling JavaScript sources into .NET assemblies during dotnet build.",
                expectedProjectUrl: "https://github.com/tomacox74/js2il/blob/master/docs/sdk/Index.md",
                requiredTags:
                [
                    "compiler",
                    "msbuild",
                    "sdk",
                    "hosting"
                ],
                requiredReadmeLinks:
                [
                    "https://www.nuget.org/packages/jroc",
                    "https://www.nuget.org/packages/Jroc.Core",
                    "https://www.nuget.org/packages/Jroc.SDK",
                    "https://www.nuget.org/packages/Jroc.Runtime"
                ]);

            var dependencyIds = GetDependencyIds(package.Nuspec);

            Assert.Contains("Jroc.Runtime", dependencyIds, StringComparer.Ordinal);
            Assert.DoesNotContain("Jroc.Core", dependencyIds, StringComparer.Ordinal);
            Assert.DoesNotContain("jroc", dependencyIds, StringComparer.OrdinalIgnoreCase);
            Assert.DoesNotContain(dependencyIds, id => id.StartsWith("Microsoft.Build.", StringComparison.Ordinal));
            Assert.DoesNotContain("<PackageReference Include=\"Jroc.Runtime\"", package.ReadmeText, StringComparison.Ordinal);
            Assert.Contains("restores and deploys the compatible runtime automatically", package.ReadmeText, StringComparison.Ordinal);

            using var archive = ZipFile.OpenRead(sdkPackagePath);
            var targetsEntry = archive.GetEntry("build/Jroc.SDK.targets");
            Assert.NotNull(targetsEntry);
            using var targetsReader = new StreamReader(targetsEntry!.Open());
            var targetsText = targetsReader.ReadToEnd();
            Assert.Contains("JrocCompile", targetsText, StringComparison.Ordinal);
            Assert.Contains("ModuleResolutionBaseDirectory", targetsText, StringComparison.Ordinal);
            Assert.Contains("ReferenceOutputAssembly", targetsText, StringComparison.Ordinal);
            Assert.Contains("RootModuleId", targetsText, StringComparison.Ordinal);

            var dominoSampleEntry = archive.GetEntry("samples/Domino/Domino.csproj");
            Assert.NotNull(dominoSampleEntry);
            using var dominoSampleReader = new StreamReader(dominoSampleEntry!.Open());
            var dominoSampleText = dominoSampleReader.ReadToEnd();
            Assert.Contains("<JrocCompile Include=\"@mixmark-io/domino\"", dominoSampleText, StringComparison.Ordinal);
            Assert.DoesNotContain("DominoCompilerDir", dominoSampleText, StringComparison.Ordinal);
            Assert.DoesNotContain("JrocModuleResolutionBaseDirectory", dominoSampleText, StringComparison.Ordinal);
            Assert.DoesNotContain("ModuleResolutionBaseDirectory=", dominoSampleText, StringComparison.Ordinal);
            Assert.DoesNotContain("node_modules','@mixmark-io','domino','lib','index.js", dominoSampleText, StringComparison.Ordinal);
            Assert.DoesNotContain("PackageReference Include=\"Jroc.Runtime\"", dominoSampleText, StringComparison.Ordinal);
        }
        finally
        {
            try { Directory.Delete(tempRoot, recursive: true); } catch { /* ignore */ }
        }
    }

    [Fact]
    [Trait("CiShard", "metadata")]
    public void Pack_JrocTool_DoesNotShipHostingSamples()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), "jroc-sdk-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempRoot);

        try
        {
            var repoRoot = FindRepoRoot();
            var feedDir = Path.Combine(tempRoot, "feed");
            Directory.CreateDirectory(feedDir);

            var packageVersion = CreateLocalTestPackageVersion(ReadPackageVersion(Path.Combine(repoRoot, "src", "Cli", "Jroc.csproj")));
            PackProject(repoRoot, Path.Combine("src", "Cli", "Jroc.csproj"), feedDir, packageVersion);

            var toolPackagePath = Path.Combine(feedDir, $"jroc.{packageVersion}.nupkg");
            Assert.True(File.Exists(toolPackagePath), $"Expected package was not produced: {toolPackagePath}");

            var package = ReadPackedPackage(toolPackagePath);
            var entryNames = package.EntryNames.ToArray();

            Assert.DoesNotContain(entryNames, name => name.StartsWith("samples/", StringComparison.OrdinalIgnoreCase));
            AssertPackagePageMetadata(
                package,
                expectedId: "jroc",
                expectedDescription: "JROC command-line compiler for compiling JavaScript ahead of time to .NET IL assemblies.",
                expectedProjectUrl: "https://github.com/tomacox74/js2il/blob/master/docs/sdk/tutorials/GettingStarted.md",
                requiredTags:
                [
                    "compiler",
                    "tool"
                ],
                requiredReadmeLinks:
                [
                    "https://www.nuget.org/packages/jroc",
                    "https://www.nuget.org/packages/Jroc.Core",
                    "https://www.nuget.org/packages/Jroc.SDK",
                    "https://www.nuget.org/packages/Jroc.Runtime",
                    "https://github.com/tomacox74/js2il/blob/master/docs/sdk/Index.md"
                ]);
            Assert.DoesNotContain("-a, --analyzeunused", package.ReadmeText, StringComparison.Ordinal);

            using var archive = ZipFile.OpenRead(toolPackagePath);
            var runtimeConfigEntry = archive.GetEntry("tools/net10.0/any/Jroc.runtimeconfig.json");
            Assert.NotNull(runtimeConfigEntry);
            using var runtimeConfigDocument = JsonDocument.Parse(runtimeConfigEntry!.Open());
            Assert.Equal(
                "Major",
                runtimeConfigDocument.RootElement
                    .GetProperty("runtimeOptions")
                    .GetProperty("rollForward")
                    .GetString());
        }
        finally
        {
            try { Directory.Delete(tempRoot, recursive: true); } catch { /* ignore */ }
        }
    }

    [Fact]
    [Trait("CiShard", "metadata")]
    public void Pack_JrocCore_ContainsReadmeIconAndDiscoverabilityMetadata()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), "jroc-sdk-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempRoot);

        try
        {
            var repoRoot = FindRepoRoot();
            var feedDir = Path.Combine(tempRoot, "feed");
            Directory.CreateDirectory(feedDir);

            var packageVersion = PackLocalFeed(repoRoot, feedDir);
            var corePackagePath = Path.Combine(feedDir, $"Jroc.Core.{packageVersion}.nupkg");
            Assert.True(File.Exists(corePackagePath), $"Expected package was not produced: {corePackagePath}");

            var package = ReadPackedPackage(corePackagePath);

            AssertPackagePageMetadata(
                package,
                expectedId: "Jroc.Core",
                expectedDescription: "In-memory JavaScript-to-.NET compiler for .NET applications with runtime-supplied scripts.",
                expectedProjectUrl: "https://github.com/tomacox74/js2il/blob/master/docs/sdk/Index.md",
                requiredTags:
                [
                    "compiler",
                    "library",
                    "hosting"
                ],
                requiredReadmeLinks:
                [
                    "https://www.nuget.org/packages/jroc",
                    "https://www.nuget.org/packages/Jroc.Core",
                    "https://www.nuget.org/packages/Jroc.SDK",
                    "https://www.nuget.org/packages/Jroc.Runtime"
                ]);

            var dependencyIds = GetDependencyIds(package.Nuspec);
            Assert.Contains("Jroc.Runtime", dependencyIds, StringComparer.Ordinal);
        }
        finally
        {
            try { Directory.Delete(tempRoot, recursive: true); } catch { /* ignore */ }
        }
    }

    [Fact]
    [Trait("CiShard", "metadata")]
    public void Pack_JrocRuntime_ContainsReadmeIconAndDiscoverabilityMetadata()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), "jroc-sdk-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempRoot);

        try
        {
            var repoRoot = FindRepoRoot();
            var feedDir = Path.Combine(tempRoot, "feed");
            Directory.CreateDirectory(feedDir);

            var packageVersion = PackLocalFeed(repoRoot, feedDir);
            var runtimePackagePath = Path.Combine(feedDir, $"Jroc.Runtime.{packageVersion}.nupkg");
            Assert.True(File.Exists(runtimePackagePath), $"Expected package was not produced: {runtimePackagePath}");

            var package = ReadPackedPackage(runtimePackagePath);

            AssertPackagePageMetadata(
                package,
                expectedId: "Jroc.Runtime",
                expectedDescription: "Runtime support library for executing and hosting JROC-compiled assemblies from .NET.",
                expectedProjectUrl: "https://github.com/tomacox74/js2il/blob/master/docs/sdk/Index.md",
                requiredTags:
                [
                    "runtime",
                    "hosting"
                ],
                requiredReadmeLinks:
                [
                    "https://www.nuget.org/packages/jroc",
                    "https://www.nuget.org/packages/Jroc.Core",
                    "https://www.nuget.org/packages/Jroc.SDK",
                    "https://www.nuget.org/packages/Jroc.Runtime"
                ]);

            Assert.Contains("<PackageReference Include=\"Jroc.Runtime\" Version=\"VERSION\" />", package.ReadmeText, StringComparison.Ordinal);
            Assert.Contains("JavaScriptRuntime.dll", package.ReadmeText, StringComparison.Ordinal);
        }
        finally
        {
            try { Directory.Delete(tempRoot, recursive: true); } catch { /* ignore */ }
        }
    }

    [Theory]
    [InlineData("Jroc.Core", "3")]
    [InlineData("Jroc.Runtime", "42")]
    [Trait("CiShard", "build")]
    public void Build_PackedInMemoryReadmeExample_CompilesAndRuns(string packageId, string expectedOutput)
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), "jroc-sdk-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempRoot);

        try
        {
            var repoRoot = FindRepoRoot();
            var feedDir = Path.Combine(tempRoot, "feed");
            var projectDir = Path.Combine(tempRoot, "consumer");
            Directory.CreateDirectory(feedDir);
            Directory.CreateDirectory(projectDir);

            var packageVersion = PackLocalFeed(repoRoot, feedDir);
            var package = ReadPackedPackage(Path.Combine(feedDir, $"{packageId}.{packageVersion}.nupkg"));
            const string codeFence = "```csharp";
            var start = package.ReadmeText.IndexOf(codeFence, StringComparison.Ordinal);
            Assert.True(start >= 0, $"Expected a C# example in {packageId}'s packed README.");
            start += codeFence.Length;
            var end = package.ReadmeText.IndexOf("```", start, StringComparison.Ordinal);
            Assert.True(end > start, $"Expected a complete C# example in {packageId}'s packed README.");

            File.WriteAllText(Path.Combine(projectDir, "Program.cs"), package.ReadmeText[start..end]);
            File.WriteAllText(Path.Combine(projectDir, "ReadmeExample.csproj"), $$"""
                <Project Sdk="Microsoft.NET.Sdk">
                  <PropertyGroup>
                    <OutputType>Exe</OutputType>
                    <TargetFramework>net10.0</TargetFramework>
                    <ImplicitUsings>enable</ImplicitUsings>
                    <RestoreSources>{{feedDir}};https://api.nuget.org/v3/index.json</RestoreSources>
                  </PropertyGroup>
                  <ItemGroup>
                    <PackageReference Include="Jroc.Core" Version="{{packageVersion}}" />
                    <PackageReference Include="Jroc.Runtime" Version="{{packageVersion}}" />
                  </ItemGroup>
                </Project>
                """);

            var build = RunProcess("dotnet", "build ReadmeExample.csproj --nologo", projectDir, timeoutSeconds: 180);
            Assert.True(build.ExitCode == 0, $"README example build failed ({packageId}).\n{build.StdOut}\n{build.StdErr}");

            var run = RunProcess("dotnet", "bin/Debug/net10.0/ReadmeExample.dll", projectDir, timeoutSeconds: 120);
            Assert.True(run.ExitCode == 0, $"README example execution failed ({packageId}).\n{run.StdOut}\n{run.StdErr}");
            Assert.Equal(expectedOutput, run.StdOut.Trim());
        }
        finally
        {
            try { Directory.Delete(tempRoot, recursive: true); } catch { /* ignore */ }
        }
    }

    [Fact]
    [Trait("CiShard", "build")]
    public void Build_WithLocalJrocSdkPackage_CompilesRunsAndPublishesWithoutDirectRuntimeReference()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), "jroc-sdk-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempRoot);

        try
        {
            var repoRoot = FindRepoRoot();
            var feedDir = Path.Combine(tempRoot, "feed");
            var projectDir = Path.Combine(tempRoot, "consumer");
            Directory.CreateDirectory(feedDir);
            Directory.CreateDirectory(projectDir);

            var packageVersion = PackLocalFeed(repoRoot, feedDir);
            WriteConsumerProject(projectDir, feedDir, packageVersion);

            var build = RunProcess(
                fileName: "dotnet",
                arguments: "build Consumer.csproj --nologo --ignore-failed-sources",
                workingDirectory: projectDir,
                timeoutSeconds: 180);

            Assert.True(
                build.ExitCode == 0,
                $"dotnet build failed.{Environment.NewLine}STDOUT:{Environment.NewLine}{build.StdOut}{Environment.NewLine}STDERR:{Environment.NewLine}{build.StdErr}");

            var generatedDir = Path.Combine(projectDir, "obj", "jroc-custom", "HostedMathModule");
            var generatedAssemblyPath = Path.Combine(generatedDir, "HostedMathAssembly.dll");
            Assert.True(File.Exists(generatedAssemblyPath), $"Missing generated module dll in '{generatedDir}'.");
            Assert.True(File.Exists(Path.Combine(generatedDir, "HostedMathAssembly.runtimeconfig.json")), $"Missing generated runtimeconfig in '{generatedDir}'.");
            Assert.Equal("HostedMathAssembly", AssemblyName.GetAssemblyName(generatedAssemblyPath).Name);

            var targetDir = Path.Combine(projectDir, "bin", "Debug", "net10.0");
            Assert.True(File.Exists(Path.Combine(targetDir, "HostedMathAssembly.dll")), $"Missing referenced module dll in '{targetDir}'.");
            Assert.True(File.Exists(Path.Combine(targetDir, "JavaScriptRuntime.dll")), $"Missing transitive runtime dll in '{targetDir}'.");
            Assert.False(File.Exists(Path.Combine(targetDir, "Jroc.Compiler.dll")), $"Compiler implementation leaked into '{targetDir}'.");

            var run = RunProcess(
                fileName: "dotnet",
                arguments: "run --no-build --project Consumer.csproj --nologo",
                workingDirectory: projectDir,
                timeoutSeconds: 180);

            Assert.True(
                run.ExitCode == 0,
                $"dotnet run failed.{Environment.NewLine}STDOUT:{Environment.NewLine}{run.StdOut}{Environment.NewLine}STDERR:{Environment.NewLine}{run.StdErr}");

            var output = run.StdOut.Replace("\r", string.Empty, StringComparison.Ordinal);
            Assert.Contains("hasModuleId=True", output, StringComparison.Ordinal);
            Assert.Contains("version=1.2.3", output, StringComparison.Ordinal);
            Assert.Contains("sum=3", output, StringComparison.Ordinal);

            var publishDir = Path.Combine(projectDir, "publish");
            var publish = RunProcess(
                fileName: "dotnet",
                arguments: $"publish Consumer.csproj -c Debug --no-build --nologo -o \"{publishDir}\"",
                workingDirectory: projectDir,
                timeoutSeconds: 180);

            Assert.True(
                publish.ExitCode == 0,
                $"dotnet publish failed.{Environment.NewLine}STDOUT:{Environment.NewLine}{publish.StdOut}{Environment.NewLine}STDERR:{Environment.NewLine}{publish.StdErr}");
            Assert.True(File.Exists(Path.Combine(publishDir, "HostedMathAssembly.dll")));
            Assert.True(File.Exists(Path.Combine(publishDir, "HostedMathAssembly.pdb")));
            Assert.True(File.Exists(Path.Combine(publishDir, "JavaScriptRuntime.dll")));
            Assert.False(File.Exists(Path.Combine(publishDir, "Jroc.Compiler.dll")));

            var publishedRun = RunProcess(
                fileName: Path.Combine(publishDir, "Consumer"),
                arguments: string.Empty,
                workingDirectory: publishDir,
                timeoutSeconds: 180);
            Assert.True(
                publishedRun.ExitCode == 0,
                $"published consumer failed.{Environment.NewLine}STDOUT:{Environment.NewLine}{publishedRun.StdOut}{Environment.NewLine}STDERR:{Environment.NewLine}{publishedRun.StdErr}");
            Assert.Contains("sum=3", publishedRun.StdOut, StringComparison.Ordinal);

            using var assets = JsonDocument.Parse(File.ReadAllText(Path.Combine(projectDir, "obj", "project.assets.json")));
            var libraries = assets.RootElement.GetProperty("libraries").EnumerateObject().Select(property => property.Name).ToArray();
            Assert.Contains(libraries, name => name.StartsWith("Jroc.SDK/", StringComparison.Ordinal));
            Assert.Contains(libraries, name => name.StartsWith("Jroc.Runtime/", StringComparison.Ordinal));
            Assert.DoesNotContain(libraries, name => name.StartsWith("Jroc.Core/", StringComparison.Ordinal));
            var directDependencies = assets.RootElement
                .GetProperty("project")
                .GetProperty("frameworks")
                .GetProperty("net10.0")
                .GetProperty("dependencies");
            Assert.True(directDependencies.TryGetProperty("Jroc.SDK", out _));
            Assert.False(directDependencies.TryGetProperty("Jroc.Runtime", out _));
        }
        finally
        {
            try { Directory.Delete(tempRoot, recursive: true); } catch { /* ignore */ }
        }
    }

    [Fact]
    [Trait("CiShard", "runtime")]
    public void Build_WithMultipleJrocAssemblies_UsesOneTransitiveRuntimeForRunAndPublish()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), "jroc-sdk-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempRoot);

        try
        {
            var repoRoot = FindRepoRoot();
            var feedDir = Path.Combine(tempRoot, "feed");
            var projectDir = Path.Combine(tempRoot, "consumer");
            Directory.CreateDirectory(feedDir);
            Directory.CreateDirectory(projectDir);

            var packageVersion = PackLocalFeed(repoRoot, feedDir);
            WriteMultipleAssemblyConsumerProject(projectDir, feedDir, packageVersion);

            var publishDir = Path.Combine(projectDir, "publish");
            var publish = RunProcess(
                fileName: "dotnet",
                arguments: $"publish Consumer.csproj -c Release --nologo --ignore-failed-sources -o \"{publishDir}\"",
                workingDirectory: projectDir,
                timeoutSeconds: 180);

            Assert.True(
                publish.ExitCode == 0,
                $"dotnet publish failed.{Environment.NewLine}STDOUT:{Environment.NewLine}{publish.StdOut}{Environment.NewLine}STDERR:{Environment.NewLine}{publish.StdErr}");

            Assert.True(File.Exists(Path.Combine(publishDir, "FirstModule.dll")));
            Assert.True(File.Exists(Path.Combine(publishDir, "SecondModule.dll")));
            Assert.Single(Directory.GetFiles(publishDir, "JavaScriptRuntime.dll"));
            Assert.False(File.Exists(Path.Combine(publishDir, "Jroc.Compiler.dll")));

            var run = RunProcess(
                fileName: Path.Combine(publishDir, "Consumer"),
                arguments: string.Empty,
                workingDirectory: publishDir,
                timeoutSeconds: 180);
            Assert.True(
                run.ExitCode == 0,
                $"published consumer failed.{Environment.NewLine}STDOUT:{Environment.NewLine}{run.StdOut}{Environment.NewLine}STDERR:{Environment.NewLine}{run.StdErr}");
            Assert.Contains("total=42", run.StdOut, StringComparison.Ordinal);
        }
        finally
        {
            try { Directory.Delete(tempRoot, recursive: true); } catch { /* ignore */ }
        }
    }

    [Fact]
    [Trait("CiShard", "runtime")]
    public void Build_WithMissingOrIncompatibleRuntimeAsset_ReportsActionableSdkDiagnostic()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), "jroc-sdk-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempRoot);

        try
        {
            var repoRoot = FindRepoRoot();
            var feedDir = Path.Combine(tempRoot, "feed");
            var projectDir = Path.Combine(tempRoot, "consumer");
            Directory.CreateDirectory(feedDir);
            Directory.CreateDirectory(projectDir);

            var packageVersion = PackLocalFeed(repoRoot, feedDir);
            WriteDiagnosticConsumerProject(projectDir, feedDir, packageVersion);

            var restore = RunProcess(
                fileName: "dotnet",
                arguments: "restore Consumer.csproj --nologo --ignore-failed-sources",
                workingDirectory: projectDir,
                timeoutSeconds: 180);
            Assert.True(restore.ExitCode == 0, restore.StdOut + Environment.NewLine + restore.StdErr);

            var runtimePath = Directory.GetFiles(
                    Path.Combine(projectDir, "packages", "jroc.runtime"),
                    "JavaScriptRuntime.dll",
                    SearchOption.AllDirectories)
                .Single(path => path.Contains($"{Path.DirectorySeparatorChar}lib{Path.DirectorySeparatorChar}net10.0{Path.DirectorySeparatorChar}", StringComparison.Ordinal));
            var compatibleRuntime = File.ReadAllBytes(runtimePath);
            File.Delete(runtimePath);

            var missingBuild = RunProcess(
                fileName: "dotnet",
                arguments: "build Consumer.csproj --no-restore --nologo",
                workingDirectory: projectDir,
                timeoutSeconds: 180);
            Assert.NotEqual(0, missingBuild.ExitCode);
            Assert.Contains("JROCSDK1001", missingBuild.StdOut + missingBuild.StdErr, StringComparison.Ordinal);
            Assert.Contains("no compatible runtime reference was resolved", missingBuild.StdOut + missingBuild.StdErr, StringComparison.OrdinalIgnoreCase);

            File.WriteAllBytes(runtimePath, compatibleRuntime);
            var incompatibleDir = Path.Combine(tempRoot, "incompatible-runtime");
            Directory.CreateDirectory(incompatibleDir);
            File.WriteAllText(
                Path.Combine(incompatibleDir, "IncompatibleRuntime.csproj"),
                """
                    <Project Sdk="Microsoft.NET.Sdk">
                      <PropertyGroup>
                        <TargetFramework>net10.0</TargetFramework>
                        <AssemblyName>JavaScriptRuntime</AssemblyName>
                        <AssemblyVersion>99.0.0.0</AssemblyVersion>
                      </PropertyGroup>
                    </Project>
                    """);
            File.WriteAllText(Path.Combine(incompatibleDir, "Placeholder.cs"), "public sealed class Placeholder;");
            var incompatibleBuild = RunProcess(
                fileName: "dotnet",
                arguments: "build IncompatibleRuntime.csproj -c Release --nologo",
                workingDirectory: incompatibleDir,
                timeoutSeconds: 180);
            Assert.True(
                incompatibleBuild.ExitCode == 0,
                $"incompatible runtime build failed.{Environment.NewLine}{incompatibleBuild.StdOut}{Environment.NewLine}{incompatibleBuild.StdErr}");
            File.Copy(
                Path.Combine(incompatibleDir, "bin", "Release", "net10.0", "JavaScriptRuntime.dll"),
                runtimePath,
                overwrite: true);

            var mismatchedBuild = RunProcess(
                fileName: "dotnet",
                arguments: "build Consumer.csproj --no-restore --nologo",
                workingDirectory: projectDir,
                timeoutSeconds: 180);
            Assert.NotEqual(0, mismatchedBuild.ExitCode);
            Assert.Contains("JROCSDK1002", mismatchedBuild.StdOut + mismatchedBuild.StdErr, StringComparison.Ordinal);
            Assert.Contains("Align the Jroc.SDK and Jroc.Runtime package versions", mismatchedBuild.StdOut + mismatchedBuild.StdErr, StringComparison.Ordinal);
        }
        finally
        {
            try { Directory.Delete(tempRoot, recursive: true); } catch { /* ignore */ }
        }
    }

    [Fact]
    [Trait("CiShard", "build")]
    public void Build_WithLocalJrocSdkPackage_CompilesPackageEntrypointByModuleId()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), "jroc-sdk-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempRoot);

        try
        {
            var repoRoot = FindRepoRoot();
            var feedDir = Path.Combine(tempRoot, "feed");
            var projectDir = Path.Combine(tempRoot, "consumer");
            Directory.CreateDirectory(feedDir);
            Directory.CreateDirectory(projectDir);

            var packageVersion = PackLocalFeed(repoRoot, feedDir);
            WriteModuleIdConsumerProject(projectDir, feedDir, packageVersion);

            var build = RunProcess(
                fileName: "dotnet",
                arguments: "build Consumer.csproj --nologo --ignore-failed-sources",
                workingDirectory: projectDir,
                timeoutSeconds: 180);

            Assert.True(
                build.ExitCode == 0,
                $"dotnet build failed.{Environment.NewLine}STDOUT:{Environment.NewLine}{build.StdOut}{Environment.NewLine}STDERR:{Environment.NewLine}{build.StdErr}");

            var generatedDir = Path.Combine(projectDir, "obj", "jroc-custom", "pkg");
            var generatedAssemblyPath = Path.Combine(generatedDir, "scope.pkg.dll");
            Assert.True(File.Exists(generatedAssemblyPath), $"Missing generated package module dll in '{generatedDir}'.");
            Assert.True(File.Exists(Path.Combine(generatedDir, "scope.pkg.runtimeconfig.json")), $"Missing generated package runtimeconfig in '{generatedDir}'.");
            Assert.Equal("scope.pkg", AssemblyName.GetAssemblyName(generatedAssemblyPath).Name);

            var targetDir = Path.Combine(projectDir, "bin", "Debug", "net10.0");
            Assert.True(File.Exists(Path.Combine(targetDir, "scope.pkg.dll")), $"Missing copied package module dll in '{targetDir}'.");

            var run = RunProcess(
                fileName: "dotnet",
                arguments: "run --no-build --project Consumer.csproj --nologo",
                workingDirectory: projectDir,
                timeoutSeconds: 180);

            Assert.True(
                run.ExitCode == 0,
                $"dotnet run failed.{Environment.NewLine}STDOUT:{Environment.NewLine}{run.StdOut}{Environment.NewLine}STDERR:{Environment.NewLine}{run.StdErr}");

            var output = run.StdOut.Replace("\r", string.Empty, StringComparison.Ordinal);
            Assert.Contains("hasModuleId=True", output, StringComparison.Ordinal);
            Assert.Contains("value=42", output, StringComparison.Ordinal);
            Assert.Contains("message=hello from package", output, StringComparison.Ordinal);
        }
        finally
        {
            try { Directory.Delete(tempRoot, recursive: true); } catch { /* ignore */ }
        }
    }

    [Fact]
    [Trait("CiShard", "samples")]
    public void Build_ExtractedBasicSample_WithLocalJrocSdkPackage_CompilesAndRuns()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), "jroc-sdk-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempRoot);

        try
        {
            var repoRoot = FindRepoRoot();
            var candidateFeed = Environment.GetEnvironmentVariable("JROC_SDK_TEST_FEED");
            var candidateVersion = Environment.GetEnvironmentVariable("JROC_SDK_TEST_PACKAGE_VERSION");
            Assert.True((candidateFeed == null) == (candidateVersion == null),
                "JROC_SDK_TEST_FEED and JROC_SDK_TEST_PACKAGE_VERSION must be provided together.");
            var feedDir = candidateFeed ?? Path.Combine(tempRoot, "feed");
            var extractDir = Path.Combine(tempRoot, "sdk-package");
            Assert.True(candidateFeed == null || Directory.Exists(candidateFeed), $"Candidate feed is missing: {candidateFeed}");
            if (candidateFeed == null)
            {
                Directory.CreateDirectory(feedDir);
            }

            var packageVersion = candidateVersion ?? PackLocalFeed(repoRoot, feedDir);
            if (candidateFeed != null)
            {
                AssertCoordinatedPackageFeed(feedDir, packageVersion);
            }
            outputHelper.WriteLine($"Candidate feed: {feedDir}; package version: {packageVersion}");
            var sdkPackagePath = Path.Combine(feedDir, $"Jroc.SDK.{packageVersion}.nupkg");
            Assert.True(File.Exists(sdkPackagePath), $"Expected package was not produced: {sdkPackagePath}");

            var dotnet10 = Environment.GetEnvironmentVariable("JROC_SDK_TEST_DOTNET10") ?? "dotnet";
            var dotnet11 = Environment.GetEnvironmentVariable("JROC_SDK_TEST_DOTNET11");
            var scenarios = new List<(string BuildDotnet, string RuntimeDotnet, string TargetFramework)>
            {
                (dotnet10, dotnet10, "net10.0")
            };
            if (dotnet11 != null)
            {
                scenarios.Add((dotnet11, dotnet10, "net10.0"));
                scenarios.Add((dotnet11, dotnet11, "net11.0"));
            }

            var inheritedFallbackDir = Path.Combine(tempRoot, "inherited-fallback");
            Directory.CreateDirectory(inheritedFallbackDir);
            new XDocument(
                new XElement("configuration",
                    new XElement("fallbackPackageFolders",
                        new XElement("add",
                            new XAttribute("key", "inherited-test-folder"),
                            new XAttribute("value", inheritedFallbackDir)))))
                .Save(Path.Combine(tempRoot, "NuGet.Config"));

            for (var scenarioIndex = 0; scenarioIndex < scenarios.Count; scenarioIndex++)
            {
                var (buildDotnet, runtimeDotnet, targetFramework) = scenarios[scenarioIndex];
                // VSTest inherits MSBuild's SDK resolver overrides from the test build.
                var consumerEnvironment = new Dictionary<string, string?>
                {
                    ["MSBuildSDKsPath"] = null,
                    ["MSBUILD_EXE_PATH"] = null,
                    ["MSBuildExtensionsPath"] = null,
                    ["DOTNET_MSBUILD_SDK_RESOLVER_CLI_DIR"] = null,
                    ["DOTNET_MSBUILD_SDK_RESOLVER_SDKS_DIR"] = null,
                    ["DOTNET_MSBUILD_SDK_RESOLVER_SDKS_VER"] = null
                };
                var scenarioDir = Path.Combine(extractDir, $"scenario-{scenarioIndex}");
                ZipFile.ExtractToDirectory(sdkPackagePath, scenarioDir);
                WriteNuGetConfig(scenarioDir, feedDir);
                if (candidateFeed != null)
                {
                    var configPath = Path.Combine(scenarioDir, "NuGet.Config");
                    var config = XDocument.Load(configPath);
                    config.Descendants("add").Where(element => (string?)element.Attribute("key") == "nuget.org").Remove();
                    config.Save(configPath);
                }
                var packagesDir = Path.Combine(scenarioDir, "packages");
                consumerEnvironment["NUGET_PACKAGES"] = packagesDir;
                consumerEnvironment["DOTNET_CLI_HOME"] = Path.Combine(scenarioDir, "cli-home");
                consumerEnvironment["DOTNET_MULTILEVEL_LOOKUP"] = "0";
                foreach (var name in Environment.GetEnvironmentVariables().Keys.Cast<string>()
                    .Where(name => name.StartsWith("DOTNET_ROLL_FORWARD", StringComparison.Ordinal)))
                {
                    consumerEnvironment[name] = null;
                }
                if (Path.IsPathRooted(buildDotnet))
                {
                    consumerEnvironment["DOTNET_ROOT"] = Path.GetDirectoryName(buildDotnet);
                    consumerEnvironment["DOTNET_ROOT_X64"] = Path.GetDirectoryName(buildDotnet);
                }
                var hostDir = Path.Combine(scenarioDir, "samples", "Basic", "host");
                var projectPath = Path.Combine(hostDir, "Basic.csproj");
                var project = XDocument.Load(projectPath);
                Assert.Single(project.Descendants("TargetFramework")).Value = targetFramework;
                project.Save(projectPath);
                var frameworkMajor = targetFramework switch
                {
                    "net10.0" => 10,
                    "net11.0" => 11,
                    _ => throw new InvalidOperationException($"Unsupported test target framework '{targetFramework}'.")
                };
                var sdkVersion = RunProcess(buildDotnet, "--version", hostDir, 30, consumerEnvironment);
                var sdkVersions = RunProcess(buildDotnet, "--list-sdks", hostDir, 30, consumerEnvironment);
                var buildRuntimes = RunProcess(buildDotnet, "--list-runtimes", hostDir, 30, consumerEnvironment);
                var runtimeVersions = RunProcess(runtimeDotnet, "--list-runtimes", hostDir, 30, consumerEnvironment);
                Assert.Equal(0, sdkVersion.ExitCode);
                Assert.Equal(0, sdkVersions.ExitCode);
                Assert.Equal(0, buildRuntimes.ExitCode);
                Assert.Equal(0, runtimeVersions.ExitCode);
                var resolvedSdk = RunProcess(buildDotnet,
                    "msbuild Basic.csproj --nologo -getProperty:NETCoreSdkVersion",
                    hostDir, 30, consumerEnvironment);
                Assert.Equal(0, resolvedSdk.ExitCode);
                Assert.Equal(sdkVersion.StdOut.Trim(), resolvedSdk.StdOut.Trim());
                var evidence = $"Package version: {packageVersion}; build SDK: {sdkVersion.StdOut.Trim()}; host target: {targetFramework}; build SDKs:{Environment.NewLine}{sdkVersions.StdOut}build runtimes:{Environment.NewLine}{buildRuntimes.StdOut}execution runtimes:{Environment.NewLine}{runtimeVersions.StdOut}";
                outputHelper.WriteLine(evidence);
                if (dotnet11 != null)
                {
                    var buildMajor = buildDotnet == dotnet11 ? 11 : 10;
                    Assert.Matches($"^{buildMajor}\\.\\d+\\.\\d+$", sdkVersion.StdOut.Trim());
                    Assert.All(sdkVersions.StdOut.Split('\n', StringSplitOptions.RemoveEmptyEntries),
                        line => Assert.StartsWith($"{buildMajor}.", line));
                    var buildCoreRuntimes = buildRuntimes.StdOut.Split('\n')
                        .Where(line => line.StartsWith("Microsoft.NETCore.App ", StringComparison.Ordinal)).ToArray();
                    Assert.NotEmpty(buildCoreRuntimes);
                    Assert.All(buildCoreRuntimes, line => Assert.StartsWith($"Microsoft.NETCore.App {buildMajor}.", line));
                    var coreRuntimes = runtimeVersions.StdOut.Split('\n')
                        .Where(line => line.StartsWith("Microsoft.NETCore.App ", StringComparison.Ordinal)).ToArray();
                    Assert.NotEmpty(coreRuntimes);
                    Assert.All(coreRuntimes, line => Assert.StartsWith($"Microsoft.NETCore.App {frameworkMajor}.", line));
                }

                var build = RunProcess(
                    fileName: buildDotnet,
                    arguments: $"build Basic.csproj -c Release --nologo -p:JrocPackageVersion={packageVersion}",
                    workingDirectory: hostDir,
                    timeoutSeconds: 180,
                    environmentVariables: consumerEnvironment);

                Assert.True(
                    build.ExitCode == 0,
                    $"{evidence}{Environment.NewLine}dotnet build failed.{Environment.NewLine}STDOUT:{Environment.NewLine}{build.StdOut}{Environment.NewLine}STDERR:{Environment.NewLine}{build.StdErr}");
                Assert.DoesNotContain("MSB3277", build.StdOut + build.StdErr, StringComparison.Ordinal);
                Assert.DoesNotContain("CS1705", build.StdOut + build.StdErr, StringComparison.Ordinal);
                var assetsPath = Path.Combine(hostDir, "obj", "project.assets.json");
                using (var assets = JsonDocument.Parse(File.ReadAllText(assetsPath)))
                {
                    foreach (var id in new[] { "Jroc.SDK", "Jroc.Runtime" })
                    {
                        Assert.True(assets.RootElement.GetProperty("libraries").TryGetProperty($"{id}/{packageVersion}", out _),
                            $"Consumer did not resolve candidate {id}/{packageVersion}.");
                        Assert.True(File.Exists(Path.Combine(packagesDir, id.ToLowerInvariant(), packageVersion, ".nupkg.metadata")),
                            $"Consumer did not restore {id}/{packageVersion} into its fresh package store.");
                    }
                    Assert.Equal(Path.GetFullPath(packagesDir),
                        Path.GetFullPath(Assert.Single(assets.RootElement.GetProperty("packageFolders").EnumerateObject()).Name));
                }

                var generatedDir = Path.Combine(hostDir, "obj", "Release", targetFramework, "jroc", "HostedMathModule");
                Assert.True(File.Exists(Path.Combine(generatedDir, "HostedMathModule.dll")), $"Missing generated module dll in '{generatedDir}'.");
                Assert.False(Directory.Exists(Path.Combine(hostDir, "jroc")), $"Expected generated outputs to stay under obj, but found '{Path.Combine(hostDir, "jroc")}'.");
                using (var pe = new PEReader(File.OpenRead(Path.Combine(generatedDir, "HostedMathModule.dll"))))
                {
                    var metadata = pe.GetMetadataReader();
                    var systemRuntime = Assert.Single(metadata.AssemblyReferences.Select(metadata.GetAssemblyReference),
                        reference => metadata.GetString(reference.Name) == "System.Runtime");
                    outputHelper.WriteLine($"Generated System.Runtime reference: {systemRuntime.Version}");
                    Assert.Equal(new Version(frameworkMajor, 0, 0, 0), systemRuntime.Version);
                }
                using (var runtimeConfig = JsonDocument.Parse(File.ReadAllText(Path.Combine(generatedDir, "HostedMathModule.runtimeconfig.json"))))
                {
                    var options = runtimeConfig.RootElement.GetProperty("runtimeOptions");
                    Assert.Equal(targetFramework, options.GetProperty("tfm").GetString());
                    Assert.Equal($"{frameworkMajor}.0.0", options.GetProperty("framework").GetProperty("version").GetString());
                }

                var run = RunProcess(
                    fileName: runtimeDotnet,
                    arguments: $"\"{Path.Combine(hostDir, "bin", "Release", targetFramework, "Basic.dll")}\"",
                    workingDirectory: hostDir,
                    timeoutSeconds: 180,
                    environmentVariables: new Dictionary<string, string?>(consumerEnvironment)
                    {
                        ["DOTNET_ROOT"] = Path.IsPathRooted(runtimeDotnet) ? Path.GetDirectoryName(runtimeDotnet) : null,
                        ["DOTNET_ROOT_X64"] = Path.IsPathRooted(runtimeDotnet) ? Path.GetDirectoryName(runtimeDotnet) : null
                    });

                Assert.True(
                    run.ExitCode == 0,
                    $"{evidence}{Environment.NewLine}dotnet execution failed.{Environment.NewLine}STDOUT:{Environment.NewLine}{run.StdOut}{Environment.NewLine}STDERR:{Environment.NewLine}{run.StdErr}");

                var output = run.StdOut.Replace("\r", string.Empty, StringComparison.Ordinal);
                Assert.Contains("version=1.0.0\n", output, StringComparison.Ordinal);
                Assert.Contains("1+2=3\n", output, StringComparison.Ordinal);
                var evidenceRoot = Environment.GetEnvironmentVariable("JROC_SDK_TEST_EVIDENCE");
                if (evidenceRoot != null)
                {
                    var evidenceDir = Path.Combine(evidenceRoot, $"scenario-{scenarioIndex}");
                    Directory.CreateDirectory(evidenceDir);
                    File.WriteAllText(Path.Combine(evidenceDir, "environment.txt"), evidence);
                    File.WriteAllText(Path.Combine(evidenceDir, "build.log"), build.StdOut + build.StdErr);
                    File.WriteAllText(Path.Combine(evidenceDir, "run.log"), run.StdOut + run.StdErr);
                    File.Copy(assetsPath, Path.Combine(evidenceDir, "project.assets.json"));
                    File.Copy(Path.Combine(generatedDir, "HostedMathModule.runtimeconfig.json"),
                        Path.Combine(evidenceDir, "HostedMathModule.runtimeconfig.json"));
                    File.Copy(Path.Combine(generatedDir, "HostedMathModule.dll"), Path.Combine(evidenceDir, "HostedMathModule.dll"));
                }
            }
        }
        finally
        {
            try { Directory.Delete(tempRoot, recursive: true); } catch { /* ignore */ }
        }
    }

    [Fact]
    [Trait("CiShard", "samples")]
    public void Build_ExtractedTypedSample_WithLocalJrocSdkPackage_CompilesAndRuns()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), "jroc-sdk-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempRoot);

        try
        {
            var repoRoot = FindRepoRoot();
            var feedDir = Path.Combine(tempRoot, "feed");
            var extractDir = Path.Combine(tempRoot, "sdk-package");
            Directory.CreateDirectory(feedDir);

            var packageVersion = PackLocalFeed(repoRoot, feedDir);
            var sdkPackagePath = Path.Combine(feedDir, $"Jroc.SDK.{packageVersion}.nupkg");
            Assert.True(File.Exists(sdkPackagePath), $"Expected package was not produced: {sdkPackagePath}");

            ZipFile.ExtractToDirectory(sdkPackagePath, extractDir);
            WriteNuGetConfig(extractDir, feedDir);

            var hostDir = Path.Combine(extractDir, "samples", "Typed", "host");
            var build = RunProcess(
                fileName: "dotnet",
                arguments: $"build Typed.csproj -c Release --nologo --ignore-failed-sources -p:JrocPackageVersion={packageVersion}",
                workingDirectory: hostDir,
                timeoutSeconds: 180);

            Assert.True(
                build.ExitCode == 0,
                $"dotnet build failed.{Environment.NewLine}STDOUT:{Environment.NewLine}{build.StdOut}{Environment.NewLine}STDERR:{Environment.NewLine}{build.StdErr}");

            var generatedDir = Path.Combine(hostDir, "obj", "Release", "net10.0", "jroc", "HostedCounterModule");
            Assert.True(File.Exists(Path.Combine(generatedDir, "HostedCounterModule.dll")), $"Missing generated module dll in '{generatedDir}'.");

            var run = RunProcess(
                fileName: "dotnet",
                arguments: $"run --project Typed.csproj -c Release --no-build --nologo -p:JrocPackageVersion={packageVersion}",
                workingDirectory: hostDir,
                timeoutSeconds: 180);

            Assert.True(
                run.ExitCode == 0,
                $"dotnet run failed.{Environment.NewLine}STDOUT:{Environment.NewLine}{run.StdOut}{Environment.NewLine}STDERR:{Environment.NewLine}{run.StdErr}");

            var output = run.StdOut.Replace("\r", string.Empty, StringComparison.Ordinal);
            Assert.Contains("version=1.2.3\n", output, StringComparison.Ordinal);
            Assert.Contains("add(1,2)=3\n", output, StringComparison.Ordinal);
            Assert.Contains("counter.add(5)=15\n", output, StringComparison.Ordinal);
            Assert.Contains("counter.value=15\n", output, StringComparison.Ordinal);
            Assert.Contains("addAsync(1,2)=3\n", output, StringComparison.Ordinal);
            Assert.Contains("created.add(1)=3\n", output, StringComparison.Ordinal);
        }
        finally
        {
            try { Directory.Delete(tempRoot, recursive: true); } catch { /* ignore */ }
        }
    }

    [Fact]
    [Trait("CiShard", "npm-samples")]
    public void Build_ExtractedNpmSamples_WithLocalJrocSdkPackage_CompileAndRun()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), "jroc-sdk-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempRoot);

        try
        {
            var repoRoot = FindRepoRoot();
            var feedDir = Path.Combine(tempRoot, "feed");
            var extractDir = Path.Combine(tempRoot, "sdk-package");
            Directory.CreateDirectory(feedDir);

            var packageVersion = PackLocalFeed(repoRoot, feedDir);
            var sdkPackagePath = Path.Combine(feedDir, $"Jroc.SDK.{packageVersion}.nupkg");
            Assert.True(File.Exists(sdkPackagePath), $"Expected package was not produced: {sdkPackagePath}");

            ZipFile.ExtractToDirectory(sdkPackagePath, extractDir);
            WriteNuGetConfig(extractDir, feedDir);

            var samples = new[]
            {
                (
                    Directory: Path.Combine(extractDir, "samples", "Picocolors"),
                    Project: "Picocolors.csproj",
                    Expected: new[] { "red=", "green=", "yellow=", "cyan=", "bold=", "done" }),
                (
                    Directory: Path.Combine(extractDir, "samples", "NpmRunAll2"),
                    Project: "NpmRunAll2.csproj",
                    Expected: new[] { "=== task headers ===", "> build", "=== pattern matching ===", "test:unit,test:integration,test:e2e", "done" }),
                (
                    Directory: Path.Combine(extractDir, "samples", "Domino"),
                    Project: "Domino.csproj",
                    Expected: new[] { "title=JROC Domino Sample", "elements=12", "links=2" })
            };

            foreach (var sample in samples)
            {
                var build = RunProcess(
                    fileName: "dotnet",
                    arguments: $"build {sample.Project} -c Release --nologo --ignore-failed-sources -p:JrocPackageVersion={packageVersion}",
                    workingDirectory: sample.Directory,
                    timeoutSeconds: 600);

                Assert.True(
                    build.ExitCode == 0,
                    $"{sample.Project} build failed.{Environment.NewLine}STDOUT:{Environment.NewLine}{build.StdOut}{Environment.NewLine}STDERR:{Environment.NewLine}{build.StdErr}");

                var run = RunProcess(
                    fileName: "dotnet",
                    arguments: $"run --project {sample.Project} -c Release --no-build --nologo -p:JrocPackageVersion={packageVersion}",
                    workingDirectory: sample.Directory,
                    timeoutSeconds: 180);

                Assert.True(
                    run.ExitCode == 0,
                    $"{sample.Project} run failed.{Environment.NewLine}STDOUT:{Environment.NewLine}{run.StdOut}{Environment.NewLine}STDERR:{Environment.NewLine}{run.StdErr}");

                foreach (var expected in sample.Expected)
                {
                    Assert.Contains(expected, run.StdOut, StringComparison.Ordinal);
                }
            }

            var dominoDirectory = Path.Combine(extractDir, "samples", "Domino");
            var missingHtmlPath = Path.Combine(dominoDirectory, "missing-sample.html");
            var diagnosticRun = RunProcess(
                fileName: "dotnet",
                arguments: $"run --project Domino.csproj -c Release --no-build --nologo -p:JrocPackageVersion={packageVersion}",
                workingDirectory: dominoDirectory,
                timeoutSeconds: 180,
                environmentVariables: new Dictionary<string, string?>
                {
                    ["JROC_DOMINO_DIAG"] = "1",
                    ["JROC_DOMINO_HTML_PATH"] = missingHtmlPath
                });
            Assert.NotEqual(0, diagnosticRun.ExitCode);
            Assert.Contains("[diag] Domino failure", diagnosticRun.StdOut, StringComparison.Ordinal);
            Assert.Contains("missing-sample.html", diagnosticRun.StdOut + diagnosticRun.StdErr, StringComparison.Ordinal);
        }
        finally
        {
            try { Directory.Delete(tempRoot, recursive: true); } catch { /* ignore */ }
        }
    }

    [Fact]
    [Trait("CiShard", "metadata")]
    public void ShippingSampleSources_UseSupportedFacadePatterns()
    {
        var repoRoot = FindRepoRoot();
        var basic = File.ReadAllText(Path.Combine(repoRoot, "samples", "Basic", "host", "Program.cs"));
        var typed = File.ReadAllText(Path.Combine(repoRoot, "samples", "Typed", "host", "Program.cs"));
        var picocolors = File.ReadAllText(Path.Combine(repoRoot, "samples", "Picocolors", "Program.cs"));
        var npmRunAll2 = File.ReadAllText(Path.Combine(repoRoot, "samples", "NpmRunAll2", "Program.cs"));
        var domino = File.ReadAllText(Path.Combine(repoRoot, "samples", "Domino", "Program.cs"));

        Assert.Contains("HostedMathModule.Import()", basic, StringComparison.Ordinal);
        Assert.Contains("HostedCounterModule.Import()", typed, StringComparison.Ordinal);
        Assert.Contains("await exports.AddAsync", typed, StringComparison.Ordinal);
        Assert.Contains("exports.Counter.Construct", typed, StringComparison.Ordinal);
        Assert.Contains("picocolors.Import()", picocolors, StringComparison.Ordinal);
        Assert.Contains("mixmark_io_domino.Import()", domino, StringComparison.Ordinal);

        foreach (var source in new[] { basic, typed, picocolors, npmRunAll2, domino })
        {
            Assert.DoesNotContain("JsEngine", source, StringComparison.Ordinal);
            Assert.DoesNotContain("Jroc.Runtime", source, StringComparison.Ordinal);
            Assert.DoesNotContain("dynamic", source, StringComparison.Ordinal);
            Assert.DoesNotContain("Convert.", source, StringComparison.Ordinal);
            Assert.DoesNotContain("Assembly.Load", source, StringComparison.Ordinal);
        }

        Assert.Contains("NpmRunAll2Module.Import()", npmRunAll2, StringComparison.Ordinal);
        Assert.False(File.Exists(Path.Combine(repoRoot, "samples", "Picocolors", "index.js")));
    }

    private static void WriteConsumerProject(string projectDir, string feedDir, string packageVersion)
    {
        WriteNuGetConfig(projectDir, feedDir);

        File.WriteAllText(
            Path.Combine(projectDir, "Consumer.csproj"),
            $$"""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <OutputType>Exe</OutputType>
                <TargetFramework>net10.0</TargetFramework>
                <ImplicitUsings>enable</ImplicitUsings>
                <Nullable>enable</Nullable>
                <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
              </PropertyGroup>

              <ItemGroup>
                <PackageReference Include="Jroc.SDK" Version="{{packageVersion}}" />
                <JrocCompile Include="JavaScript\HostedMathModule.js"
                              OutputDirectory="$(BaseIntermediateOutputPath)\jroc-custom\HostedMathModule"
                              AssemblyName="HostedMathAssembly"
                              RootModuleId="sample.math" />
              </ItemGroup>
            </Project>
            """);

        Directory.CreateDirectory(Path.Combine(projectDir, "JavaScript"));

        File.WriteAllText(
            Path.Combine(projectDir, "JavaScript", "HostedMathModule.js"),
            """
            "use strict";
            module.exports = {
              version: "1.2.3",
              add(a, b) {
                return a + b;
              }
            };
            """);

        File.WriteAllText(
            Path.Combine(projectDir, "Program.cs"),
            """
            using System.Linq;
            using Jroc.Runtime;

            var moduleIds = JsEngine.GetModuleIds(typeof(HostedMathAssembly).Assembly);
            Console.WriteLine($"hasModuleId={moduleIds.Contains("sample.math", StringComparer.Ordinal)}");

            using var exports = HostedMathAssembly.Import();
            Console.WriteLine($"version={exports.Version}");
            Console.WriteLine($"sum={exports.Add(1, 2)}");
            """);
    }

    private static void WriteMultipleAssemblyConsumerProject(string projectDir, string feedDir, string packageVersion)
    {
        WriteNuGetConfig(projectDir, feedDir);
        Directory.CreateDirectory(Path.Combine(projectDir, "JavaScript"));

        File.WriteAllText(
            Path.Combine(projectDir, "Consumer.csproj"),
            $$"""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <OutputType>Exe</OutputType>
                <TargetFramework>net10.0</TargetFramework>
                <ImplicitUsings>enable</ImplicitUsings>
              </PropertyGroup>
              <ItemGroup>
                <PackageReference Include="Jroc.SDK" Version="{{packageVersion}}" />
                <JrocCompile Include="JavaScript\first.js" AssemblyName="FirstModule" />
                <JrocCompile Include="JavaScript\second.js" AssemblyName="SecondModule" />
              </ItemGroup>
            </Project>
            """);
        File.WriteAllText(Path.Combine(projectDir, "JavaScript", "first.js"), "module.exports = { value: 20 };");
        File.WriteAllText(Path.Combine(projectDir, "JavaScript", "second.js"), "module.exports = { value: 22 };");
        File.WriteAllText(
            Path.Combine(projectDir, "Program.cs"),
            """
            using var first = FirstModule.Import();
            using var second = SecondModule.Import();
            Console.WriteLine($"total={first.Value + second.Value}");
            """);
    }

    private static void WriteDiagnosticConsumerProject(string projectDir, string feedDir, string packageVersion)
    {
        WriteNuGetConfig(projectDir, feedDir);
        Directory.CreateDirectory(Path.Combine(projectDir, "JavaScript"));

        File.WriteAllText(
            Path.Combine(projectDir, "Consumer.csproj"),
            $$"""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <OutputType>Exe</OutputType>
                <TargetFramework>net10.0</TargetFramework>
                <RestorePackagesPath>$(MSBuildProjectDirectory)\packages</RestorePackagesPath>
              </PropertyGroup>
              <ItemGroup>
                <PackageReference Include="Jroc.SDK" Version="{{packageVersion}}" />
                <JrocCompile Include="JavaScript\module.js" AssemblyName="DiagnosticModule" />
              </ItemGroup>
            </Project>
            """);
        File.WriteAllText(Path.Combine(projectDir, "JavaScript", "module.js"), "module.exports = { value: 42 };");
        File.WriteAllText(Path.Combine(projectDir, "Program.cs"), "using var exports = DiagnosticModule.Import();");
    }

    private static void WriteModuleIdConsumerProject(string projectDir, string feedDir, string packageVersion)
    {
        WriteNuGetConfig(projectDir, feedDir);

        var packageRoot = Path.Combine(projectDir, "node_modules", "@scope", "pkg");
        Directory.CreateDirectory(Path.Combine(packageRoot, "lib"));

        File.WriteAllText(
            Path.Combine(packageRoot, "package.json"),
            """
            {
              "name": "@scope/pkg",
              "main": "lib/index.js"
            }
            """);

        File.WriteAllText(
            Path.Combine(packageRoot, "lib", "index.js"),
            """
            "use strict";
            module.exports = {
              value: 42,
              message: "hello from package"
            };
            """);

        File.WriteAllText(
            Path.Combine(projectDir, "Consumer.csproj"),
            $$"""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <OutputType>Exe</OutputType>
                <TargetFramework>net10.0</TargetFramework>
                <ImplicitUsings>enable</ImplicitUsings>
                <Nullable>enable</Nullable>
                <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
              </PropertyGroup>

              <ItemGroup>
                <PackageReference Include="Jroc.SDK" Version="{{packageVersion}}" />

                <JrocCompile Include="@scope/pkg"
                              OutputDirectory="$(BaseIntermediateOutputPath)\jroc-custom\pkg"
                              CopyToOutputDirectory="true" />
              </ItemGroup>
            </Project>
            """);

        File.WriteAllText(
            Path.Combine(projectDir, "Program.cs"),
            """
            using System.Linq;
            using System.Reflection;
            using Jroc.Runtime;

            var compiledModulePath = Path.Combine(AppContext.BaseDirectory, "scope.pkg.dll");
            var asm = Assembly.LoadFrom(compiledModulePath);
            var moduleIds = JsEngine.GetModuleIds(asm);
            Console.WriteLine($"hasModuleId={moduleIds.Contains("@scope/pkg")}");

            using dynamic exports = JsEngine.LoadModule(asm, moduleId: "@scope/pkg");
            Console.WriteLine($"value={exports.value}");
            Console.WriteLine($"message={exports.message}");
            """);
    }

    private static void WriteNuGetConfig(string directory, string feedDir)
    {
        File.WriteAllText(
            Path.Combine(directory, "NuGet.Config"),
            $$"""
            <?xml version="1.0" encoding="utf-8"?>
            <configuration>
              <packageSources>
                <clear />
                <add key="local" value="{{feedDir}}" />
                <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
              </packageSources>
              <fallbackPackageFolders>
                <clear />
              </fallbackPackageFolders>
            </configuration>
            """);
    }

    private static string PackLocalFeed(string repoRoot, string feedDir, bool continuousIntegrationBuild = false)
    {
        var packageVersion = CreateLocalTestPackageVersion(ReadPackageVersion(Path.Combine(repoRoot, "src", "Jroc.SDK", "Jroc.SDK.csproj")));

        foreach (var relativeProjectPath in new[]
                 {
                      Path.Combine("src", "JavaScriptRuntime", "JavaScriptRuntime.csproj"),
                      Path.Combine("src", "Jroc.Core", "Jroc.Core.csproj"),
                      Path.Combine("src", "Jroc.SDK", "Jroc.SDK.csproj")
                   })
        {
            PackProject(repoRoot, relativeProjectPath, feedDir, packageVersion, continuousIntegrationBuild);
        }

        return packageVersion;
    }

    private static void AssertCoordinatedPackageFeed(string feedDir, string packageVersion)
    {
        foreach (var id in new[] { "jroc", "Jroc.Core", "Jroc.Runtime", "Jroc.SDK" })
        {
            var package = ReadPackedPackage(Path.Combine(feedDir, $"{id}.{packageVersion}.nupkg"));
            Assert.Equal(id, GetMetadataValue(package.Nuspec, "id"));
            Assert.Equal(packageVersion, GetMetadataValue(package.Nuspec, "version"));
            XNamespace ns = package.Nuspec.Root!.Name.Namespace;
            var sourceSha = Environment.GetEnvironmentVariable("JROC_SDK_TEST_SOURCE_SHA");
            if (sourceSha != null)
            {
                Assert.Equal(sourceSha, (string?)Assert.Single(package.Nuspec.Descendants(ns + "repository")).Attribute("commit"));
            }
            foreach (var dependency in package.Nuspec.Descendants(ns + "dependency")
                .Where(dependency => ((string?)dependency.Attribute("id"))?.StartsWith("Jroc.", StringComparison.OrdinalIgnoreCase) == true))
            {
                Assert.Contains((string?)dependency.Attribute("version"),
                    new[] { packageVersion, $"[{packageVersion}, )", $"[{packageVersion}]" });
            }
            if (id is "Jroc.Core" or "Jroc.SDK")
            {
                Assert.Contains("Jroc.Runtime", GetDependencyIds(package.Nuspec), StringComparer.Ordinal);
            }
            var assemblyEntry = id switch
            {
                "jroc" => "tools/net10.0/any/Jroc.dll",
                "Jroc.Core" => "lib/net10.0/Jroc.Compiler.dll",
                "Jroc.Runtime" => "lib/net10.0/JavaScriptRuntime.dll",
                _ => "tasks/net10.0/Jroc.SDK.dll"
            };
            Assert.Contains(assemblyEntry, package.EntryNames);
        }
    }

    private static void PackProject(
        string repoRoot, string relativeProjectPath, string feedDir, string packageVersion, bool continuousIntegrationBuild = false)
    {
        var fullProjectPath = Path.Combine(repoRoot, relativeProjectPath);
        var ciOption = continuousIntegrationBuild ? " -p:ContinuousIntegrationBuild=true" : "";
        var pack = RunProcess(
            fileName: "dotnet",
            arguments: $"pack \"{fullProjectPath}\" -c Release -o \"{feedDir}\" --nologo -p:Version={packageVersion}{ciOption}",
            workingDirectory: repoRoot,
            timeoutSeconds: 180);

        Assert.True(
            pack.ExitCode == 0,
            $"dotnet pack failed for '{relativeProjectPath}'.{Environment.NewLine}STDOUT:{Environment.NewLine}{pack.StdOut}{Environment.NewLine}STDERR:{Environment.NewLine}{pack.StdErr}");
    }

    private static string CreateLocalTestPackageVersion(string baseVersion)
    {
        return $"{baseVersion}-sdktest{DateTime.UtcNow:yyyyMMddHHmmssfff}";
    }

    private static string ReadPackageVersion(string csprojPath)
    {
        var project = XDocument.Load(csprojPath);
        var version = project.Descendants("Version").Select(element => element.Value).FirstOrDefault();
        Assert.False(string.IsNullOrWhiteSpace(version), $"Could not find <Version> in '{csprojPath}'.");
        return version!;
    }

    private static PackedPackage ReadPackedPackage(string packagePath)
    {
        using var archive = ZipFile.OpenRead(packagePath);

        var entryNames = archive.Entries
            .Select(entry => entry.FullName)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var nuspecEntry = archive.Entries.Single(entry => entry.FullName.EndsWith(".nuspec", StringComparison.OrdinalIgnoreCase));
        using var nuspecStream = nuspecEntry.Open();
        var nuspec = XDocument.Load(nuspecStream);

        var readmeEntry = archive.GetEntry("README.md");
        Assert.NotNull(readmeEntry);

        using var readmeReader = new StreamReader(readmeEntry!.Open());
        var readmeText = readmeReader.ReadToEnd();

        return new PackedPackage(entryNames, readmeText, nuspec);
    }

    private static void AssertPackagePageMetadata(
        PackedPackage package,
        string expectedId,
        string expectedDescription,
        string expectedProjectUrl,
        string[] requiredTags,
        string[] requiredReadmeLinks)
    {
        Assert.Contains("README.md", package.EntryNames);
        Assert.Contains("icon.jpg", package.EntryNames);

        Assert.Equal(expectedId, GetMetadataValue(package.Nuspec, "id"));
        Assert.Equal(expectedDescription, GetMetadataValue(package.Nuspec, "description"));
        Assert.Equal("README.md", GetMetadataValue(package.Nuspec, "readme"));
        Assert.Equal("icon.jpg", GetMetadataValue(package.Nuspec, "icon"));
        Assert.Equal(expectedProjectUrl, GetMetadataValue(package.Nuspec, "projectUrl"));
        Assert.Equal(
            "Release history: https://github.com/tomacox74/js2il/blob/master/CHANGELOG.md",
            GetMetadataValue(package.Nuspec, "releaseNotes"));
        Assert.Equal("https://github.com/tomacox74/js2il", GetRepositoryUrl(package.Nuspec));
        Assert.Equal("git", GetRepositoryType(package.Nuspec));
        Assert.DoesNotContain("https://github.com/tomacox74/jroc", package.ReadmeText, StringComparison.Ordinal);
        Assert.Contains(
            "https://github.com/tomacox74/js2il/blob/master/docs/sdk/LegacyPackageMigration.md",
            package.ReadmeText,
            StringComparison.Ordinal);
        Assert.Contains("https://github.com/tomacox74/js2il/issues", package.ReadmeText, StringComparison.Ordinal);

        var tags = GetMetadataValue(package.Nuspec, "tags");
        foreach (var tag in requiredTags)
        {
            Assert.Contains(tag, tags, StringComparison.OrdinalIgnoreCase);
        }

        foreach (var link in requiredReadmeLinks)
        {
            Assert.Contains(link, package.ReadmeText, StringComparison.Ordinal);
        }
    }

    private static string[] GetDependencyIds(XDocument nuspec)
    {
        XNamespace ns = nuspec.Root!.Name.Namespace;
        return nuspec
            .Descendants(ns + "dependency")
            .Select(element => (string?)element.Attribute("id"))
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Cast<string>()
            .ToArray();
    }

    private static string GetMetadataValue(XDocument nuspec, string elementName)
    {
        XNamespace ns = nuspec.Root!.Name.Namespace;
        var value = nuspec
            .Descendants(ns + elementName)
            .Select(element => element.Value)
            .FirstOrDefault();

        Assert.False(string.IsNullOrWhiteSpace(value), $"Could not find <{elementName}> in nuspec.");
        return value!;
    }

    private static string GetRepositoryUrl(XDocument nuspec)
    {
        XNamespace ns = nuspec.Root!.Name.Namespace;
        var repository = nuspec.Descendants(ns + "repository").FirstOrDefault();
        Assert.NotNull(repository);

        var url = (string?)repository!.Attribute("url");
        Assert.False(string.IsNullOrWhiteSpace(url), "Could not find repository url in nuspec.");
        return url!;
    }

    private static string GetRepositoryType(XDocument nuspec)
    {
        XNamespace ns = nuspec.Root!.Name.Namespace;
        var repository = nuspec.Descendants(ns + "repository").FirstOrDefault();
        Assert.NotNull(repository);

        var type = (string?)repository!.Attribute("type");
        Assert.False(string.IsNullOrWhiteSpace(type), "Could not find repository type in nuspec.");
        return type!;
    }

    private static string FindRepoRoot()
    {
        var start = new DirectoryInfo(Path.GetDirectoryName(typeof(JrocSdkPackageTests).Assembly.Location)!);
        DirectoryInfo? dir = start;

        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "jroc.sln")))
        {
            dir = dir.Parent;
        }

        Assert.NotNull(dir);
        return dir!.FullName;
    }

    private static (int ExitCode, string StdOut, string StdErr) RunProcess(
        string fileName,
        string arguments,
        string workingDirectory,
        int timeoutSeconds,
        IReadOnlyDictionary<string, string?>? environmentVariables = null)
    {
        var psi = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            WorkingDirectory = workingDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        psi.Environment["DOTNET_CLI_USE_MSBUILD_SERVER"] = "0";
        psi.Environment["MSBUILDDISABLENODEREUSE"] = "1";
        psi.Environment["UseSharedCompilation"] = "false";
        if (environmentVariables != null)
        {
            foreach (var (name, value) in environmentVariables)
            {
                psi.Environment[name] = value;
            }
        }

        using var process = Process.Start(psi)!;
        var stdoutTask = process.StandardOutput.ReadToEndAsync();
        var stderrTask = process.StandardError.ReadToEndAsync();

        if (!process.WaitForExit(timeoutSeconds * 1000))
        {
            try { process.Kill(entireProcessTree: true); } catch { /* ignore */ }
            throw new TimeoutException($"Process '{fileName} {arguments}' timed out after {timeoutSeconds} seconds.");
        }

        var stdOut = stdoutTask.GetAwaiter().GetResult();
        var stdErr = stderrTask.GetAwaiter().GetResult();
        return (process.ExitCode, stdOut, stdErr);
    }

    private sealed record PackedPackage(HashSet<string> EntryNames, string ReadmeText, XDocument Nuspec);
}
