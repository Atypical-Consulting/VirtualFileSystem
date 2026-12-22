#:package Isotope.DotNet
// The build of this repository (ADR 0039): CI and the release run `dotnet run build.cs -- <targets>`.
// Run it with no target to list them.
using Isotope;

return await new RepoBuild(args).Run();

internal partial class RepoBuild(string[] args) : IsotopeBuild(args)
{
    private const string Solution = "Atypical.VirtualFileSystem.sln";

    private string Configuration => Option("Release");   // --configuration
    private string Version => Option("");                // --version, else the one in Directory.Build.props

    // Restore needs it too: pack reads the versions of project references from what restore wrote.
    private string[] VersionArgs => Version == "" ? [] : [$"-p:Version={Version}"];

    [Target]
    private Cmd Restore() => DotNet.Restore(Solution, VersionArgs);

    [Target, After(nameof(Restore))]
    private Cmd Compile() => DotNet.Build(Solution, Configuration, noRestore: true, extra: VersionArgs);

    [Target, After(nameof(Compile))]
    private Cmd Test() => DotNet.Test(Solution, Configuration, noBuild: true, extra: ["--collect", "XPlat Code Coverage"]);

    [Target, After(nameof(Compile))]
    private Cmd[] Pack() =>
    [
        PackOne("Atypical.VirtualFileSystem.Core"),
        PackOne("Atypical.VirtualFileSystem.Providers.Abstractions"), // GitHub depends on it
        PackOne("Atypical.VirtualFileSystem.GitHub"),
    ];

    private Cmd PackOne(string project) =>
        DotNet.Pack($"src/{project}/{project}.csproj", Configuration, noBuild: true, output: "artifacts", extra: VersionArgs);
}
