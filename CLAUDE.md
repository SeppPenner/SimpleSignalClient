# Project rules for Claude

## What this is

SimpleSignalClient is a small class library that wraps `libsignal-service-dotnet` to send messages to
Signal. `GeneratePackageOnBuild` is on, so the library is the product. `Links.txt` collects the
upstream Signal references.

One solution `src/SimpleSignalClient.sln`:

- `src/SimpleSignalClient/SimpleSignalClient.csproj`, `TargetFrameworks` `net10.0;net11.0`,
  `GeneratePackageOnBuild` on.
- `SignalClient.cs`: the `SignalClient` class, the public entry point. It builds a
  `SignalServiceConfiguration` and an in-memory `SignalProtocolStore` and sends a text message
  through `SignalServiceMessageSender`. `GlobalUsings.cs` holds the usings.
- `src/Directory.Build.props`: sets `GenerateDocumentationFile`.

There are no tests in the repository.

## Build

```powershell
dotnet build src/SimpleSignalClient.sln -c Release
```

- `TreatWarningsAsErrors` is on, `NU1803` is the one suppressed warning. Versions come from
  `GitVersion.MsBuild` out of the git tags, never edit a version by hand.
- `GenerateDocumentationFile` is on, so a missing XML doc comment becomes `CS1591` and breaks the
  build. Document every public type and member.

## Code conventions

- File-scoped namespace, XML doc comments on every public type and member. `Nullable` and
  `ImplicitUsings` are on, `LangVersion latest`. New usings go into `GlobalUsings.cs`.

## Known quirks

- **The sample phone number, user name and keys in `SignalClient.cs` are placeholders.** Never put a
  real Signal credential into the code.
- **It depends on `libsignal-service-dotnet`**, a third party port (netstandard1.4, loads fine on
  net10/net11). Pin changes to it deliberately, it is the whole reason the client works.
- **`Newtonsoft.Json` is pinned to 13.0.4.** `libsignal-service-dotnet` pulls in a vulnerable 12.0.3
  transitively (NU1903), the explicit reference overrides it. Do not drop that pin.
- **`SignalClient.cs` was rewritten for the current `libsignal-service-dotnet` 2.14.0 API.** The old
  example never compiled (it referenced a removed `TrustStore`, an undefined `MyTrustStoreImpl` and
  Java only types like `File` and `GoogleCloudMessaging`). The sender is not exercised against a real
  Signal server, so a behaviour change is verified by building, not by a live run.

## Releasing

1. Make the change.
2. Add an entry at the top of `Changelog.md` in the existing format:
   `* **Version 1.0.1.0 (2026-12-18)** : Short description.`
3. Commit that, tag the commit with the plain version number (no `v` prefix), push the commits and
   the tag. A NuGet publish happens only on explicit request.

## Git

- **Never amend a commit.** No `git commit --amend`, not for a typo in the message, not to add a
  forgotten file, not even when the commit is still local. Write a follow-up commit instead. The
  release tags sit on exact commits, so rewriting history moves the ground under a tag. Keep the
  history append-only.

## Writing style

- Commit messages are written **in English only**: short, precise subject line, explanatory body
  when needed.
- Code comments and comments in project or configuration files are **English**, regardless of the
  language used in the conversation.
- **No em dashes or en dashes**, neither in prose, commit messages, code comments nor documentation.
  Use a regular hyphen, comma, colon, parentheses or a separate sentence.
- German texts (documentation, chat replies) always use real umlauts and ß, never ASCII
  transliterations such as `ae`, `oe`, `ue` or `ss`. Identifiers, file names and configuration keys
  stay unchanged where umlauts are technically undesirable.
