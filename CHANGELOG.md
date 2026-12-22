# Changelog

## [0.6.0](https://github.com/Atypical-Consulting/VirtualFileSystem/compare/v0.5.0...v0.6.0) (2026-12-22)


### Features

* add demo pages ([d6e3281](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/d6e32812b6c14dda99bdab10645a09a6032557c8))
* **blazor:** capability-driven import dialog with provider picker ([c8c4056](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/c8c4056965676d5cd5ade68ffb32425091e56fa7))
* **blazor:** capability-driven submit-changes (PR vs upload) ([04af402](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/04af402a62cc5f6a7f48791426057310d38b79a6))
* **blazor:** neutral StorageImportService + encrypted credential store ([1a56b62](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/1a56b622067d3eebf28879a2273abba67f0afd38))
* **blazor:** reflect current folder hierarchy in the URL ([bd50ae7](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/bd50ae7c1566a4c5f60531e9b528b7ce541b3da0))
* **blazor:** reflect current folder hierarchy in the URL ([3d586b6](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/3d586b6a973ef2abb9a9b673470d89d0f366af12))
* **blazor:** register GitHub and FTP providers + registry ([47e9fd4](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/47e9fd440b50bdf02a6c92ffc277ccc0507e22ae))
* **blazor:** storage provider registry ([0736337](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/0736337d2d12f89f18d2706920e73ad26864fdd4))
* create blazor demo app ([590cd00](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/590cd00afcfcffd82469f6f6d6a65f61be7005c2))
* create extensions methods for enhancing the api ([ead277e](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/ead277e9da6334377f06836a03a341365c459748))
* **demo:** add GitHub PAT authentication and PR creation support ([d3bab18](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/d3bab18413d5e9da141030900e9e58760d16dd97))
* **demo:** add GitHub repository import UI with progress tracking ([1cb3df2](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/1cb3df21a7108cfecc99558c02cdf375c3757143))
* **demo:** add undo/redo UI with history drawer and keyboard shortcuts ([2327d90](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/2327d901c347c49c6067f73ed916f1bd46fa08a7))
* **demo:** redesign Blazor app with cloud drive UI and Tailwind CSS ([862ee43](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/862ee43f4439e8dac756296285deaef8e78bbe01))
* **ftp:** AddVirtualFileSystemFtp DI registration ([a5fb723](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/a5fb72325bcef026d34c1e6f13185ec6d4f629d6))
* **ftp:** FtpStorageProvider import + FtpProviderAuth (TDD with fake) ([94932ec](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/94932ec07986d08705cf7466d8da1e8b0cedc0fa))
* **ftp:** IFtpConnection seam + FluentFTP implementation ([fa427d6](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/fa427d6d6908c58bbe180ae9f88d1ae54e3ee0b7))
* **ftp:** scaffold Ftp project with FluentFTP ([51bcc53](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/51bcc536f4b45288f67acea424746c0edffe68cb))
* **ftp:** WriteChangesAsync overwrite/delete with per-file results ([210ee6a](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/210ee6a917ce223f758f3cd4924439572962ce5f))
* **github:** add GitHub repository loading extension package ([96974ef](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/96974eff577ebc0bb3a18b26272881c23d5d4012))
* **github:** add GitHub&lt;-&gt;neutral provider adapters ([5cc0632](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/5cc063297c072100e1621a07c8163209f8d91d0f))
* **github:** add GitHubProviderAuth (Token) ([7857320](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/785732026fc2d3c4caee60ce1fbbb063b7655031))
* **github:** add GitHubStorageProvider wrapping the loader ([7ff2378](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/7ff23782caf9c4213170978ca1bee9b9045534cf))
* improve demo pages ([09ad055](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/09ad055ba8dac74ac6c7ee12fbcfa3519eb09939))
* **providers:** add AuthKind, ProviderCapabilities, ProviderAccountInfo ([72eb341](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/72eb3414b26200406bdfa9e30f827e69229eb26a))
* **providers:** add IStorageProvider and IStorageProviderAuth ([3982223](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/39822237482605c46645571845e3e5b62f826734))
* **providers:** add neutral load/read/write records ([e8bf2b0](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/e8bf2b07c70809c92a1fd316c701bae13c197551))
* **providers:** scaffold Providers.Abstractions project ([e86104d](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/e86104d40629d7f9d96411ad2db91861ad27384b))
* storage provider abstraction + FTP provider ([11a1351](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/11a1351cb74acfafbb933f7cb8d553a6e1f15464))


### Bug Fixes

* add validation to prevent renaming to existing directory name (qa-requested) ([3bac357](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/3bac357cb21f33b78737b3fb162df85adc3a0e86))
* **blazor:** pin Tailwind CSS to v3 to restore CI build ([#142](https://github.com/Atypical-Consulting/VirtualFileSystem/issues/142)) ([98c99d1](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/98c99d1fef543bb5ea4ff87e65f628ce19657b3f))
* **blazor:** thread-safe re-render, fix leaks, activate metadata auto-sync ([76975d6](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/76975d6dfe0fb556d6151838fba0224c916ebee3))
* **blazor:** thread-safe ToastService and encrypted PAT storage ([bb2c71f](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/bb2c71f4162a57834d664058093986ac676b45ad))
* **build:** unblock solution build (SDK pin + Spectre.Console.Cli 0.55 break) ([7395a97](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/7395a974975e673010c8627d7b44fb96b1d344b9))
* **ci:** skip release-draft update on pull_request events ([31b8032](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/31b80324494100131aa242474b44addf76642d47))
* **ci:** skip release-draft update on pull_request events ([4ec4c7d](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/4ec4c7d49bd2d99c99c77f9c6aadbe7920a209bb))
* **ci:** update dotnet-version from 9.x to 10.x to match global.json ([#141](https://github.com/Atypical-Consulting/VirtualFileSystem/issues/141)) ([46d5827](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/46d582747bbc259ad79d1a6e5ad1cd94d1e71c34))
* **core:** directory prefix matching is boundary-anchored and case-insensitive ([9c609c0](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/9c609c073e39a1d4a4317c4778188e2382e31021))
* **core:** make directory/file moves safe (no overwrite, no move-into-self) ([5e44f0f](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/5e44f0f5485c0d6b57a9c8827a5344a7d0687db9))
* **core:** repair undo/redo for file rename and delete operations ([2fd51d9](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/2fd51d9a8622105b7ab061c59e943e1683a42cad))
* **demo:** correct directory rename operation in DemonstrateVFS ([5bdcdfe](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/5bdcdfe2702bca4712f2756aa7312dcba3ec8c3a))
* **demo:** correct directory rename operation in DemonstrateVFS ([#131](https://github.com/Atypical-Consulting/VirtualFileSystem/issues/131)) ([5554089](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/555408999e8460b76b9294be4d514a0f5623271b))
* **github:** do not swallow rate-limit errors as per-file skips ([80a55c8](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/80a55c8a1b16ace269c8d5ba76d1bbbd93de3949))
* **github:** map ProviderLoadOptions.RemoteRoot to SubPath (remote filter), not TargetPath ([0d9d322](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/0d9d3224f9611beba7dd8317b496bfeabf851e09))
* remove non-existent buildsphere tool from dotnet-tools.json ([da81a91](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/da81a918a707a47d98f4df36d1ec8e5e197c978d))
* unblock build, fix critical/high VFS bugs, repo cleanup ([a991030](https://github.com/Atypical-Consulting/VirtualFileSystem/commit/a991030aa9052b65c99a03b160e1faf6aa84bc1a))

## [0.5.0](https://github.com/Atypical-Consulting/VirtualFileSystem/compare/v0.4.1...v0.5.0) (2024-11-16)

* upgrade to .NET 9 ([#101](https://github.com/Atypical-Consulting/VirtualFileSystem/pull/101))

## [0.4.0](https://github.com/Atypical-Consulting/VirtualFileSystem/compare/v0.3.0...v0.4.0) (2024-04-04)

* add undo/redo ([#82](https://github.com/Atypical-Consulting/VirtualFileSystem/pull/82))
* upgrade dependencies ([#80](https://github.com/Atypical-Consulting/VirtualFileSystem/pull/80))

## [0.3.0](https://github.com/Atypical-Consulting/VirtualFileSystem/compare/v0.2.0...v0.3.0) (2023-11-21)

* add events ([#68](https://github.com/Atypical-Consulting/VirtualFileSystem/pull/68))
* add move directory ([#67](https://github.com/Atypical-Consulting/VirtualFileSystem/pull/67))

## [0.2.0](https://github.com/Atypical-Consulting/VirtualFileSystem/compare/v0.1.7...v0.2.0) (2023-11-20)

* add move and rename capabilities ([#66](https://github.com/Atypical-Consulting/VirtualFileSystem/pull/66))
* add .NET 8 / C# 12 support ([#64](https://github.com/Atypical-Consulting/VirtualFileSystem/pull/64))

Earlier versions are on the [releases page](https://github.com/Atypical-Consulting/VirtualFileSystem/releases).
