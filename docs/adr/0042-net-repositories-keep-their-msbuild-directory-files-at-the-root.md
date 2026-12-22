---
id: 42
title: .NET repositories keep their MSBuild directory files at the root
status: accepted
date: 2026-12-12
deciders:
- Philippe Matray
tags:
- subject:build
---

# .NET repositories keep their MSBuild directory files at the root

## Context and Problem Statement

ADRs `0033` and `0034` asked for a `Directory.Packages.props` and a `Directory.Build.props` at the root and judged presence only. Measured on origin on 12 Dec 2026, over the 214 unarchived, non-fork repositories that hold a csproj: `Directory.Build.props` sits at the root alone in 39, at the root and in sub-folders in 14, only under `build/` in 7, only under `src/` in 4 and in several sub-folders in 2; `Directory.Packages.props` sits at the root in 33 and under `src/` in 3. Central package management is switched on in `Directory.Packages.props` in 29, in both files in 6 and in `Directory.Build.props` alone in 2. A file in a sub-folder applies only below it, so a project or a root `build.cs` outside that folder silently builds without it, and a nested file that chains to its parent is the one Virgil reads, so the properties it inherits are `unknown` to ADRs `0019` to `0023`.

## Decision Outcome

Every .NET repository holds exactly one `Directory.Build.props` and one `Directory.Packages.props`, both at its root, and no other file of either name anywhere in the tree. `Directory.Packages.props` switches central package management on with `ManagePackageVersionsCentrally` set to `true`; `Directory.Build.props` does not set it.

```virgil
scope:
  stack: dotnet
checks:
  - id: build-props
    file-exists: Directory.Build.props
  - id: central-packages
    file-matches: { file: Directory.Packages.props, pattern: '<ManagePackageVersionsCentrally>\s*true\s*</ManagePackageVersionsCentrally>' }
  - id: no-nested-directory-files
    file-absent: ['*/**/Directory.Build.props', '*/**/Directory.Packages.props']
```

## Consequences

- Supersedes ADRs `0033` and `0034`.
- No exception: a test folder's settings move into the root file under `Condition="'$(IsTestProject)' == 'true'"`, a sample or a package smoke test that must build as a consumer would sets `ImportDirectoryBuildProps` and `ImportDirectoryPackagesProps` to `false` in its own csproj, before an explicit `<Import Project="Sdk.props" Sdk="Microsoft.NET.Sdk" />` (in `<Project Sdk="…">` the SDK reads both files before the csproj body), and a Nuke `build/` project moves to an Isotope `build.cs` at the root.
- A root `build.cs` (Isotope) is a project of the repository: it inherits both files, so its `#:package` directives carry no version and `Directory.Packages.props` holds a `PackageVersion` for each, as in `phmatray/FormCraft`.
- Fix by moving each nested file's groups into the root file, in the order MSBuild read them, then deleting the nested file; ADR `0041` forbids splitting the root file again with `<Import>`.
- A nested `Directory.Build.props` or `Directory.Packages.props` fails `no-nested-directory-files`, which names every one.
- A repository with no .NET project is out of scope.
