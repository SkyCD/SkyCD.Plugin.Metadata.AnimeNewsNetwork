namespace SkyCD.Plugin.Metadata.AnimeNewsNetwork.Exceptions;

public sealed class VideoMimeTypeRequiredException()
    : MetadataLookupException("The source requires a video file with a resolved MIME type.", null);
