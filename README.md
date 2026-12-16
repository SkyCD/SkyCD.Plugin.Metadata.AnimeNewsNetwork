[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.Metadata.AnimeNewsNetwork?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.Metadata.AnimeNewsNetwork?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.AnimeNewsNetwork/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.Metadata.AnimeNewsNetwork/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.AnimeNewsNetwork/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.Metadata.AnimeNewsNetwork/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.AnimeNewsNetwork/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# Anime News Network Metadata

Anime video files often lack details such as the episode count, the studio, or a synopsis.
This plugin fills those in from the [Anime News Network](https://www.animenewsnetwork.com)
encyclopedia, an online database of anime and manga information. Once installed, SkyCD can add
the series type, episode count, runtime, studio, director, and a short plot to your anime videos
automatically. It reads public encyclopedia pages, so no account or API key is required.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "Anime News Network Metadata" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `.nupkg` package from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.Metadata.AnimeNewsNetwork/releases).
2. A `.nupkg` file is a ZIP archive. Extract it and copy the plugin files into a new folder under
   your SkyCD plugin folder (set under **Options → Plugins → Plugin folder**).
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

## Usage

The plugin has no window of its own. SkyCD calls it in the background when it fills in missing
details or generates descriptions for anime videos.

1. Add your anime video files to SkyCD by scanning the folder that contains them.
2. Run the **Fill missing data** wizard, or ask SkyCD to generate a description for a video.
3. SkyCD asks this plugin for a matching encyclopedia entry. It searches
   [Anime News Network](https://www.animenewsnetwork.com) by title, but only for videos that SkyCD
   already recognizes as anime.
4. A single exact title match is saved automatically. Otherwise, pick a candidate in the wizard or
   type an encyclopedia ID by hand.
5. SkyCD stores the matched facts (type, episodes, runtime, studio, director, plot) with the video
   and reuses them when it generates descriptions.

If a search finds no unique match, or the network is unavailable, the plugin contributes nothing,
SkyCD leaves the field empty, and the rest of the process continues. For automatic catalog
enrichment, SkyCD combines this plugin with the OpenSubtitles plugin, which identifies which anime
a file belongs to. The **Fill missing data** wizard is separate and can match anime videos by title
even when OpenSubtitles is disabled.

## Contributing

- Report bugs and request features through
  [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.Metadata.AnimeNewsNetwork/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK; check out
  [SkyCD](https://github.com/SkyCD/SkyCD) at `main` under `.host/SkyCD` (or point the MSBuild
  property `SkyCDHostRoot` at that checkout); restore requires access to the SkyCD GitHub Packages
  feed.
- Build and test:
  `dotnet build src/SkyCD.Plugin.Metadata.AnimeNewsNetwork/SkyCD.Plugin.Metadata.AnimeNewsNetwork.csproj -c Release`
  and
  `dotnet test tests/SkyCD.Plugin.Metadata.AnimeNewsNetwork.Tests/SkyCD.Plugin.Metadata.AnimeNewsNetwork.Tests.csproj -c Release`.

## License

[MIT](LICENSE)