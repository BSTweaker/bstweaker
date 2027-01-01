# BSTweaker, recovered

An unofficial reconstruction of the source code of [BSTweaker](https://bstweaker.ru), which was never published. It was
made from the published programs, 0.10.1 to 6.9.2.

## The git history is made up

**These are not the author's own commits.** The whole history was generated in January 2027 from the published programs:

- There is one commit and one tag per version. How the work between two versions really went isn't known.
- Anatoly Jacobs is named as the author of those commits because they wrote BSTweaker. They didn't make the commits, and
  had no part in this repository.
- The dates are when each published program was built, nearly always the day of its release.
- The messages are the changelog of bstweaker.ru, with a note on how close the version is to the original.

The comments, the names of local variables and the layout of the files aren't in a program, so those are not the original
ones. The build settings (`Directory.Build.*`, the solution and the projects) are new as well, and so is this file.

The code, pictures and names are those of BSTweaker's author, and so are the rights to them.

## Missing versions

- **0.3.1.3 to 0.10.0**, the 14 oldest ones we have. They were published with their code obfuscated, and all but 0.10.0
  with their code and text encrypted too. The names in them are lost, and they haven't been turned into source that builds.
- **5.10.5, 6.7.1, 6.7.4 to 6.7.7, 6.7.9, 6.7.11 and 6.7.12.** They're in the changelog, but no copy of them was found.

So some commits contain the changes of more than one version.

## Building

Needs Visual Studio 2022 (or its Build Tools) with .NET desktop development. In a developer command prompt:

    msbuild BSTweaker.sln -restore -p:Configuration=Release -p:Platform=x86

The result is in `build/`, laid out like the published zip. `dotnet build` doesn't work: it can't put the pictures
into the program. To go to another version: `git checkout v5.16.1`, then delete `build/` and build again.

The program asks for administrator rights, and changes BlueStacks, its disks and the registry. Try it in a virtual machine.

## What's where

- One folder per program or library, each with its project.
- `files/`: what was shipped besides the author's own programs, as it was. It's copied to `build/`.
- `BstkTypeLib/` (from 6.x): an outline of a library that BlueStacks brings itself, only to build against.
- `Directory.Build.props`, `Directory.Build.targets`: settings for all projects. Each project names the compiler
  version that reproduces the original best.

## How close it is

Every version was built and compared with the published one, method by method: either the instructions are identical,
or it was proven that both do the same. Resources, references, attributes, fields and types were compared as well, and
all other files. What differs is in the commit message of the version.
