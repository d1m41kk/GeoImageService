using GeoImageService.Application.Models.Images;

namespace GeoImageService.Application.Helpers;

public static class BoundingBoxExtensions
{
    public static bool DoesRectangleCrossesImage(CornersCoordinates rect, CornersCoordinates img)
    {
        var rectMinLat = rect.MinLatitude;
        var rectMaxLat = rect.MaxLatitude;
        var rectMinLon = rect.MinLongitude;
        var rectMaxLon = rect.MaxLongitude;

        var imgMinLat = img.MinLatitude;
        var imgMaxLat = img.MaxLatitude;
        var imgMinLon = img.MinLongitude;
        var imgMaxLon = img.MaxLongitude;

        return rectMinLon <= imgMaxLon &&
               rectMaxLon >= imgMinLon &&
               rectMinLat <= imgMaxLat &&
               rectMaxLat >= imgMinLat;
    }
}