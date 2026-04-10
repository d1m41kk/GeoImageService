using System.ComponentModel.DataAnnotations;
using GeoImageService.Application.Models.Images;

namespace GeoImageService.Infrastructure.Entities;

public class ImageEntity
{
    public long Id { get; init; }

    [MaxLength(1000)] public string FilePath { get; init; }

    [MaxLength(1000)] public string GeoTiffFilePath { get; init; }

    public CornersCoordinatesEntity CornersCoordinates { get; init; }

    public TimeStampsEntity TimeStamps { get; init; }

    public ImageEntity(long id, string filePath, string geoTiffPath, CornersCoordinatesEntity cornersCoordinates,
        TimeStampsEntity timeStamps)
    {
        Id = id;
        FilePath = filePath;
        GeoTiffFilePath = geoTiffPath;
        CornersCoordinates = cornersCoordinates;
        TimeStamps = timeStamps;
    }

    public ImageEntity()
    {
    }
}