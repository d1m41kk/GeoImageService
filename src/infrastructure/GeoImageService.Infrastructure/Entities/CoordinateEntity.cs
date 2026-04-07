namespace GeoImageService.Infrastructure.Entities;

public class CoordinateEntity
{
    public double Latitude { get; init; }
    public double Longitude { get; init; }

    public CoordinateEntity(double latitude, double longitude)
    {
        Latitude = latitude;
        Longitude = longitude;
    }
    
    public CoordinateEntity(){}
}