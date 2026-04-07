using GeoImageService.Application.Models.Images;
using GeoImageService.Infrastructure.Entities;

namespace GeoImageService.Infrastructure.Mappers;

public static class ImageMapper
{
    public static Coordinate ToDomainCoordinate(CoordinateEntity entity)
    {
        return new Coordinate(entity.Latitude, entity.Longitude);
    }

    public static CornersCoordinates ToDomainCornersCoordinates(CornersCoordinatesEntity entity)
    {
        return new CornersCoordinates(ToDomainCoordinate(entity.TopLeft), ToDomainCoordinate(entity.TopRight),
            ToDomainCoordinate(entity.BottomRight), ToDomainCoordinate(entity.BottomLeft));
    }

    public static Image ToDomain(ImageEntity entity)
    {
        return new Image(entity.Id, entity.FilePath, entity.GeoTiffFilePath,
            ToDomainCornersCoordinates(entity.CornersCoordinates),
            ToDomainTimeStamps(entity.TimeStamps));
    }

    public static IEnumerable<Image> ImagesToDomainList(IEnumerable<ImageEntity> entities)
    {
        var images = entities.Select(ToDomain).ToList();
        return images;
    }

    public static CoordinateEntity ToDbCoordinate(Coordinate entity)
    {
        return new CoordinateEntity(entity.Latitude, entity.Longitude);
    }

    public static CornersCoordinatesEntity ToDbCornersCoordinates(CornersCoordinates coordinates)
    {
        return new CornersCoordinatesEntity(ToDbCoordinate(coordinates.TopLeft), ToDbCoordinate(coordinates.TopRight),
            ToDbCoordinate(coordinates.BottomRight), ToDbCoordinate(coordinates.BottomLeft));
    }

    public static TimeStampsEntity ToDbTimeStamps(TimeStamps timeStamps)
    {
        return new TimeStampsEntity(timeStamps.Start, timeStamps.End);
    }

    public static TimeStamps ToDomainTimeStamps(TimeStampsEntity entity)
    {
        return new TimeStamps(entity.Start, entity.End);
    }
}