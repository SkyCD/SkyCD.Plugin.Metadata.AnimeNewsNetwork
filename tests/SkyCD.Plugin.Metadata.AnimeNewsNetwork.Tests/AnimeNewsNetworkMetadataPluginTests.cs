using SkyCD.Plugin.Metadata.AnimeNewsNetwork.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Media;
using SkyCD.Plugin.Runtime.Factories;
using Xunit;
using SkyCD.TestSupport;

namespace SkyCD.Plugin.Metadata.AnimeNewsNetwork.Tests;

public class AnimeNewsNetworkMetadataPluginTests
{
    private static AnimeNewsNetworkMetadataPlugin Plugin(string body = "") => new(new StubMetadataHttpClient(body), new RecordingTranslationService());

    [Theory]
    [InlineData("AnimeNewsNetworkId", "123")]
    [InlineData("ScannedAnimeNewsNetworkId", "123")]
    public async Task CatalogLookupFetchesStoredRecordDirectly(string key, string id)
    {
        var http = new StubMetadataHttpClient("""<html><head><meta property="og:title" content="Example"></head></html>""");

        var properties = OnlineMetadataTestRequest.VideoProperties();
        properties["FileName"] = "Example.mkv";
        properties[key] = id;

        properties.Remove("ContentType");
        using var input = new MetadataGatheringInput { Query = "Example", MimeType = "video/mp4" };
        var result = await new AnimeNewsNetworkMetadataPlugin(http, new RecordingTranslationService())
            .GatherAsync(input, properties, CancellationToken.None);

        Assert.False(result.Skipped);
        Assert.Equal("https://www.animenewsnetwork.com/encyclopedia/anime.php?id=123", Assert.Single(http.Requested));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [InlineData(null)]
    public async Task TitleLookupRequiresAnimeEvidence(bool? anime)
    {
        var http = new StubMetadataHttpClient("""<a href="/encyclopedia/anime.php?id=13">Cowboy Bebop</a>""");
        var plugin = new AnimeNewsNetworkMetadataPlugin(http, new RecordingTranslationService());
        var properties = new Dictionary<string, string>();
        if (anime.HasValue) properties["IsAnime"] = anime.Value.ToString();

        var results = await plugin.SuggestAsync("Cowboy Bebop.mkv", properties, CancellationToken.None);

        if (anime == true)
        {
            Assert.True(Assert.Single(results).CanApplyAutomatically);
            Assert.Single(http.Requested);
        }
        else
        {
            Assert.Empty(results);
            Assert.Empty(http.Requested);
        }
    }

    [Fact]
    public async Task SearchReturnsDistinctProviderRecordsAndMarksExactTitles()
    {
        var plugin = Plugin(OnlineMetadataFixtures.Read("ann-search.html"));

        var results = await plugin.SuggestAsync("Cowboy Bebop.mkv",
            new Dictionary<string, string> { ["Genre"] = "Anime" }, CancellationToken.None);

        Assert.Collection(results,
            exact =>
            {
                Assert.Equal("13", exact.ProviderId);
                Assert.Equal("Cowboy Bebop", exact.Title);
                Assert.True(exact.IsExactTitleMatch);
                Assert.False(exact.CanApplyAutomatically);
            },
            alternative =>
            {
                Assert.Equal("9999", alternative.ProviderId);
                Assert.False(alternative.IsExactTitleMatch);
            });
    }

    [Fact]
    public async Task CatalogLookupSkipsTitleSearchWithoutConfirmedId()
    {
        var http = new StubMetadataHttpClient("");
        var target = new MetadataGatheringInput { Query = "Cowboy Bebop" };
        var properties = OnlineMetadataTestRequest.VideoProperties();
        properties["FileName"] = "Cowboy Bebop.mkv";

        var result = await Assert.ThrowsAsync<UnsupportedLookupException>(() =>
            new AnimeNewsNetworkMetadataPlugin(http, new RecordingTranslationService()).GatherAsync(target, properties, CancellationToken.None));
        Assert.Empty(http.Requests);
    }

    [Theory]
    [InlineData("application/pdf", true)]
    [InlineData("audio/mpeg", false)]
    [InlineData("video/*", false)]
    [InlineData(null, true)]
    [InlineData(null, false)]
    public async Task GatherSkipsIneligibleFilesBeforeMakingRequests(string? contentType, bool direct)
    {
        var http = new StubMetadataHttpClient("");
        var target = direct ? new MetadataGatheringInput { Path = "https://www.animenewsnetwork.com/encyclopedia/anime.php?id=1" } : new MetadataGatheringInput { Query = "Example Film" };
        var properties = new Dictionary<string, object>();
        if (contentType is not null) properties["ContentType"] = contentType;

        var result = await Assert.ThrowsAsync<VideoMimeTypeRequiredException>(() =>
            new AnimeNewsNetworkMetadataPlugin(http, new RecordingTranslationService()).GatherAsync(target, properties, CancellationToken.None));
        Assert.Null(result.SourceUrl);
        Assert.Empty(http.Requests);
    }

    [Fact]
    public void StoredIdResolvesWithATitleTarget()
    {
        var request = new MetadataGatheringInput { Query = "An ambiguous title" };
        var properties = new Dictionary<string, string> { ["AnimeNewsNetworkId"] = "1" };

        Assert.Equal("https://www.animenewsnetwork.com/encyclopedia/anime.php?id=1", Plugin().ResolveUrl(request, properties));
    }

    [Fact]
    public void ReadsProfileTable()
    {
        var facts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        Plugin().Parse(OnlineMetadataFixtures.Read("ann-encyclopedia.html"), facts);

        Assert.Equal("Cowboy Bebop", facts["Title"]);
        Assert.Equal("TV", facts["Type"]);
        Assert.Equal("26", facts["Episodes"]);
        Assert.Equal("Sunrise", facts["Studio"]);
        Assert.Equal("Watanabe Shinichiro", facts["Director"]);
        Assert.DoesNotContain("Aoi Tada", facts["Episodes"]);
        Assert.DoesNotContain("Aoi Tada", facts["Studio"]);
        Assert.DoesNotContain("Aoi Tada", facts["Director"]);
        Assert.Contains("bounty hunters", facts["Plot"]);
    }

    [Fact]
    public void UsesAnExplicitEncyclopediaUrl()
    {
        Assert.Equal("https://www.animenewsnetwork.com/encyclopedia/anime.php?id=1",
            Plugin().ResolveUrl(new MetadataGatheringInput { Path = "https://www.animenewsnetwork.com/encyclopedia/anime.php?id=1" }));
    }

    [Fact]
    public void EmptyRequestResolvesNothing()
    {
        Assert.Null(Plugin().ResolveUrl(new MetadataGatheringInput { Query = "" }));
    }

    [Fact]
    public async Task FetchReturnsFactsAndTheFetchedUrl()
    {
        var http = new StubMetadataHttpClient(OnlineMetadataFixtures.Read("ann-encyclopedia.html"));
        var plugin = new AnimeNewsNetworkMetadataPlugin(http, new RecordingTranslationService());
        var request = new MetadataGatheringInput { Path = "https://www.animenewsnetwork.com/encyclopedia/anime.php?id=1" };

        var properties = OnlineMetadataTestRequest.VideoProperties();
        var result = await plugin.GatherAsync(request, properties, CancellationToken.None);

        Assert.False(result.Skipped);
        Assert.Equal("ann", result.SourceId);
        Assert.Equal(request.Path, result.SourceUrl);
        Assert.Equal(request.Path, http.Requested.Single());
        Assert.Equal("Cowboy Bebop", Assert.IsType<string>(properties["Title"]));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("https://example.com/anime/1")]
    public async Task TitleMatchWithoutAProviderRecordUrl_SkipsLookup(string? url)
    {
        var http = new StubMetadataHttpClient(OnlineMetadataFixtures.Read("ann-search.html"));
        var plugin = new AnimeNewsNetworkMetadataPlugin(http, new RecordingTranslationService());
        var target = url is null ? new MetadataGatheringInput { Query = "Cowboy Bebop" } : new MetadataGatheringInput { Path = url };
        var properties = OnlineMetadataTestRequest.VideoProperties();
        properties["Query"] = "Cowboy Bebop";

        var result = await Assert.ThrowsAsync<UnsupportedLookupException>(() =>
            plugin.GatherAsync(target, properties, CancellationToken.None));
        Assert.DoesNotContain("Title", properties.Keys);
        Assert.Empty(http.Requested);
    }

    [Fact]
    public async Task FetchConvertsFetcherFailureIntoAResult()
    {
        var result = await Assert.ThrowsAsync<LookupRequestFailedException>(() =>
            new AnimeNewsNetworkMetadataPlugin(new StubMetadataHttpClient(_ => null!), new RecordingTranslationService())
                .GatherAsync(new MetadataGatheringInput { Path = "https://www.animenewsnetwork.com/encyclopedia/anime.php?id=1" }, OnlineMetadataTestRequest.VideoProperties(), CancellationToken.None));
        Assert.Contains("HttpRequestException", result.Message);
    }

    [Fact]
    public async Task DiscoveredPluginFetchesThroughTheInjectedHttpClient()
    {
        var http = new StubMetadataHttpClient(OnlineMetadataFixtures.Read("ann-encyclopedia.html"));
        var plugin = OnlineMetadataDiscovery.Discover<AnimeNewsNetworkMetadataPlugin>(http);
        using var cancellation = new CancellationTokenSource();
        var request = new MetadataGatheringInput { Path = "https://www.animenewsnetwork.com/encyclopedia/anime.php?id=1" };

        var properties = OnlineMetadataTestRequest.VideoProperties();
        var result = await plugin.GatherAsync(request, properties, cancellation.Token);

        Assert.False(result.Skipped);
        Assert.Equal("Cowboy Bebop", Assert.IsType<string>(properties["Title"]));
        var sent = Assert.Single(http.Requests);
        Assert.Equal("https://www.animenewsnetwork.com/encyclopedia/anime.php?id=1", sent.Uri?.AbsoluteUri);
        Assert.Equal(System.Net.Http.HttpMethod.Get, sent.Method);
        Assert.Equal(TimeSpan.Zero, sent.Interval);
        Assert.Equal(cancellation.Token, sent.Token);
    }

    [Fact]
    public void AssemblyIsDiscoveredAsAnOnlineMetadataSource()
    {
        var plugin = new DiscoveredPluginFactory().BuildFromAssembly(typeof(AnimeNewsNetworkMetadataPlugin).Assembly);

        Assert.Equal("skycd.metadata-ann", plugin.Id);
        var capability = Assert.IsType<AnimeNewsNetworkMetadataPlugin>(
            Assert.Single(plugin.Capabilities.OfType<IMetadataGatherer>()));
        Assert.Equal("ann", capability.SourceId);
        Assert.Equal("Anime News Network", capability.DisplayName);
    }
}
