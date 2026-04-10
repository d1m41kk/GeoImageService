using GeoImageSerrvice.Abstractions.Helpers;
using GeoImageSerrvice.Abstractions.Parsers;
using GeoImageSerrvice.Abstractions.Repositories;
using GeoImageService.Application.Helpers;
using GeoImageService.Application.Mappers;
using GeoImageService.Application.Models.DTO;
using GeoImageService.Application.Models.Images;
using GeoImageService.Application.Models.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace GeoImageService.Application.Images;

public class ImageService
{
    private readonly IImageRepository _imageRepository;
    private readonly StorageOptions _storageOptions;
    private readonly IImageGeoreferencer _imageGeoreferencer;
    private readonly IKmlParser _kmlParser;

    public ImageService(IImageRepository imageRepository, IOptions<StorageOptions> storageOptions,
        IImageGeoreferencer imageGeoreferencer, IKmlParser kmlParser)
    {
        _imageRepository = imageRepository;
        _imageGeoreferencer = imageGeoreferencer;
        _storageOptions = storageOptions.Value;
        _kmlParser = kmlParser;
    }

    public async Task<ImageDto> CreateAsync(IFormFile photo, IFormFile kmlFile, string fileName,
        CancellationToken cancellationToken)
    {
        CornersCoordinates? cornersCoordinates;
        TimeStamps? timeStamps;
        await using (var kmlStream = kmlFile.OpenReadStream())
        {
            if (!_kmlParser.TryParse(kmlStream, out var kmlData) || kmlData == null)
            {
                throw new InvalidDataException("Invalid KML File");
            }

            cornersCoordinates = kmlData.CornersCoordinates;
            timeStamps = kmlData.TimeStamps;
        }

        if (_storageOptions is not { StoragePath: not null, GeoTiffPath: not null })
            throw new Exception("Invalid data");
        var fullPath = Path.Combine(_storageOptions.StoragePath, fileName + ".jpg");
        var tiffPath = Path.Combine(_storageOptions.GeoTiffPath, fileName + ".tif");
        await using var stream = new FileStream(fullPath, FileMode.Create);
        await photo.CopyToAsync(stream, cancellationToken);

        var image = ImageMapper.ToDto(await _imageRepository.CreateAsync(cornersCoordinates, fullPath,
            tiffPath, timeStamps, cancellationToken));
        await _imageGeoreferencer.CreateGeoTiffFile(kmlFile, fileName, cancellationToken);
        return image;
    }

    public async Task<IEnumerable<ImageDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var images = await _imageRepository.GetAllAsync(cancellationToken);
        var dtos = images.Select(ImageMapper.ToDto).ToList();
        return dtos;
    }

    public async Task<List<ImageDto>> GetImagesByCoordinateIntersection(CornersCoordinates cornersCoordinates,
        CancellationToken cancellationToken)
    {
        var allImages = await _imageRepository.GetAllAsync(cancellationToken);
        var dtos = allImages.Select(ImageMapper.ToDto).ToList();
        var result = dtos.Where(dto =>
            BoundingBoxExtensions.DoesRectangleCrossesImage(cornersCoordinates, dto.CornersCoordinates)).ToList();
        return result;
    }

    public async Task<CutImageDto> CutImage(CornersCoordinates rectangle, TimeStamps timeStamps,
        CancellationToken cancellationToken)
    {
        var imagesByCoordinateIntersection =
            FilterByTimeStamps(await GetImagesByCoordinateIntersection(rectangle, cancellationToken), timeStamps);

        if (imagesByCoordinateIntersection.Count == 0)
            throw new Exception("There are no images for coordinates");

        var cutImage = _imageGeoreferencer.Warp(imagesByCoordinateIntersection, rectangle);
        return ImageMapper.ToCutDto(cutImage);
    }

    private static List<ImageDto> FilterByTimeStamps(List<ImageDto> images, TimeStamps timeStamps)
    {
        return images.Where(image =>
            image.TimeStamps.Start >= timeStamps.Start && image.TimeStamps.End <= timeStamps.End).ToList();
    }
}