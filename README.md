> [!IMPORTANT]
> ## Minecraft 26.3 adaptation fork
>
> This repository is a community fork of **Minecraft Console Client (MCC) 1.x**, based on tag
> `20260929-519` (upstream commit `4fbe90c3`), extended with real support for
> **Minecraft Java Edition 26.3 (protocol 777)**.
>
> **Why this fork exists:** after 13 years of development the upstream project moved to a
> from-scratch **MCC 2.0** rewrite. The 1.x line was declared frozen at Minecraft **26.2**
> (protocol 776) and no longer receives version updates. Inspired by that transition this fork
> continues 1.x protocol adaptation for newer Minecraft releases.
>
> **What "real support" means here** (no version-number-only stub):
> - `MCHighestVersion` raised to `26.3`, protocol constant `MC_26_3_Version = 777` wired through
>   version mapping, handler selection and every palette routing switch.
> - `PacketPalette263` generated from the authoritative `26.3 server.jar --reports` `packets.json`,
>   covering the configuration-phase `post_effects` insertion and the play-phase
>   `add_transient_block` / `swing_animation` / `post_effects` shifts, plus the new serverbound
>   `punch` packet.
> - `ItemPalette263` (1658 items), `Palette263` (35723 block states) and `EntityPalette263`
>   (161 entities) generated from the 26.3 data generator reports, with every new `ItemType`,
>   `Material` and `EntityType` enum member added.
> - `EntityMetadataPalette263` (adds `DyeColor` at ID 43), `DeclareCommands` 26.3 argument
>   registry (+5 new argument types), and `SupportedProtocols18` multi-version upgrade support.
> - `StructuredComponentsRegistry263` rebuilt from the 26.3 component registry, with lossless
>   codec implementations for all 13 newly introduced data components.
> - Full 26.3 wire-format updates: `AcceptTeleportation` 6-field payload, `ClientTickEnd`
>   tick delimiter, `VecDelta` entity movement, `PositionPath` entity position sync, `EntityRotation`,
>   `ServerboundInteractPacket` (`LpVec3`), `Punch`, `Advancements` (`PositionedAdvancement` +
>   `ItemStackTemplate`), `OpenSignEditor` / `UpdateSign` (`SignTextSlot`), and `Explosion`.
> - Updated `Physics/BlockShapeData.json`, `Tui/MinimapBlockColors.json`, and
>   `Tui/MinimapEntityCategories.json` for all 90 new blocks and 3 new entities.
> - All 26.3 behavior is gated on `protocolVersion >= MC_26_3_Version`, preserving every earlier
>   Minecraft version (1.4.6 to 26.2) and verified with xUnit tests + live MC 26.3 RCON E2E CI.

<div align="center">

<img src="https://i.pics.rs/LLDhE.png" alt="Logo"/>

# Minecraft Console Client (MCC)

[Documentation](https://mccteam.github.io/) | [Download](#download) | [Installation](https://mccteam.github.io/guide/installation.html) | [Configuration](https://mccteam.github.io/guide/configuration.html) | [Usage](https://mccteam.github.io/guide/usage.html)

</div>

<div align="center">

[English](https://github.com/MCCTeam/Minecraft-Console-Client/blob/master/README.md) | [Nederlands](https://github.com/MCCTeam/MCCTeam.github.io/blob/master/MCC-README/README-Dutch.md) | [Русский](https://github.com/MCCTeam/MCCTeam.github.io/blob/master/MCC-README/README-Russian.md) | [Српски](https://github.com/MCCTeam/MCCTeam.github.io/blob/master/MCC-README/README-Serbian_Cyrillic.md) | [Türkçe](https://github.com/MCCTeam/MCCTeam.github.io/blob/master/MCC-README/README-Turkish.md) | [Tiếng Việt](https://github.com/MCCTeam/MCCTeam.github.io/blob/master/MCC-README/README-Vietnamese.md) | [简体中文](https://github.com/MCCTeam/MCCTeam.github.io/blob/master/MCC-README/README-Chinese_Simplified.md) | [繁體中文](https://github.com/MCCTeam/MCCTeam.github.io/blob/master/MCC-README/README-Chinese_Traditional.md)

</div>

<div align="center">

[![GitHub Actions build status](https://github.com/MCCTeam/Minecraft-Console-Client/actions/workflows/build-and-release.yml/badge.svg)](https://github.com/MCCTeam/Minecraft-Console-Client/releases/latest) <a href="https://discord.gg/sfBv4TtpC9"><img src="https://img.shields.io/discord/1018553894831403028?color=5865F2&logo=discord&logoColor=white" alt="Discord server" /></a>

</div>

> [!IMPORTANT]
> ## 📢 Major News
>
> After 13 years of active development, we are rewriting MCC from the ground up to make development faster and enable powerful new features. The rewrite is currently being led by [@milutinke](https://github.com/milutinke). Along the refactoring, the client is being polished, the UX and UI are being improved, new features are being added and existing ones improved. ✨
>
> **Update (25.09.2026)** The early access build (No. 9) for the 2.0 client is available for download: https://github.com/MCCTeam/Minecraft-Console-Client/releases/tag/MCC-2.0-early-access-build-9
>
> Please leave feedback on Discord.
>
> After the release of the Minecraft Console Client 2.0, the old client will remain available to use but will no longer be updated. The new client is expected for public testing in the coming weeks. 🚀
>
> Follow progress in [#🚀refactor-updates](https://discord.com/channels/1018553894831403028/1543210248439992461) on our [Discord server](https://discord.gg/sfBv4TtpC9)!

## **About ℹ️**

**Minecraft Console Client (MCC)** is a lightweight cross-platform open-source Minecraft TUI client for **Java** edition that allows you to connect to any Minecraft Java server, send commands and receive text messages in a fast and easy way without having to open the main Minecraft game.

## Download

Get the latest release from the [Releases section](https://github.com/MCCTeam/Minecraft-Console-Client/releases/latest).

## Quick Install ⚡

Open a terminal in the folder where you want MCC and run:

Linux / macOS:

```bash
curl -fsSL https://mccteam.github.io/install.sh | sh
```

Windows (PowerShell):

```powershell
iwr -useb https://mccteam.github.io/install.ps1 | iex
```

The script detects your architecture and downloads the right binary. For more options (including `wget` and manual downloads), see the [installation guide](https://mccteam.github.io/guide/installation.html).

## How to use 📚

-   🌐 [Full Documentation](https://mccteam.github.io/)
-   📦 [Installation](https://mccteam.github.io/guide/installation.html)
-   📖 [Usage](https://mccteam.github.io/guide/usage.html)
-   ⚙️ [Configuration](https://mccteam.github.io/guide/configuration.html)
-   🤖 [Chat Bots](https://mccteam.github.io/guide/chat-bots.html)
-   📝 [Sample configuration files](MinecraftClient/config/)

## Getting Help 🙋

Check out the [Website](https://mccteam.github.io/), [README](https://github.com/MCCTeam/Minecraft-Console-Client/tree/master/MinecraftClient/config#minecraft-console-client-user-manual) and existing [Discussions](https://github.com/MCCTeam/Minecraft-Console-Client/discussions): Maybe your question is answered there. If not, please open a [New Discussion](https://github.com/MCCTeam/Minecraft-Console-Client/discussions/new) and ask your question. If you find a bug, please report it in the [Issues](https://github.com/MCCTeam/Minecraft-Console-Client/issues) section.

## Discord

We now have a Discord server, click [here](https://discord.gg/sfBv4TtpC9) to join.

## Helping Us ❤️

We are a small community so we need help to implement upgrades for new Minecraft versions, fixing bugs and expanding the project. We are always looking for motivated people to contribute. If you feel like it could be you, please have a look at the [issues](https://github.com/MCCTeam/Minecraft-Console-Client/issues?q=is%3Aissue+is%3Aopen+label%3Awaiting-for%3Acontributor) section :)

## How to contribute 📝

If you'd like to contribute to Minecraft Console Client, great, just fork the repository and submit a pull request on the _Master_ branch. To contribute to the website / online documentation see also the [Website repository](https://github.com/MCCTeam/MCCTeam.github.io).

![Alt](https://repobeats.axiom.co/api/embed/c8a6c7c47fde8fcbe3727a21eab46e6b39dff60d.svg "Repobeats analytics image")

## Translating Minecraft Console Client 🌍

To improve translations for MCC, please visit: [Crowdin - Minecraft Console Client](https://crowdin.com/project/minecraft-console-client).

## Building from the source 🏗️

This section has been moved to our new [Documentation website](https://mccteam.github.io/guide/installation.html#building-from-the-source-code).

## License ⚖️

Unless specifically stated, the code is from the MCC Team or Contributors, and available under CDDL-1.0. Else, the license and original author are mentioned in source file headers.
The main terms of the CDDL-1.0 license are basically the following:

-   You may use the licensed code in whole or in part in any program you desire, regardless of the license of the program as a whole (or rather, as excluding the code you are borrowing). The program itself may be open or closed source, free or commercial.
-   However, in all cases, any modifications, improvements, or additions to the CDDL code (any code that is referenced in direct modifications to the CDDL code is considered an addition to the CDDL code, and so is bound by this requirement; e.g. a modification of a math function to use a fast lookup table makes that table itself an addition to the CDDL code, regardless of whether it's in a source code file of its own) must be made publicly and freely available in source, under the CDDL license itself.
-   In any program (source or binary) that uses CDDL code, recognition must be given to the source (either project or author) of the CDDL code. As well, modifications to the CDDL code (which must be distributed as source) may not remove notices indicating the ancestry of the code.

More info at http://qstuff.blogspot.fr/2007/04/why-cddl.html
Full license at http://opensource.org/licenses/CDDL-1.0

## Uses technologies from
<div align="center">
<a href="https://sentry.io/welcome/">
  <img src="https://github.com/breadbyte/Minecraft-Console-Client/assets/14045257/411e9a2f-cd9b-4bb5-b7e9-cd7529c76b88" alt="Sentry"  />
</a>
</div>
