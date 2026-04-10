namespace GeoImageService.Infrastructure.Entities;

public class TimeStampsEntity
{
    public double Start { get; init; }
    public double End { get; init; }

    public TimeStampsEntity(double start, double end)
    {
        Start = start;
        End = end;
    }
    
    public TimeStampsEntity(){}
}