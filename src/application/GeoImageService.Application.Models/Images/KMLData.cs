namespace GeoImageService.Application.Models.Images;

public class KMLData
{
    public CornersCoordinates CornersCoordinates { get; set; }

    public TimeStamps TimeStamps { get; set; }

    public KMLData(CornersCoordinates cornersCoordinates, TimeStamps timestamps)
    {
        CornersCoordinates = cornersCoordinates;
        TimeStamps = timestamps;
    }
}