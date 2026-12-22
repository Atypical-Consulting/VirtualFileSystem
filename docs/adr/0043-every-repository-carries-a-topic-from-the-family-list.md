---
id: 43
title: Every repository carries a topic from the family list
status: accepted
date: 2026-12-12
deciders:
- Philippe Matray
tags:
- subject:github
---

# Every repository carries a topic from the family list

## Context and Problem Statement

ADR 0011 asks for any topic besides `dotnet` and `csharp`, so the topics grew without a vocabulary. Measured on GitHub on 2026-12-12, over the 302 live repositories that are not forks (391 with the archives and forks): 676 distinct topics, 443 of them on a single repository, 23 repositories with no topic, and synonyms side by side (`aspire` and `dotnet-aspire`, `webassembly` and `wasm`, `source-generator` and `source-generators`, `gameboy` and `game-boy`). A topic that names one repository groups nothing, so the topics cannot be used to browse the portfolio.

The stack (`dotnet`, `rust`, `node`) and the kind (`library`, `product`, `tool`, `demo`, `experiment`) are already facets that Virgil reads from the files. The missing axis is the domain.

## Decision Outcome

Every live repository carries at least one topic from a closed list of twenty families. Any other topic remains allowed for detail, but only a family topic groups repositories.

| Family | What it holds | Topics it replaces as the group |
| --- | --- | --- |
| `ai` | agents, LLMs, Claude, MCP, ML | `claude`, `claude-code`, `anthropic`, `llm`, `mcp`, `ai-agents`, `openai`, `machine-learning` |
| `algorithms` | algorithms and data structures | `data-structures`, `benchmarks`, `coding-challenges` |
| `architecture` | patterns, DDD, clean and hexagonal architecture | `design-patterns`, `clean-architecture`, `ddd`, `hexagonal-architecture`, `cqrs`, `functional-programming` |
| `aspire` | .NET Aspire apps and samples | `dotnet-aspire` |
| `blazor` | Blazor apps and component libraries | `blazor-components`, `mudblazor`, `razor`, `ui-components`, `component-library` |
| `blockchain` | blockchain, crypto, x402 | `crypto`, `cryptocurrency`, `x402`, `stablecoin` |
| `code-generation` | source generators, Roslyn, templating | `source-generator`, `source-generators`, `roslyn`, `t4`, `scriban` |
| `data` | databases, migrations, data platforms | `postgresql`, `sql-server`, `database-migration`, `entity-framework` |
| `desktop` | desktop apps, Linux and macOS desktops, ricing | `hyprland`, `wayland`, `omarchy`, `linux`, `macos`, `wpf`, `ricing` |
| `developer-tools` | CLIs, build, CI, Git, testing tools, helpers | `cli`, `dotnet-tool`, `github`, `github-actions`, `nuke`, `testing`, `devops`, `helpers` |
| `finance` | trading, personal finance, payments, Belgian registries | `trading`, `algorithmic-trading`, `personal-finance`, `technical-analysis`, `talib` |
| `game` | games, emulators, Godot | `gamedev`, `godot`, `godot4`, `roguelike`, `retro-gaming`, `gameboy`, `emulator` |
| `language` | parsers, compilers, DSLs, interpreters | `parser`, `compiler`, `programming-language`, `antlr4`, `dsl` |
| `music` | music, audio, music theory | `web-audio`, `audio`, `chords`, `music-theory`, `midi` |
| `productivity` | tasks, workflows, scheduling | `task-management`, `kanban`, `workflow-engine`, `scheduler`, `background-jobs` |
| `simulation` | simulation, generative art, 3D and shaders | `artificial-life`, `lenia`, `cellular-automaton`, `generative-art`, `webgl`, `3d` |
| `templates` | project templates and SaaS starters | `dotnet-template`, `template`, `templates`, `saas` |
| `web` | ASP.NET Core, WebAssembly, APIs, htmx | `webassembly`, `wasm`, `aspnet-core`, `htmx`, `rest-api`, `grpc`, `micro-frontends` |
| `website` | sites, portfolios, CMS | `portfolio`, `personal-website`, `cms`, `headless-cms`, `strapi` |
| `writing` | LaTeX papers, documentation, courses, CVs | `latex`, `documentation`, `university-project`, `thesis`, `resume` |

A family is a GitHub topic as written here. A new family is added by changing this list, never by tagging a repository with a new name. A repository may carry several families.

```virgil
checks:
  - builtin: topics-family
    argument: ai+algorithms+architecture+aspire+blazor+blockchain+code-generation+data+desktop+developer-tools+finance+game+language+music+productivity+simulation+templates+web+website+writing
```

## Consequences

- With this list, 275 of the 302 repositories already carry a topic that folds into a family, and 170 carry the family's name itself. The other 132 need a topic added, and 27 have no topic that folds into any family (23 have none at all).
- Fix by adding the family topic in the repository settings; Virgil never writes a setting. Detail topics are kept, so nothing is lost.
- Virgil can group and filter repositories by their family topic without a mapping in code: a family is a plain topic.
- Supersedes ADR 0011, whose rule (any topic but `dotnet` and `csharp`) `topics-family` keeps when it has no argument.
- Forks are out of scope, as for every harmonisation.
