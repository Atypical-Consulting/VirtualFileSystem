---
id: 44
title: Every library validates its package against its last release
status: accepted
date: 2026-12-13
deciders:
- Philippe Matray
tags:
- subject:packaging
---

# Every library validates its package against its last release

## Context and Problem Statement

A published library can break its API under a minor version, and nothing in the build says so.

## Decision Outcome

Every library project sets `EnablePackageValidation` to `true`, so the pack compares the package with its own target frameworks and, once `PackageValidationBaseVersion` names the last release, with that release.

```virgil
scope:
  stack: dotnet
  kind: [library, tool]
checks:
  - id: package-validation
    msbuild-property: { name: EnablePackageValidation, equals: true, projects: library }
```

## Consequences

- Only library projects are judged: a dotnet tool is not referenced, so its API has no consumers to break. The scope keeps the decision to .NET repositories whose kind is library or tool.
- `PackageValidationBaseVersion` is not judged: a library that was never released has no version to name. Set it at the first release; release-please can bump it with `extra-files`.
- A deliberate break is recorded in `CompatibilitySuppressions.xml` (`dotnet pack /p:GenerateCompatibilitySuppressionFile=true`) and released as a major version.
