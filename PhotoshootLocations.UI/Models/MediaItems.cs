namespace PhotoshootLocations.UI.Models;

public sealed class MediaItem
{
    public string Url { get; set; } = default!;
    public string? Attribution { get; set; } // required for Unsplash/Flickr later
    public string? TimeHint { get; set; }    // day/sunset/night (from our fusion later)
}
