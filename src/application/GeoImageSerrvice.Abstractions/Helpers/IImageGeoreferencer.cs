using GeoImageService.Application.Models.DTO;
using GeoImageService.Application.Models.Images;
using Microsoft.AspNetCore.Http;

namespace GeoImageSerrvice.Abstractions.Helpers;

public interface IImageGeoreferencer
{
    Task CreateGeoTiffFile(IFormFile kmlFile, string fileName,
        CancellationToken cancellationToken);

    Image Warp(List<ImageDto> imagesByCoordinateIntersection, CornersCoordinates rectangle);
}