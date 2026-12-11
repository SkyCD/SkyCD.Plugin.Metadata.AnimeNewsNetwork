using SkyCD.TestSupport;
using System.Linq;
using SkyCD.Plugin.Metadata.AnimeNewsNetwork.Exceptions;
using SkyCD.SDK.Localization;
using Xunit;

namespace SkyCD.Plugin.Metadata.AnimeNewsNetwork.Tests;

public sealed class ExceptionCatalogTests
{
    [Theory]
    [InlineData("en")]
    [InlineData("lt")]
    public void RegistersAllTypedLookupFailures(string culture)
    {
        Assert.Single(typeof(AnimeNewsNetworkMetadataPlugin).GetConstructors());
        var registry = new RecordingTranslationRegistry();
        _ = new AnimeNewsNetworkMetadataPlugin(new StubMetadataHttpClient(_ => null!), registry);

        var catalog = Assert.IsType<EmbeddedTranslationCatalog>(registry.Catalog);
        var yaml = Assert.IsType<string>(catalog.GetCatalog(culture));
        var exceptionTypes = typeof(AnimeNewsNetworkMetadataPlugin).Assembly.GetTypes()
            .Where(type => !type.IsAbstract && type.IsSubclassOf(typeof(MetadataLookupException))).ToArray();
        Assert.NotEmpty(exceptionTypes);
        Assert.All(exceptionTypes, type =>
        {
            var key = ExceptionTranslationKey.FromType(type);
            Assert.StartsWith("exceptions.sky_cd.plugin.metadata.anime_news_network.exceptions.", key);
            Assert.Contains($"            {key[(key.LastIndexOf('.') + 1)..]}: \"", yaml);
        });
    }
}
