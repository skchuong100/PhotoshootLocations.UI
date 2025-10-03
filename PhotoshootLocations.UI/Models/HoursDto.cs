namespace PhotoshootLocations.UI.Models;

public sealed class HoursDto
{
    public bool? OpenNow { get; set; }
    public IReadOnlyList<string>? WeeklyText { get; set; }
}
