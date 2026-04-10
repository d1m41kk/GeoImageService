namespace GeoImageService.Application.Models.Images;

public class CornersCoordinates
{
    public Coordinate TopLeft { get; }
    public Coordinate TopRight { get; }
    public Coordinate BottomRight { get; }
    public Coordinate BottomLeft { get; }

    private IEnumerable<Coordinate> AllCoordinates => [TopLeft, TopRight, BottomRight, BottomLeft];

    public double MinLatitude => AllCoordinates.Min(coordinate => coordinate.Latitude);
    public double MaxLatitude => AllCoordinates.Max(coordinate => coordinate.Latitude);
    public double MinLongitude => AllCoordinates.Min(coordinate => coordinate.Longitude);
    public double MaxLongitude => AllCoordinates.Max(coordinate => coordinate.Longitude);

    public CornersCoordinates(
        Coordinate topLeft,
        Coordinate topRight,
        Coordinate bottomRight,
        Coordinate bottomLeft)
    {
        TopLeft = topLeft;
        TopRight = topRight;
        BottomRight = bottomRight;
        BottomLeft = bottomLeft;
    }
}