namespace SkyCD.Plugin.Metadata.AnimeNewsNetwork.Exceptions;

public sealed class UnsupportedLookupException()
    : MetadataLookupException("The source cannot serve this request.", null);
