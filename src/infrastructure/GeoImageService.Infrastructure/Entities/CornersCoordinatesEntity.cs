namespace GeoImageService.Infrastructure.Entities;

public class CornersCoordinatesEntity
{
    public CoordinateEntity TopLeft { get; init; }
    public CoordinateEntity TopRight { get; init; }
    public CoordinateEntity BottomRight { get; init; }
    public CoordinateEntity BottomLeft { get; init; }

    public CornersCoordinatesEntity(
        CoordinateEntity topLeft,
        CoordinateEntity topRight,
        CoordinateEntity bottomRight,
        CoordinateEntity bottomLeft)
    {
        TopLeft = topLeft;
        TopRight = topRight;
        BottomRight = bottomRight;
        BottomLeft = bottomLeft;
    }
    
    public CornersCoordinatesEntity(){}
}