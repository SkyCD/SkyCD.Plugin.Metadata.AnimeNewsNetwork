namespace SkyCD.Plugin.Metadata.AnimeNewsNetwork.Exceptions;

public sealed class MissingDetailFactsException(string sourceUrl)
    : MetadataLookupException("The detail page did not provide metadata facts.", sourceUrl);
