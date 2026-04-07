namespace GeoImageService.Application.Models.Images;

public class TimeStamps
{
    public double Start { get; }
    public double End { get; }

    public TimeStamps(double start, double end)
    {
        Start = start;
        End = end;
    }
}